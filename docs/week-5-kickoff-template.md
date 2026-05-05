# Week 5 開工模板

## 1. 週目標

Week 5 是發佈最終週，目標是完成：

- 發佈候選版最終回歸
- Google Play 提交與審核追蹤
- 上線後 72 小時監控啟動

## 2. 本週輸入文件

- `week-4-retrospective-template.md`
- `google-play-release-checklist.md`
- `risk-register-v1.md`
- `bug-triage-template-v1.md`
- `master-execution-plan-v1.md`

## 3. 開工前檢查（Start Gate）

- [ ] Week 4 回顧完成
- [ ] Week 4 P0 為 0
- [ ] Week 4 P1 已修完或有可接受風險聲明
- [ ] 內測結果顯示可進入上架階段

未達成先補齊，不直接進 Week 5。

## 4. 本週每日主軸

- Day 21：Release Candidate（RC）打包與最終回歸
- Day 22：商店頁素材與文案最終校對
- Day 23：提交上架與審核追蹤
- Day 24：問題回應與備援版準備
- Day 25：72h 監控計畫啟動與週結案

## 5. 本週必交付物

- [ ] 可提交的 RC 版本
- [ ] 商店頁全部必填項完成
- [ ] 上架提交成功
- [ ] 上線後監控儀表與應對流程就緒

## 6. 本週 KPI

- 發佈前 P0：0
- 發佈前 P1：0（或有明確風險簽核）
- Crash rate（72h）：< 1.5%
- ANR rate（72h）：維持低風險區間
- 商店頁完成度：100%

## 7. 風險重點

- 風險 1：審核退件
  - 對策：提交前雙人核對 Data Safety、分級與隱私政策

- 風險 2：上線後即時崩潰
  - 對策：準備熱修流程與備援版本

- 風險 3：商店資訊與實際內容不一致
  - 對策：最後一天做逐項對讀驗證

## 8. 本週 Smoke Test（每日最小）

- [ ] 安裝啟動正常
- [ ] 進關與結算正常
- [ ] 升級三選一卡正常
- [ ] 關卡解鎖與存檔正常
- [ ] 無阻斷型 crash

## 9. 失敗回退規則

若本週未達提交條件：

- [ ] 停止提交，先修阻斷問題
- [ ] 啟動 RC-1 -> RC-2 版本迭代
- [ ] 每次修正後跑最終回歸清單
- [ ] 通過後再重提審核

## 10. 收工輸出（週五）

- [ ] `week-5-retrospective-template.md` 填寫完成
- [ ] 更新 `risk-register-v1.md`
- [ ] 產出 v1.1 版本規劃輸入
