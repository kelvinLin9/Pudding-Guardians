# Day 8 Unity Editor 手動接線步驟

## 1. 目標

完成 Day 8 接線，讓卡片與關卡刷怪改由 ScriptableObject 控制。

## 2. 建立 CardConfigSO

在 `Assets/_Project/ScriptableObjects/Cards` 建立至少 4 張卡：

- `CardConfig_C001_Power`
- `CardConfig_C002_AttackSpeed`
- `CardConfig_C003_MoveSpeed`
- `CardConfig_C004_Vital`

每張填寫：

- `id`
- `displayName`
- `description`
- `effectType`
- `valuePerLevel`
- `maxLevel`

## 3. 建立 CardDatabaseSO

1. 建立 `CardDatabase` asset
2. 把上述卡片拖入 `cards` 清單
3. 在 `CardSystem` 指定 `Card Database`

## 4. 建立 MonsterConfigSO

在 `Assets/_Project/ScriptableObjects/Monsters` 建立怪物設定：

- 每個 `MonsterConfigSO` 都要指定 `enemyPrefab`
- 填入 `maxHp/moveSpeed/contactDamage/expDrop`

## 5. 建立 SpawnProfileSO

在 `Assets/_Project/ScriptableObjects/SpawnProfiles` 建立 `SpawnProfile_Level1`：

- 建立至少兩段：
  - 0~30 秒（低壓）
  - 30~60 秒（增壓）
- 每段加入 `SpawnWeightEntrySO`
  - 指向 MonsterConfig
  - 設定權重

## 6. 建立 LevelConfigSO

在 `Assets/_Project/ScriptableObjects/Levels` 建立 `LevelConfig_001`：

- `levelId = 1`
- `runDurationSeconds = 180`
- `spawnProfile = SpawnProfile_Level1`

## 7. 接到 RunDirector / EnemySpawner

在 `Battle` 場景：

- `RunDirector.levelConfig` 指向 `LevelConfig_001`
- `RunDirector.enemySpawner` 指向場景中的 `EnemySpawner`
- `EnemySpawner.levelConfig` 可不手動填（RunDirector 會在開局同步）

## 8. 驗證流程

1. 修改某張卡數值（例如攻速 +12% 改 +20%）
2. Play 後升級選到該卡，確認效果改變
3. 修改某段 `spawnPerSecond`，確認刷怪節奏改變
4. 全流程無需改碼即可完成調整

## 9. 常見問題

- 問題：卡片不出現
  - 檢查 `CardSystem.cardDatabase` 是否指定
  - 檢查卡片 `id` 是否為空

- 問題：刷怪沒按 SO 變化
  - 檢查 `RunDirector.levelConfig` 是否指定
  - 檢查 `LevelConfig.spawnProfile` 是否指定

- 問題：怪物參數沒生效
  - 檢查 `MonsterConfig.enemyPrefab` 是否正確
  - 檢查 prefab 上 `EnemyController` 是否存在
