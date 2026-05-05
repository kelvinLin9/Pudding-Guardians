# Unity ScriptableObject 模板 v1

## 1. 目標

這份文件提供 MVP 所需的 `ScriptableObject` 資料模板，讓你可以：

- 把數值從程式碼抽離
- 快速調整平衡而不改邏輯
- 避免系統耦合造成後期維護困難

## 2. 資料夾結構

建議在 Unity 內建立以下路徑：

- `Assets/_Project/Scripts/Data/Configs`
- `Assets/_Project/Scripts/Data/Enums`
- `Assets/_Project/ScriptableObjects/Cards`
- `Assets/_Project/ScriptableObjects/Monsters`
- `Assets/_Project/ScriptableObjects/Levels`
- `Assets/_Project/ScriptableObjects/SpawnProfiles`

## 3. 共用列舉定義

## 3.1 `CardEffectType`

```csharp
namespace ProjectSurvivor.Data.Enums
{
    public enum CardEffectType
    {
        AttackPowerPercent,
        AttackSpeedPercent,
        ProjectileCountFlat,
        AttackRangePercent,
        MoveSpeedPercent,
        MaxHpFlatAndHeal
    }
}
```

## 3.2 `MonsterType`

```csharp
namespace ProjectSurvivor.Data.Enums
{
    public enum MonsterType
    {
        Melee,
        Fast,
        Tank,
        Ranged,
        Elite
    }
}
```

## 4. 卡片資料模板

## 4.1 `CardConfigSO`

```csharp
using ProjectSurvivor.Data.Enums;
using UnityEngine;

namespace ProjectSurvivor.Data.Configs
{
    [CreateAssetMenu(
        fileName = "CardConfig_",
        menuName = "ProjectSurvivor/Configs/Card Config")]
    public class CardConfigSO : ScriptableObject
    {
        [Header("Identity")]
        public string id;
        public string displayName;
        [TextArea] public string description;

        [Header("Progression")]
        [Min(1)] public int maxLevel = 5;
        public CardEffectType effectType;
        public float valuePerLevel;
    }
}
```

## 4.2 建檔規範

- 檔名：`CardConfig_C001_Power.asset`
- `id` 規則：`C001` 起跳，不重複
- `description` 必須寫清楚每級增益格式

## 5. 怪物資料模板

## 5.1 `MonsterConfigSO`

```csharp
using ProjectSurvivor.Data.Enums;
using UnityEngine;

namespace ProjectSurvivor.Data.Configs
{
    [CreateAssetMenu(
        fileName = "MonsterConfig_",
        menuName = "ProjectSurvivor/Configs/Monster Config")]
    public class MonsterConfigSO : ScriptableObject
    {
        [Header("Identity")]
        public string id;
        public string displayName;
        public MonsterType monsterType;

        [Header("Combat")]
        public float maxHP = 20f;
        public float moveSpeed = 3f;
        public float contactDamage = 8f;
        public int expDrop = 2;

        [Header("Ranged Optional")]
        public bool isRanged;
        public float rangedAttackInterval = 1.5f;
        public float projectileSpeed = 6f;
    }
}
```

## 5.2 建檔規範

- 檔名：`MonsterConfig_M001_Grunt.asset`
- `id` 規則：`M001` 起跳，不重複
- 遠程怪需同時填 `isRanged` 與攻擊欄位

## 6. 刷怪曲線資料模板

## 6.1 `SpawnWeightEntry`

```csharp
using UnityEngine;

namespace ProjectSurvivor.Data.Configs
{
    [System.Serializable]
    public class SpawnWeightEntry
    {
        public MonsterConfigSO monster;
        [Min(0)] public int weight = 1;
    }
}
```

## 6.2 `SpawnSegment`

```csharp
using System.Collections.Generic;
using UnityEngine;

namespace ProjectSurvivor.Data.Configs
{
    [System.Serializable]
    public class SpawnSegment
    {
        [Min(0)] public int startSecond;
        [Min(1)] public int endSecond;
        [Min(0f)] public float spawnPerSecond = 1f;
        public List<SpawnWeightEntry> weights = new();
    }
}
```

## 6.3 `SpawnProfileSO`

```csharp
using System.Collections.Generic;
using UnityEngine;

namespace ProjectSurvivor.Data.Configs
{
    [CreateAssetMenu(
        fileName = "SpawnProfile_",
        menuName = "ProjectSurvivor/Configs/Spawn Profile")]
    public class SpawnProfileSO : ScriptableObject
    {
        public string id;
        [Min(1)] public int durationSec = 180;
        public List<SpawnSegment> segments = new();
    }
}
```

## 6.4 資料驗證規則（避免根因問題）

- `segments` 必須連續覆蓋 `0..durationSec`
- 同一秒不得同時落在兩段區間
- 每段 `weights` 總和必須 > 0
- 任一 `monster` 參照不得為 null

## 7. 關卡資料模板

## 7.1 `LevelConfigSO`

```csharp
using UnityEngine;

namespace ProjectSurvivor.Data.Configs
{
    [CreateAssetMenu(
        fileName = "LevelConfig_",
        menuName = "ProjectSurvivor/Configs/Level Config")]
    public class LevelConfigSO : ScriptableObject
    {
        [Header("Identity")]
        public int levelId = 1;
        public string displayName = "Level 1";

        [Header("Runtime")]
        public int durationSec = 180;
        public SpawnProfileSO spawnProfile;

        [Header("Unlock")]
        public int unlockPrevLevelId = 0;
    }
}
```

## 7.2 建檔規範

- 檔名：`LevelConfig_001.asset` 到 `LevelConfig_010.asset`
- `unlockPrevLevelId=0` 表示起始解鎖
- `spawnProfile` 不可空值

## 8. 全域清單模板（避免散落引用）

## 8.1 `CardDatabaseSO`

```csharp
using System.Collections.Generic;
using UnityEngine;

namespace ProjectSurvivor.Data.Configs
{
    [CreateAssetMenu(
        fileName = "CardDatabase",
        menuName = "ProjectSurvivor/Configs/Card Database")]
    public class CardDatabaseSO : ScriptableObject
    {
        public List<CardConfigSO> cards = new();
    }
}
```

## 8.2 `LevelDatabaseSO`

```csharp
using System.Collections.Generic;
using UnityEngine;

namespace ProjectSurvivor.Data.Configs
{
    [CreateAssetMenu(
        fileName = "LevelDatabase",
        menuName = "ProjectSurvivor/Configs/Level Database")]
    public class LevelDatabaseSO : ScriptableObject
    {
        public List<LevelConfigSO> levels = new();
    }
}
```

## 9. 建立流程（一次做完）

1. 先建立所有 enum 與 config class
2. 回 Unity 讓編譯完成
3. 建立 `CardConfig` 六張
4. 建立 `MonsterConfig` 五種
5. 建立 `SpawnProfile`（先做第 1 關）
6. 建立 `LevelConfig_001~010`
7. 建立 `CardDatabase`、`LevelDatabase`
8. 在 `RunDirector` 與 `CardSystem` 掛接資料來源

## 10. 驗收清單

- 所有 `SO` 可在 Inspector 正常建立
- 執行時無 null reference
- 不改任何邏輯碼也可調整數值
- 關卡切換只改 `LevelConfig` 即可生效
