# Day 2 開工模板

## 1. 今日目標

Day 2 只聚焦三件事：

- 完成玩家移動
- 完成生命系統（受傷與死亡）
- 完成地圖邊界限制

今天的標準不是「功能多」，是「核心互動穩定可驗收」。

## 2. 今日輸入文件

- `day-1-end-report-template.md`
- `day-2-to-day-5-execution.md`
- `unity-implementation-tasks-v1.md`
- `unity-code-skeleton-v1.md`

## 2.1 今日對應實作檔案

- `Assets/_Project/Scripts/Gameplay/PlayerStats.cs`
- `Assets/_Project/Scripts/Gameplay/PlayerController.cs`
- `Assets/_Project/Scripts/Data/PlayerInputProvider.cs`
- `docs/day-2-unity-editor-steps.md`

## 3. 開工前檢查（Start Gate）

- [ ] Day 1 DoD 全數達成
- [ ] `Boot -> Lobby` 可穩定通過
- [ ] 專案目前無編譯錯誤
- [ ] 今日 owner 與任務順序已確認

任一未達成，先補齊再開工。

## 4. 任務切片（建議）

### 0:00 - 0:30（前置）

- [ ] 確認 `Player` prefab 與 Rigidbody2D 設定
- [ ] 確認輸入來源（搖桿或暫用鍵盤）
- [ ] 建立測試用戰鬥場景環境

### 0:30 - 1:30（移動）

- [ ] 完成 `PlayerController.SetMoveInput()`
- [ ] 完成 `PlayerController.TickMovement()`
- [ ] 驗證八方向移動與速度一致性

### 1:30 - 2:00（生命）

- [ ] 完成 `PlayerStats.TakeDamage()`
- [ ] 完成死亡觸發（只觸發一次）
- [ ] 先用測試按鍵模擬扣血

### 2:00 - 2:30（邊界）

- [ ] 建立地圖邊界碰撞
- [ ] 驗證玩家不可出界
- [ ] 驗證邊界不造成卡頓

### 2:30 - 3:00（驗收）

- [ ] 跑 Day 2 Smoke Test
- [ ] 填寫阻塞與根因
- [ ] 決定是否可進 Day 3

## 5. 今日必交付物

- [ ] 玩家可平滑移動
- [ ] 玩家受傷可扣血
- [ ] HP 歸零會觸發死亡流程
- [ ] 玩家無法穿出地圖邊界

## 6. Day 2 驗收清單

- [ ] 10 分鐘連續操作無明顯抖動
- [ ] 無輸入延遲或卡鍵現象
- [ ] `CurrentHP <= 0` 只觸發一次死亡
- [ ] Console 無阻斷型錯誤

## 7. Day 2 Smoke Test（最小版）

- [ ] 進入戰鬥場景
- [ ] 移動 60 秒
- [ ] 觸發 5 次受傷
- [ ] 觸發 1 次死亡流程
- [ ] 重進場景再跑一次

## 8. 阻塞紀錄模板

- 阻塞項目：
- 觀察現象：
- 可能根因：
- 已嘗試方案：
- 下一步處置：
- 是否阻塞 Day 3（是/否）：

## 9. 失敗回退規則

若 Day 2 未達驗收：

- [ ] 凍結新增功能
- [ ] 先修 `P0/P1` 問題
- [ ] 重跑 Day 2 Smoke Test
- [ ] 通過後才可進 Day 3

## 10. 收工輸出

- [ ] 更新 `risk-register-v1.md`
- [ ] 填寫 Day 2 結果摘要
- [ ] 明確列出 Day 3 開工第一件事
