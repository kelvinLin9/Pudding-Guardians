# Day 5 開工模板

## 1. 今日目標

Day 5 目標是完成第一週閉環收尾：

- 完成 3 分鐘計時與勝敗判定
- 完成結算頁與回流按鈕
- 完成 20 局 smoke test 與週結論

今天完成後，你應該可以完整展示：進關 -> 戰鬥 -> 勝敗 -> 結算 -> 重玩/返回。

## 2. 今日輸入文件

- `day-4-kickoff-template.md`
- `day-2-to-day-5-execution.md`
- `master-execution-plan-v1.md`
- `bug-triage-template-v1.md`

## 2.1 今日對應實作檔案

- `Assets/_Project/Scripts/Systems/RunEvents.cs`
- `Assets/_Project/Scripts/Systems/RunResultData.cs`
- `Assets/_Project/Scripts/Systems/RunDirector.cs`
- `Assets/_Project/Scripts/UI/ResultPanel.cs`
- `docs/day-5-unity-editor-steps.md`

## 3. 開工前檢查（Start Gate）

- [ ] Day 4 驗收全部通過
- [ ] 怪物生成與追擊穩定可跑
- [ ] 玩家死亡流程可觸發
- [ ] 專案無編譯錯誤

未達成先補齊，不直接進 Day 5。

## 4. 任務切片（建議）

### 0:00 - 0:40（計時與勝敗）

- [ ] 完成 `RunDirector.StartRun()`
- [ ] 完成 180 秒倒數
- [ ] 時間歸零觸發 `Victory`
- [ ] 玩家死亡觸發 `Defeat`

### 0:40 - 1:20（結算頁）

- [ ] 完成 `ResultPanel.Show()`
- [ ] 顯示勝敗、擊殺數、存活時間
- [ ] 完成按鈕：重試 / 返回大廳 / 下一關（可先保留）

### 1:20 - 2:20（流程打通）

- [ ] 打通 `Battle -> Result -> Lobby`
- [ ] 重試可重置戰鬥狀態
- [ ] 確認時間、HP、怪物數重置正常

### 2:20 - 3:00（Smoke Test + 收尾）

- [ ] 連跑 20 局 smoke test
- [ ] 記錄所有 bug 並分級
- [ ] 完成 Week 1 收工摘要

## 5. 今日必交付物

- [ ] 3 分鐘倒數可穩定運作
- [ ] 勝利與失敗都能進入結算
- [ ] 結算頁按鈕可正確回流
- [ ] 第一週可玩閉環完成

## 6. Day 5 驗收清單

- [ ] 連續 20 局無阻斷型 bug
- [ ] 勝敗事件只觸發一次
- [ ] 結算資料顯示正確
- [ ] 重試後狀態不污染下一局

## 7. Day 5 Smoke Test（20 局）

每局最少檢查：

- [ ] 可正常進關
- [ ] 可正常戰鬥
- [ ] 可正常結算
- [ ] 可正常回到下一流程

建議統計：

- 勝場 / 敗場
- 平均存活時間
- 最常見死因
- 主要卡頓時間點

## 8. 常見問題與根因

- 問題：倒數結束但不進勝利
  - 根因：狀態機切換被其他流程覆蓋
  - 處置：勝敗轉移改由 `RunDirector` 單點控制

- 問題：死亡後又觸發勝利
  - 根因：勝敗條件並行判斷沒有互斥
  - 處置：加 `isRunEnded` 防重入

- 問題：重試後怪物倍增
  - 根因：舊 spawner 未清理或重複啟動
  - 處置：重試時明確重置或重新載入場景

- 問題：結算頁按鈕無反應
  - 根因：UI 綁定丟失或事件未註冊
  - 處置：在 `OnEnable` 綁定，`OnDisable` 解除

## 9. 失敗回退規則

若 Day 5 未達驗收：

- [ ] 凍結新功能
- [ ] 先修 `P0/P1`（結算錯誤、流程中斷）
- [ ] 補跑至少 10 局回歸
- [ ] 通過後再進入 Week 2

## 10. 收工輸出（Week 1 結論）

- [ ] 填寫 Day 5 回報摘要
- [ ] 更新 `risk-register-v1.md`
- [ ] 輸出 Week 1 問題 Top 5（含根因）
- [ ] 列出 Week 2 開工第一件任務（升級三選一卡）
