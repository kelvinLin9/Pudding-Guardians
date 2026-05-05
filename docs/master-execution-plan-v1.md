# 專案總控執行計畫 v1

## 1. 目的

本文件是整套開發文件的總入口，將你目前已建立的規格、任務、數值、測試與上架文件，整合成單一執行時間線。

## 2. 文件入口順序

依照以下順序閱讀與執行：

1. `mvp-spec.md`
2. `mvp-system-spec-v1.md`
3. `implementation-blueprint-v1.md`
4. `task-breakdown-week1.md`
5. `unity-implementation-tasks-v1.md`
6. `unity-code-skeleton-v1.md`
7. `unity-scriptableobject-templates-v1.md`
8. `game-balance-initial-table.md`
9. `object-pool-architecture-v1.md`
10. `playtest-protocol-v1.md`
11. `risk-register-v1.md`
12. `google-play-release-checklist.md`

## 3. 時程總覽

- 第 0 週：規格對齊與環境建置
- 第 1 週：核心可玩閉環
- 第 2 週：升級三選一卡與資料驅動
- 第 3 週：多關卡內容與效能治理
- 第 4 週：內測迭代與上架準備

## 4. 第 0 週（Kickoff）

### 4.1 輸入文件

- `mvp-spec.md`
- `mvp-system-spec-v1.md`
- `implementation-blueprint-v1.md`

### 4.2 主要任務

- [ ] 確認 MVP 範圍與不做項
- [ ] 確認系統欄位與狀態機
- [ ] 建立任務看板與責任分工

### 4.3 交付物

- [ ] 已排程的 Sprint Backlog
- [ ] 風險初版（`risk-register-v1.md` 初始化）

### 4.4 驗收

- [ ] 團隊對 MVP 邊界理解一致
- [ ] 無重大規格歧義

## 5. 第 1 週（核心可玩閉環）

### 5.1 輸入文件

- `task-breakdown-week1.md`
- `unity-implementation-tasks-v1.md`
- `unity-code-skeleton-v1.md`

### 5.2 每日節奏

- Day 1：場景流程 + 狀態機
- Day 2：玩家移動 + 生命系統
- Day 3：自動攻擊 + 子彈命中
- Day 4：怪物 AI + 刷怪器
- Day 5：計時勝敗 + 結算頁 + smoke test

### 5.3 交付物

- [ ] 可完整跑完單局 3 分鐘
- [ ] 可從大廳進關並回到結算

### 5.4 驗收

- [ ] 連續 10 局無阻斷（閃退/卡死）
- [ ] 主要流程已可 Demo

## 6. 第 2 週（成長系統與資料驅動）

### 6.1 輸入文件

- `unity-scriptableobject-templates-v1.md`
- `game-balance-initial-table.md`

### 6.2 主要任務

- [ ] 建立 `Card/Monster/Level/SpawnProfile` SO
- [ ] 串接升級三選一卡
- [ ] 套用第 1 關初始數值曲線

### 6.3 交付物

- [ ] 6 張卡可抽取並生效
- [ ] 5 種怪可配置並正常生成

### 6.4 驗收

- [ ] 調整數值不需改主流程程式
- [ ] 三選一卡無空卡/死卡問題

## 7. 第 3 週（內容擴充與效能治理）

### 7.1 輸入文件

- `object-pool-architecture-v1.md`
- `risk-register-v1.md`

### 7.2 主要任務

- [ ] 完成 10 關配置與解鎖
- [ ] 導入 Object Pool（子彈 → 經驗球 → 怪物）
- [ ] 池滿降載策略實作

### 7.3 交付物

- [ ] 10 關可進入並結算
- [ ] 高壓段性能穩定版本

### 7.4 驗收

- [ ] 中階機平均 FPS >= 50
- [ ] 長局 GC spike 顯著下降

## 8. 第 4 週（內測迭代與上架）

### 8.1 輸入文件

- `playtest-protocol-v1.md`
- `google-play-release-checklist.md`

### 8.2 主要任務

- [ ] Internal testing 發版與回收
- [ ] 根據數據調整難度曲線
- [ ] 補齊商店素材與合規設定

### 8.3 交付物

- [ ] 至少 1 輪可驗證的內測報告
- [ ] 可上傳與安裝的 AAB

### 8.4 驗收

- [ ] Crash rate < 1.5%
- [ ] 第 1 關通關率落在目標區間

## 9. 每週固定管理節點

- 週一：更新 `risk-register-v1.md`
- 週三：檢查 KPI（FPS、通關率、死亡時間）
- 週五：可玩版本驗收與下週調整

## 10. 決策規則（避免補丁式開發）

- 問題處理順序：現象 -> 根因 -> 修正 -> 數據驗證
- 任何高嚴重度問題都要附根因與回歸結果
- 未達驗收門檻不進下一階段

## 11. 階段進出條件

### 11.1 進入下一階段必須滿足

- [ ] 本階段交付物全部完成
- [ ] 本階段驗收指標全部達標
- [ ] 風險表中無未控管的 `Critical` 項

### 11.2 退回前一階段條件

- [ ] 新增阻斷型 bug
- [ ] 效能跌破升級門檻
- [ ] 核心流程可玩性受破壞

## 12. 最終完成定義（Project DoD）

視為 MVP 完成，必須同時滿足：

- [ ] 10 關完整可玩
- [ ] 升級三選一卡穩定
- [ ] 中階 Android 裝置流暢可玩
- [ ] 完成 Google Play 內測上傳與安裝驗證
- [ ] 有下一版優化 backlog（平衡、內容、商業化）
