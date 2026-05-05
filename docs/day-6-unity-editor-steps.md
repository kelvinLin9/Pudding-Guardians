# Day 6 Unity Editor 手動接線步驟

## 1. 目標

完成 Day 6 接線，打通「怪物死亡 -> 掉經驗球 -> 玩家吃球 -> 升級」。

## 2. 建立 ExperienceOrb prefab

建立 `ExperienceOrb` prefab 並設定：

- `Collider2D`
  - `Is Trigger`：開啟
- `ExperienceOrb` 腳本
- （可選）SpriteRenderer 方便觀察

## 3. 設定 Enemy prefab 掉落

在 `Enemy` prefab：

1. 確認掛有 `EnemyController`
2. 將 `Exp Orb Prefab` 指到 `ExperienceOrb` prefab
3. 設定 `Exp Drop`（建議先 `2`）

## 4. 建立 LevelSystem

在 `Battle` 場景建立空物件 `LevelSystem`，掛上 `LevelSystem` 腳本。

建議初始值：

- `Start Level`: `1`
- `Start Exp`: `0`
- `Exp Base`: `10`
- `Exp Exponent`: `1.2`

## 5. 驗證流程

1. 進入 `Battle` 場景
2. 擊殺怪物，確認掉落經驗球
3. 玩家碰觸經驗球，球會消失
4. 檢查 Console 是否有升級事件（可先在事件接收端打 log）
5. 嘗試連續吃多顆球，確認可連續升級

## 6. 常見問題

- 問題：怪死了但沒掉球
  - 檢查 `EnemyController.expOrbPrefab` 是否有指定

- 問題：吃到球沒加經驗
  - 檢查 `Battle` 場景是否存在 `LevelSystem`
  - 檢查經驗球 collider 是否為 trigger

- 問題：升級次數不對
  - 檢查 `GetRequiredExp()` 設定
  - 檢查是否有重複發送 `ExpCollectedEvent`
