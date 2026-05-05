# Unity 程式骨架 v1

## 1. 使用方式

- 先建立對應資料夾：`Assets/_Project/Scripts/Core`、`Gameplay`、`Systems`、`UI`
- 每個 code block 各自存成同名 `.cs` 檔案
- 先求可編譯與可串接，再逐步補細節

## 2. Core

### `GameState.cs`

```csharp
namespace ProjectSurvivor.Core
{
    public enum GameState
    {
        Idle,
        InBattle,
        LevelUpPause,
        Paused,
        Victory,
        Defeat
    }
}
```

### `EventBus.cs`

```csharp
using System;
using System.Collections.Generic;

namespace ProjectSurvivor.Core
{
    public sealed class EventBus
    {
        private static EventBus _instance;
        public static EventBus Instance => _instance ??= new EventBus();

        private readonly Dictionary<Type, Delegate> _handlers = new();

        private EventBus()
        {
        }

        public void Subscribe<T>(Action<T> handler)
        {
            var type = typeof(T);
            if (_handlers.TryGetValue(type, out var existing))
            {
                _handlers[type] = Delegate.Combine(existing, handler);
                return;
            }

            _handlers[type] = handler;
        }

        public void Unsubscribe<T>(Action<T> handler)
        {
            var type = typeof(T);
            if (!_handlers.TryGetValue(type, out var existing))
            {
                return;
            }

            var updated = Delegate.Remove(existing, handler);
            if (updated == null)
            {
                _handlers.Remove(type);
                return;
            }

            _handlers[type] = updated;
        }

        public void Publish<T>(T evt)
        {
            var type = typeof(T);
            if (!_handlers.TryGetValue(type, out var existing))
            {
                return;
            }

            if (existing is Action<T> callback)
            {
                callback.Invoke(evt);
            }
        }
    }
}
```

### `GameStateMachine.cs`

```csharp
using UnityEngine;

namespace ProjectSurvivor.Core
{
    public class GameStateMachine : MonoBehaviour
    {
        [SerializeField] private GameState currentState = GameState.Idle;
        public GameState CurrentState => currentState;

        public void EnterState(GameState next)
        {
            if (!CanTransition(currentState, next))
            {
                Debug.LogWarning($"非法狀態切換: {currentState} -> {next}");
                return;
            }

            ExitState(currentState);
            currentState = next;
            Debug.Log($"狀態切換至: {currentState}");
        }

        public void ExitState(GameState state)
        {
            // 依需要處理狀態離開邏輯
        }

        public bool CanTransition(GameState from, GameState to)
        {
            if (from == GameState.Defeat || from == GameState.Victory)
            {
                return to == GameState.Idle;
            }

            return true;
        }
    }
}
```

## 3. Gameplay

### `PlayerStats.cs`

```csharp
using UnityEngine;

namespace ProjectSurvivor.Gameplay
{
    public enum StatType
    {
        MaxHP,
        MoveSpeed,
        AttackPower,
        AttackInterval,
        ProjectileCount,
        AttackRange
    }

    [System.Serializable]
    public struct BaseStats
    {
        public float maxHP;
        public float moveSpeed;
        public float attackPower;
        public float attackInterval;
        public int projectileCount;
        public float attackRange;
    }

    public class PlayerStats : MonoBehaviour
    {
        [SerializeField] private BaseStats baseStats;
        [SerializeField] private float currentHP;

        private float damageMultiplier = 1f;
        private float speedMultiplier = 1f;

        public void SetBaseStats(BaseStats stats)
        {
            baseStats = stats;
            currentHP = stats.maxHP;
        }

        public void Recalculate()
        {
            // 目前骨架先保留，後續統一在這裡重算最終屬性。
        }

        public float GetValue(StatType type)
        {
            return type switch
            {
                StatType.MaxHP => baseStats.maxHP,
                StatType.MoveSpeed => baseStats.moveSpeed * speedMultiplier,
                StatType.AttackPower => baseStats.attackPower * damageMultiplier,
                StatType.AttackInterval => baseStats.attackInterval,
                StatType.ProjectileCount => baseStats.projectileCount,
                StatType.AttackRange => baseStats.attackRange,
                _ => 0f
            };
        }

        public void TakeDamage(float amount)
        {
            currentHP = Mathf.Max(0f, currentHP - amount);
        }

        public float GetCurrentHP()
        {
            return currentHP;
        }
    }
}
```

### `PlayerController.cs`

```csharp
using UnityEngine;

namespace ProjectSurvivor.Gameplay
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private PlayerStats playerStats;

        private Rigidbody2D rb;
        private Vector2 moveInput;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        public void SetMoveInput(Vector2 input)
        {
            moveInput = Vector2.ClampMagnitude(input, 1f);
        }

        private void FixedUpdate()
        {
            TickMovement(Time.fixedDeltaTime);
        }

        public void TickMovement(float deltaTime)
        {
            var speed = playerStats.GetValue(StatType.MoveSpeed);
            rb.linearVelocity = moveInput * speed;
        }

        public void TakeDamage(float amount)
        {
            playerStats.TakeDamage(amount);
        }
    }
}
```

### `AutoAttackController.cs`

```csharp
using UnityEngine;

namespace ProjectSurvivor.Gameplay
{
    public class AutoAttackController : MonoBehaviour
    {
        [SerializeField] private PlayerStats playerStats;
        [SerializeField] private ProjectileController projectilePrefab;
        [SerializeField] private LayerMask enemyLayer;

        private float attackTimer;

        private void Update()
        {
            TickAttack(Time.deltaTime);
        }

        public void TickAttack(float deltaTime)
        {
            attackTimer += deltaTime;
            var interval = playerStats.GetValue(StatType.AttackInterval);
            if (attackTimer < interval)
            {
                return;
            }

            var target = FindNearestTarget();
            if (target == null)
            {
                return;
            }

            attackTimer = 0f;
            FireAt(target);
        }

        public EnemyController FindNearestTarget()
        {
            var range = playerStats.GetValue(StatType.AttackRange);
            var hits = Physics2D.OverlapCircleAll(transform.position, range, enemyLayer);
            EnemyController nearest = null;
            var minDist = float.MaxValue;

            foreach (var hit in hits)
            {
                var enemy = hit.GetComponent<EnemyController>();
                if (enemy == null)
                {
                    continue;
                }

                var dist = Vector2.Distance(transform.position, enemy.transform.position);
                if (dist < minDist)
                {
                    minDist = dist;
                    nearest = enemy;
                }
            }

            return nearest;
        }

        public void FireAt(EnemyController target)
        {
            var projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
            projectile.Initialize(target.transform, playerStats.GetValue(StatType.AttackPower));
        }
    }
}
```

### `EnemyController.cs`

```csharp
using UnityEngine;

namespace ProjectSurvivor.Gameplay
{
    public class EnemyController : MonoBehaviour
    {
        [SerializeField] private float maxHP = 20f;
        [SerializeField] private float moveSpeed = 3f;
        [SerializeField] private int expDrop = 2;

        private float currentHP;
        private Transform target;

        private void Awake()
        {
            currentHP = maxHP;
        }

        public void SetTarget(Transform player)
        {
            target = player;
        }

        private void Update()
        {
            if (target == null)
            {
                return;
            }

            var direction = (target.position - transform.position).normalized;
            transform.position += direction * (moveSpeed * Time.deltaTime);
        }

        public void TakeDamage(float amount)
        {
            currentHP -= amount;
            if (currentHP <= 0f)
            {
                Die();
            }
        }

        public void Die()
        {
            // TODO: 丟出掉落事件並回收物件
            Destroy(gameObject);
        }

        public int GetExpDrop()
        {
            return expDrop;
        }
    }
}
```

### `ProjectileController.cs`

```csharp
using UnityEngine;

namespace ProjectSurvivor.Gameplay
{
    public class ProjectileController : MonoBehaviour
    {
        [SerializeField] private float speed = 12f;
        [SerializeField] private float lifeSeconds = 2f;

        private Transform target;
        private float damage;
        private float aliveTime;

        public void Initialize(Transform targetTransform, float attackDamage)
        {
            target = targetTransform;
            damage = attackDamage;
            aliveTime = 0f;
        }

        private void Update()
        {
            TickMove(Time.deltaTime);
        }

        public void TickMove(float deltaTime)
        {
            aliveTime += deltaTime;
            if (aliveTime > lifeSeconds)
            {
                Destroy(gameObject);
                return;
            }

            if (target == null)
            {
                Destroy(gameObject);
                return;
            }

            var dir = (target.position - transform.position).normalized;
            transform.position += dir * (speed * deltaTime);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var enemy = other.GetComponent<EnemyController>();
            if (enemy == null)
            {
                return;
            }

            enemy.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
```

## 4. Systems

### `LevelSystem.cs`

```csharp
using UnityEngine;

namespace ProjectSurvivor.Systems
{
    public class LevelSystem : MonoBehaviour
    {
        [SerializeField] private int currentLevel = 1;
        [SerializeField] private int currentExp;

        public void AddExp(int amount)
        {
            currentExp += amount;

            while (currentExp >= GetRequiredExp(currentLevel))
            {
                currentExp -= GetRequiredExp(currentLevel);
                currentLevel++;
                Debug.Log($"Level Up: {currentLevel}");
            }
        }

        public int GetRequiredExp(int level)
        {
            return Mathf.FloorToInt(10f * Mathf.Pow(level, 1.2f));
        }

        public int GetCurrentLevel()
        {
            return currentLevel;
        }
    }
}
```

### `RunDirector.cs`

```csharp
using ProjectSurvivor.Core;
using UnityEngine;

namespace ProjectSurvivor.Systems
{
    public class RunDirector : MonoBehaviour
    {
        [SerializeField] private GameStateMachine gameStateMachine;
        [SerializeField] private float runDurationSeconds = 180f;

        private float timer;
        private bool running;

        public void StartRun()
        {
            timer = runDurationSeconds;
            running = true;
            gameStateMachine.EnterState(GameState.InBattle);
        }

        private void Update()
        {
            if (!running)
            {
                return;
            }

            if (gameStateMachine.CurrentState != GameState.InBattle)
            {
                return;
            }

            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                EndRun(true);
            }
        }

        public void PauseRun()
        {
            gameStateMachine.EnterState(GameState.Paused);
            Time.timeScale = 0f;
        }

        public void ResumeRun()
        {
            Time.timeScale = 1f;
            gameStateMachine.EnterState(GameState.InBattle);
        }

        public void EndRun(bool isVictory)
        {
            running = false;
            gameStateMachine.EnterState(isVictory ? GameState.Victory : GameState.Defeat);
        }
    }
}
```

## 5. UI

### `HUDView.cs`

```csharp
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectSurvivor.UI
{
    public class HUDView : MonoBehaviour
    {
        [SerializeField] private Slider hpSlider;
        [SerializeField] private Slider expSlider;
        [SerializeField] private TMP_Text timerText;

        public void SetHp(float current, float max)
        {
            hpSlider.value = max <= 0f ? 0f : current / max;
        }

        public void SetExp(float current, float required)
        {
            expSlider.value = required <= 0f ? 0f : current / required;
        }

        public void SetTimer(float remainSec)
        {
            var clamped = Mathf.Max(0f, remainSec);
            var minute = Mathf.FloorToInt(clamped / 60f);
            var second = Mathf.FloorToInt(clamped % 60f);
            timerText.text = $"{minute:00}:{second:00}";
        }
    }
}
```

### `LevelUpPanel.cs`

```csharp
using System;
using UnityEngine;

namespace ProjectSurvivor.UI
{
    public class LevelUpPanel : MonoBehaviour
    {
        private Action<string> onCardSelected;

        public void Show(Action<string> cardSelectedCallback)
        {
            onCardSelected = cardSelectedCallback;
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
            onCardSelected = null;
        }

        public void OnClickCard(string cardId)
        {
            onCardSelected?.Invoke(cardId);
            Hide();
        }
    }
}
```

## 6. 下一步建議

- 先讓上述骨架全數可編譯
- 再新增 `ScriptableObject` 設定檔（怪物、卡片、關卡）
- 最後把 `Instantiate/Destroy` 改為 Object Pool，解決效能根因
