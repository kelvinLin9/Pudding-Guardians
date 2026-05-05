# Day 3 Unity Editor 手動接線步驟

## 1. 目標

完成 Day 3 接線，讓玩家可自動索敵、發射子彈並命中怪物。

## 2. 準備 Enemy prefab

建立 `Enemy` prefab 並設定：

- `SpriteRenderer`（可選，方便觀察）
- `Collider2D`（建議 `CircleCollider2D`）
- `Rigidbody2D`
  - Body Type：Kinematic
  - Gravity Scale：0
- `EnemyController`

把 `Enemy` 設到專用 layer（例如 `Enemy`）。

## 3. 準備 Projectile prefab

建立 `Projectile` prefab 並設定：

- `Collider2D`
  - `Is Trigger`：開啟
- `ProjectileController`

## 4. 設定 Player 自動攻擊

在 `Player` 物件掛上 `AutoAttackController`，並設定：

- `Projectile Prefab` 指向 `Projectile` prefab
- `Enemy Layer` 選 `Enemy`
- `Attack Range` 可先用 `5`
- `Fallback Attack Interval` 可先用 `0.8`

> 補充：`AutoAttackController` 會自動抓 `PlayerStats`，但 prefab 一定要手動指定。

## 5. 建立測試怪物

在 `Battle` 場景先放 2~3 隻 `Enemy`，確保位置在玩家攻擊範圍內與外各一部分。

## 6. 驗收流程

1. Play `Battle` 場景
2. 玩家站著不動，確認會自動攻擊近怪
3. 怪物血量歸零會消失
4. 範圍外怪靠近後會被攻擊
5. 沒有怪時玩家不應持續亂射

## 7. 常見問題

- 問題：完全不射擊
  - 檢查 `Enemy Layer` 是否設定正確
  - 檢查 `Projectile Prefab` 是否有指定

- 問題：子彈生成但不命中
  - 檢查怪物是否有 `Collider2D`
  - 檢查子彈 `Collider2D` 是否開啟 `Is Trigger`

- 問題：命中後怪不扣血
  - 檢查怪物是否掛上 `EnemyController`（含 `IDamageable`）
  - 檢查 `ProjectileController` 是否成功初始化 damage
