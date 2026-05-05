# Day 3 開工模板

## 1. 今日目標

Day 3 只做戰鬥主軸三件事：

- 完成自動索敵
- 完成投射物攻擊
- 完成命中傷害結算

今天完成後，你應該能看到「玩家不按攻擊鍵也能穩定打怪」。

## 2. 今日輸入文件

- `day-2-kickoff-template.md`
- `day-2-to-day-5-execution.md`
- `unity-implementation-tasks-v1.md`
- `unity-code-skeleton-v1.md`

## 2.1 今日對應實作檔案

- `Assets/_Project/Scripts/Gameplay/IDamageable.cs`
- `Assets/_Project/Scripts/Gameplay/EnemyController.cs`
- `Assets/_Project/Scripts/Gameplay/AutoAttackController.cs`
- `Assets/_Project/Scripts/Gameplay/ProjectileController.cs`
- `docs/day-3-unity-editor-steps.md`

## 3. 開工前檢查（Start Gate）

- [ ] Day 2 驗收全數通過
- [ ] 玩家移動與生命系統可穩定運作
- [ ] 戰鬥場景可正常進入
- [ ] 專案無編譯錯誤

未達成先補齊，不直接進 Day 3。

## 4. 任務切片（建議）

### 0:00 - 0:30（前置）

- [ ] 準備敵人測試 prefab（至少 1 種）
- [ ] 確認敵人 layer 與碰撞設定
- [ ] 確認玩家物件掛上 `AutoAttackController`

### 0:30 - 1:30（索敵與開火）

- [ ] 完成 `FindNearestTarget()`
- [ ] 完成 `TickAttack()` 攻擊節奏控制
- [ ] 完成 `FireAt(target)` 生成投射物

### 1:30 - 2:00（投射物）

- [ ] 完成 `ProjectileController.Initialize()`
- [ ] 完成 `TickMove()` 與生命週期
- [ ] 完成命中後處理邏輯

### 2:00 - 2:30（傷害結算）

- [ ] 命中敵人觸發 `TakeDamage()`
- [ ] 敵人死亡條件正確觸發
- [ ] 確認不重複扣血或重複死亡

### 2:30 - 3:00（驗收）

- [ ] 跑 Day 3 Smoke Test
- [ ] 記錄阻塞與根因
- [ ] 判定是否可進 Day 4

## 5. 今日必交付物

- [ ] 有怪時玩家可自動攻擊
- [ ] 無怪時不會亂射擊
- [ ] 子彈可命中並造成傷害
- [ ] 敵人血量歸零會正確死亡

## 6. Day 3 驗收清單

- [ ] 連續戰鬥 5 分鐘無阻斷錯誤
- [ ] 攻擊間隔符合設定值（可用 log 驗證）
- [ ] 命中只結算一次傷害
- [ ] 敵人死亡不會殘留錯誤狀態

## 7. Day 3 Smoke Test（最小版）

- [ ] 進場後 30 秒內至少命中 10 次
- [ ] 不移動站樁時仍可自動攻擊
- [ ] 切換目標時不出現卡死
- [ ] 重開場景後仍可正常攻擊

## 8. 常見問題與根因

- 問題：有目標卻不開火
  - 根因：layer 過濾錯誤或距離計算問題
  - 處置：先檢查 `enemyLayer` 與 range 值

- 問題：子彈飛行方向錯亂
  - 根因：目標初始化時機不正確
  - 處置：在 `Initialize()` 強制檢查 target 非 null

- 問題：命中後重複扣血
  - 根因：多重碰撞觸發未防護
  - 處置：命中後立即關閉碰撞或標記已命中

## 9. 失敗回退規則

若 Day 3 未達驗收：

- [ ] 暫停新增功能
- [ ] 先修 `P0/P1` 戰鬥阻斷問題
- [ ] 重跑 Smoke Test
- [ ] 通過後再進 Day 4

## 10. 收工輸出

- [ ] 更新 `risk-register-v1.md`（戰鬥穩定性項）
- [ ] 填寫 Day 3 回報摘要
- [ ] 列出 Day 4 第一件開工任務（怪物與刷怪）
