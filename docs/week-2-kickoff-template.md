# Week 2 開工模板

## 1. 週目標

Week 2 目標是把「可玩閉環」升級為「可成長閉環」：

- 完成升級與三選一卡
- 完成 ScriptableObject 資料驅動
- 完成第 1 關第一輪數值平衡

## 2. 本週輸入文件

- `master-execution-plan-v1.md`
- `unity-scriptableobject-templates-v1.md`
- `unity-implementation-tasks-v1.md`
- `game-balance-initial-table.md`
- `playtest-protocol-v1.md`

## 3. 開工前檢查（Start Gate）

- [ ] Week 1 回顧完成
- [ ] Week 1 P0 問題為 0
- [ ] Week 1 P1 問題均有排程
- [ ] 戰鬥主流程可穩定走完

未達成則先清理，再開始 Week 2。

## 4. 本週每日主軸

- Day 6：經驗與升級系統
- Day 7：三選一卡與效果套用
- Day 8：卡片/怪物/關卡 SO 建置與接線
- Day 9：第 1 關平衡首輪 + 10 關配置草稿
- Day 10：Week 2 回歸測試與收斂

## 5. 本週必交付物

- [ ] 升級條件可觸發且可連續升級
- [ ] 三選一卡穩定顯示與選擇
- [ ] 卡片效果可正確套用到屬性
- [ ] 核心數值已搬到 SO，可不改碼調整

## 6. 本週 KPI

- 升級觸發成功率：100%
- 空卡/死卡發生率：0%
- 第 1 關平均升級次數：6~10 次
- 第 1 關平均死亡時間：120~170 秒

## 7. 風險重點

- 風險 1：卡片效果套用路徑分散，導致數值錯亂
  - 對策：統一走 `PlayerStats.Recalculate()`

- 風險 2：SO 參照斷裂造成執行期 null
  - 對策：加載入時驗證與 fallback

- 風險 3：平衡調整主觀化
  - 對策：調整前後必附數據與測試記錄

## 8. 本週 Smoke Test（每日最小）

- [ ] 可正常升級至少 3 次
- [ ] 每次升級都出現卡片選擇
- [ ] 選卡後屬性立即生效
- [ ] 重開場景後功能仍正常

## 9. 失敗回退規則

若本週核心驗收未達標：

- [ ] 暫停新增功能
- [ ] 優先修 `P0/P1` 成長系統問題
- [ ] 重跑 Day 6~Day 10 核心 smoke test
- [ ] 通過後再進 Week 3

## 10. 收工輸出（週五）

- [ ] `week-2-retrospective-template.md` 填寫完成
- [ ] 更新 `risk-register-v1.md`
- [ ] 產出 Week 3 開工第一件任務
