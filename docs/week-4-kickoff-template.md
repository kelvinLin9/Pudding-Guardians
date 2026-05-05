# Week 4 開工模板

## 1. 週目標

Week 4 目標是把可玩版本推進到可驗證的內測版本：

- 完成 Internal testing 發版
- 回收可用測試數據與問卷
- 修正阻斷問題並收斂到可上傳狀態

## 2. 本週輸入文件

- `week-3-retrospective-template.md`
- `playtest-protocol-v1.md`
- `google-play-release-checklist.md`
- `risk-register-v1.md`
- `bug-triage-template-v1.md`

## 3. 開工前檢查（Start Gate）

- [ ] Week 3 回顧完成
- [ ] Week 3 P0 為 0
- [ ] 10 關可跑通
- [ ] 內測版可打包（AAB）

未達成先補齊，不直接進 Week 4。

## 4. 本週每日主軸

- Day 16：內測版打包與上傳準備
- Day 17：Internal testing 發版與測試者佈署
- Day 18：回收數據與問卷分析
- Day 19：修正 P0/P1 與回歸
- Day 20：上架前清單核對與週收斂

## 5. 本週必交付物

- [ ] Internal testing 版本可安裝
- [ ] 至少一輪有效回饋數據
- [ ] P0 問題收斂為 0
- [ ] 上架清單完成度達到可進 Week 5

## 6. 本週 KPI

- Crash rate：< 1.5%
- 第 1 關通關率：30% ~ 45%
- 問卷完整率：>= 80%
- 有效樣本數：>= 10（Round 1）

## 7. 風險重點

- 風險 1：測試樣本不足
  - 對策：提前鎖定測試者名單與提醒節奏

- 風險 2：問卷回饋不可用
  - 對策：強制使用統一模板，避免自由格式

- 風險 3：上傳前合規項遺漏
  - 對策：雙人交叉核對 `google-play-release-checklist.md`

## 8. 本週 Smoke Test（每日最小）

- [ ] 安裝與啟動流程正常
- [ ] 進關與結算流程正常
- [ ] 升級與選卡流程正常
- [ ] 無阻斷型 crash

## 9. 失敗回退規則

若本週核心驗收未達標：

- [ ] 暫停新增功能
- [ ] 優先修 `P0/P1`
- [ ] 重跑內測回歸清單
- [ ] 通過後再進 Week 5

## 10. 收工輸出（週五）

- [ ] `week-4-retrospective-template.md` 填寫完成
- [ ] 更新 `risk-register-v1.md`
- [ ] 產出 Week 5 發布前最終任務
