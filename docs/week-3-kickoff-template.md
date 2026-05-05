# Week 3 開工模板

## 1. 週目標

Week 3 目標是把遊戲從「單關可玩」推進到「多關可跑且穩定」：

- 完成 10 關配置與解鎖流程
- 導入 Object Pool（子彈 -> 經驗球 -> 怪物）
- 完成高壓段效能回歸

## 2. 本週輸入文件

- `master-execution-plan-v1.md`
- `object-pool-architecture-v1.md`
- `game-balance-initial-table.md`
- `week-2-retrospective-template.md`
- `risk-register-v1.md`

## 3. 開工前檢查（Start Gate）

- [ ] Week 2 回顧完成
- [ ] Week 2 P0 為 0
- [ ] 三選一卡流程穩定
- [ ] SO 資料參照完整無破洞

未達成先修正，再開 Week 3。

## 4. 本週每日主軸

- Day 11：關卡配置（Level 1~5）與解鎖流程
- Day 12：關卡配置（Level 6~10）與曲線微調
- Day 13：Object Pool 導入（子彈）
- Day 14：Object Pool 導入（經驗球、怪物）
- Day 15：效能回歸 + Week 3 收斂

## 5. 本週必交付物

- [ ] 10 關可進入並可結算
- [ ] 通關可解鎖下一關
- [ ] 子彈/經驗球/怪物完成池化
- [ ] 高壓段 FPS 達標或接近目標

## 6. 本週 KPI

- 10 關流程可用率：100%
- 關卡解鎖正確率：100%
- 低谷 FPS：>= 40
- 平均 FPS（中階機）：>= 50
- 長局 GC spike：顯著下降

## 7. 風險重點

- 風險 1：池化導入後狀態殘留
  - 對策：`OnSpawned/OnDespawned` 強制重置

- 風險 2：關卡數量增加導致平衡崩壞
  - 對策：先確保第 1、5、10 關節點穩定，再插值調整

- 風險 3：效能改善有限
  - 對策：清除殘留 `Destroy` 路徑並加池滿降載策略

## 8. 本週 Smoke Test（每日最小）

- [ ] 每日可跑通至少 3 關
- [ ] 通關後解鎖正常
- [ ] 高壓段無阻斷錯誤
- [ ] 連續 5 局無池化異常

## 9. 失敗回退規則

若本週核心驗收未達標：

- [ ] 暫停新增內容
- [ ] 優先處理池化與流程阻斷問題
- [ ] 重跑 Day 13~Day 15 效能 smoke test
- [ ] 通過後再進 Week 4

## 10. 收工輸出（週五）

- [ ] `week-3-retrospective-template.md` 填寫完成
- [ ] 更新 `risk-register-v1.md`
- [ ] 產出 Week 4 內測發版清單
