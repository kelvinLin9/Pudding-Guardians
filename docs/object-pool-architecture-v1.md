# Object Pool 架構設計 v1

## 1. 目標與背景

本文件聚焦解決戰鬥效能根因：

- 根因 1：大量 `Instantiate/Destroy` 造成 GC spike
- 根因 2：高峰刷怪時主執行緒抖動導致掉幀
- 根因 3：子彈與經驗球短生命週期物件過多

對策是導入可配置、可重用的 `Object Pool` 系統，
優先覆蓋怪物、子彈、經驗球三類物件。

## 2. 架構總覽

- `PoolManager`：統一入口，依 key 取用池
- `ObjectPool<T>`：單一 prefab 類型的池實作
- `IPoolable`：池化物件生命週期介面
- `PoolConfigSO`：池容量設定來源

## 3. 介面與核心類別

## 3.1 `IPoolable`

```csharp
namespace ProjectSurvivor.Systems.Pooling
{
    public interface IPoolable
    {
        void OnSpawned();
        void OnDespawned();
    }
}
```

## 3.2 `PoolableBehaviour`

```csharp
using UnityEngine;

namespace ProjectSurvivor.Systems.Pooling
{
    public abstract class PoolableBehaviour : MonoBehaviour, IPoolable
    {
        public virtual void OnSpawned()
        {
        }

        public virtual void OnDespawned()
        {
        }
    }
}
```

## 3.3 `PoolConfigSO`

```csharp
using System.Collections.Generic;
using UnityEngine;

namespace ProjectSurvivor.Systems.Pooling
{
    [System.Serializable]
    public class PoolEntry
    {
        public string key;
        public GameObject prefab;
        public int prewarmCount = 16;
        public int maxCount = 256;
    }

    [CreateAssetMenu(
        fileName = "PoolConfig",
        menuName = "ProjectSurvivor/Pooling/Pool Config")]
    public class PoolConfigSO : ScriptableObject
    {
        public List<PoolEntry> entries = new();
    }
}
```

## 3.4 `ObjectPool`

```csharp
using System.Collections.Generic;
using UnityEngine;

namespace ProjectSurvivor.Systems.Pooling
{
    public class ObjectPool
    {
        private readonly GameObject prefab;
        private readonly Transform root;
        private readonly Queue<GameObject> inactive = new();
        private readonly HashSet<GameObject> active = new();
        private readonly int maxCount;

        public ObjectPool(GameObject prefabRef, int prewarm, int max, Transform rootRef)
        {
            prefab = prefabRef;
            root = rootRef;
            maxCount = Mathf.Max(1, max);

            for (var i = 0; i < prewarm; i++)
            {
                var go = CreateNew();
                Despawn(go);
            }
        }

        public GameObject Spawn(Vector3 position, Quaternion rotation)
        {
            GameObject go;
            if (inactive.Count > 0)
            {
                go = inactive.Dequeue();
            }
            else if (active.Count + inactive.Count < maxCount)
            {
                go = CreateNew();
            }
            else
            {
                // 池滿時採保守策略：回傳 null，交給上層降載處理
                return null;
            }

            go.transform.SetPositionAndRotation(position, rotation);
            go.SetActive(true);
            active.Add(go);

            if (go.TryGetComponent<IPoolable>(out var poolable))
            {
                poolable.OnSpawned();
            }

            return go;
        }

        public void Despawn(GameObject go)
        {
            if (go == null)
            {
                return;
            }

            if (go.TryGetComponent<IPoolable>(out var poolable))
            {
                poolable.OnDespawned();
            }

            go.SetActive(false);
            go.transform.SetParent(root, false);
            active.Remove(go);
            inactive.Enqueue(go);
        }

        private GameObject CreateNew()
        {
            var go = Object.Instantiate(prefab, root);
            return go;
        }
    }
}
```

## 3.5 `PoolManager`

```csharp
using System.Collections.Generic;
using UnityEngine;

namespace ProjectSurvivor.Systems.Pooling
{
    public class PoolManager : MonoBehaviour
    {
        [SerializeField] private PoolConfigSO poolConfig;

        private readonly Dictionary<string, ObjectPool> pools = new();

        private void Awake()
        {
            InitializePools();
        }

        public void InitializePools()
        {
            pools.Clear();

            foreach (var entry in poolConfig.entries)
            {
                if (entry.prefab == null || string.IsNullOrWhiteSpace(entry.key))
                {
                    continue;
                }

                var root = new GameObject($"Pool_{entry.key}").transform;
                root.SetParent(transform, false);

                var pool = new ObjectPool(
                    entry.prefab,
                    entry.prewarmCount,
                    entry.maxCount,
                    root);

                pools[entry.key] = pool;
            }
        }

        public GameObject Spawn(string key, Vector3 pos, Quaternion rot)
        {
            if (!pools.TryGetValue(key, out var pool))
            {
                return null;
            }

            return pool.Spawn(pos, rot);
        }

        public void Despawn(string key, GameObject go)
        {
            if (!pools.TryGetValue(key, out var pool))
            {
                return;
            }

            pool.Despawn(go);
        }
    }
}
```

## 4. 物件接入規範

## 4.1 子彈

- 把 `ProjectileController` 改繼承 `PoolableBehaviour`
- 命中或超時改呼叫 `PoolManager.Despawn("projectile", gameObject)`
- `OnSpawned` 重設生命時間與目標引用

## 4.2 怪物

- `EnemySpawner` 改用 `Spawn("enemy_xxx", ...)`
- 死亡改回收，不再 `Destroy`
- 回收前觸發掉落與事件，避免資料遺失

## 4.3 經驗球

- 怪物死亡時改為取池物件
- 玩家吸收後直接回收
- 可設定較小池上限，避免無限堆積

## 5. 降載策略（池滿時）

避免池滿直接崩潰，採明確策略：

- 子彈池滿：跳過該次發射（保幀優先）
- 怪物池滿：延後生成 0.2 秒再試
- 經驗球池滿：直接補經驗給玩家，不生成實體球

## 6. 實作步驟

1. 先導入 `PoolManager` 與 `PoolConfigSO`
2. 先替換子彈（風險最低）
3. 再替換經驗球（短生命週期）
4. 最後替換怪物（影響最大）
5. 完成後移除對應 `Instantiate/Destroy` 路徑

## 7. 驗收與監控

## 7.1 功能驗收

- 全流程遊玩不出現 null 物件錯誤
- 怪物、子彈、經驗球都可重複生成與回收
- 回收後重生狀態乾淨（HP、計時、速度等重設）

## 7.2 效能驗收

- 中階機長局 GC spike 明顯減少
- 最後 30 秒怪物高峰段 FPS 提升
- 連續 10 局平均幀率波動縮小

## 8. 常見錯誤與根因修正

- 錯誤：回收後物件殘留舊狀態
  - 根因：缺少 `OnSpawned/OnDespawned` 重置
  - 修正：把狀態重置集中在池生命週期

- 錯誤：池滿時遊戲行為不穩
  - 根因：未定義池滿策略
  - 修正：按物件類型實作明確降載規則

- 錯誤：仍有 GC spike
  - 根因：仍殘留某些 `Destroy` 路徑
  - 修正：用全文搜尋清除剩餘銷毀點
