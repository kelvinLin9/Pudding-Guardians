# 文件整合執行清單 v1

## 1. 目標

把現有所有規格文件串成一條可直接執行的路線，
避免「有文件但不知從哪做」的落地斷層。

## 2. 文件對照表

| 文件 | 目的 | 使用時機 |
| --- | --- | --- |
| `mvp-spec.md` | 產品範圍與玩法邊界 | 專案啟動 |
| `mvp-system-spec-v1.md` | 系統規格與欄位定義 | 設計與拆工 |
| `implementation-blueprint-v1.md` | 類別責任與里程碑 | Sprint 規劃 |
| `task-breakdown-week1.md` | 第一週每日任務 | 日常開發 |
| `game-balance-initial-table.md` | 初始數值平衡 | 第一次可玩前 |
| `google-play-release-checklist.md` | 上架與合規流程 | 內測到上架 |
| `unity-implementation-tasks-v1.md` | class/method 細項 | 進入寫碼前 |
| `unity-code-skeleton-v1.md` | C# 骨架模板 | 建立初始程式 |
| `unity-scriptableobject-templates-v1.md` | SO 資料模板 | 資料驅動階段 |
| `object-pool-architecture-v1.md` | 池化效能架構 | 高壓優化階段 |

## 3. 執行階段總覽

1. 啟動與邊界對齊
2. 骨架落地與核心可玩
3. 資料驅動與內容接線
4. 效能治理與穩定化
5. 內測與上架準備

## 4. Phase A：啟動與邊界對齊（Day 0）

- [ ] 用 `mvp-spec.md` 確認「做什麼 / 不做什麼」
- [ ] 用 `mvp-system-spec-v1.md` 確認資料欄位與狀態機
- [ ] 用 `implementation-blueprint-v1.md` 拆第一個 Sprint
- [ ] 建立任務板欄位：`Backlog/Ready/In Progress/Review/Done`

### Phase A 驗收

- [ ] 所有人對 MVP 範圍一致
- [ ] 第一週任務已排程且有負責人

## 5. Phase B：骨架落地與核心可玩（Week 1）

- [ ] 依 `unity-implementation-tasks-v1.md` 建立核心 class
- [ ] 依 `unity-code-skeleton-v1.md` 建立初始腳本
- [ ] 依 `task-breakdown-week1.md` 完成 Day1~Day5 任務
- [ ] 可跑最小閉環：移動 → 自動攻擊 → 怪物死亡 → 結算

### Phase B 驗收

- [ ] 可連續遊玩 10 局無阻斷
- [ ] 無高嚴重度閃退或卡死

## 6. Phase C：資料驅動與內容接線（Week 2）

- [ ] 依 `unity-scriptableobject-templates-v1.md` 建立所有 SO
- [ ] 卡片、怪物、關卡改為讀取 SO
- [ ] 依 `game-balance-initial-table.md` 先做第 1 關平衡
- [ ] 完成 10 關基本可玩配置

### Phase C 驗收

- [ ] 調整數值不需改程式主流程
- [ ] 關卡切換可透過 `LevelConfig` 控制

## 7. Phase D：效能治理與穩定化（Week 3）

- [ ] 依 `object-pool-architecture-v1.md` 導入 PoolManager
- [ ] 子彈先池化，經驗球次之，怪物最後
- [ ] 清除殘留 `Instantiate/Destroy` 路徑
- [ ] 補齊池滿降載策略與監控

### Phase D 驗收

- [ ] 長局 GC spike 明顯降低
- [ ] 中階機平均 FPS 達標（>= 50）

## 8. Phase E：內測與上架準備（Week 4+）

- [ ] 按 `google-play-release-checklist.md` 完整走一次
- [ ] 先上 `Internal testing`，至少一輪修正
- [ ] 收集 playtest 回饋並回填調參
- [ ] 確認商店素材與核心玩法一致

### Phase E 驗收

- [ ] AAB 可安裝且流程完整
- [ ] Play Console 必填項皆完成

## 9. 每週固定節奏

- 週一：規劃本週任務與風險
- 週三：中期回顧（效能/難度/阻塞）
- 週五：可玩版本驗收與下週調整

## 10. 問題追蹤規則

- 問題必記錄：現象、重現步驟、根因判斷、修正策略
- 禁止只做表面補丁，需標註「根因已處理」證據
- 每次調參要附前後數據，避免主觀調整
