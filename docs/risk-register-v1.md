# 專案風險登錄表 v1

## 1. 使用說明

本表用於追蹤 MVP 期間的主要風險，欄位固定如下：

- `機率`：Low / Medium / High
- `影響`：Low / Medium / High
- `等級`：機率與影響綜合判斷
- `觸發指標`：可觀察的預警訊號
- `根因`：真正造成風險的原因
- `應對策略`：預防與緩解方案
- `Owner`：負責人角色

## 2. 風險矩陣

| ID | 風險描述 | 機率 | 影響 | 等級 | 觸發指標 | 根因 | 應對策略 | Owner |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| R01 | 高峰掉幀 | High | High | Critical | 最後 30 秒 FPS < 40 | 大量建立銷毀物件 | 導入 Object Pool + 降載策略 | Client Programmer |
| R02 | 遊戲閃退 | Medium | High | High | 內測 crash rate 上升 | Null 參照與狀態切換競態 | 強制初始化檢查 + 狀態機守門 | Client Programmer |
| R03 | 難度失衡過難 | Medium | High | High | 第 1 關通關率 < 20% | 怪物曲線高於玩家成長 | 降低後段生成率 + 調整卡片倍率 | Game Designer |
| R04 | 難度失衡過易 | Medium | Medium | Medium | 第 1 關通關率 > 70% | 成長曲線過快 | 下修攻速/子彈成長，增菁英壓力 | Game Designer |
| R05 | 升級卡片選擇失效 | Low | High | Medium | 升級後數值未變 | 卡片效果套用路徑分散 | 統一 `PlayerStats.Recalculate()` | Client Programmer |
| R06 | 關卡進度遺失 | Medium | Medium | Medium | 重啟後解鎖消失 | 存檔失敗或壞檔無回退 | 加入版本化存檔與預設回退 | Client Programmer |
| R07 | UI 阻擋操作或誤觸 | Medium | Medium | Medium | 升級彈窗仍能移動/受傷 | 輸入層未依狀態隔離 | 狀態切換時鎖定輸入來源 | UI Engineer |
| R08 | 上架審核延誤 | Medium | High | High | 審核退件 | Data Safety/分級填寫不一致 | 上架前雙人核對合規項目 | Producer |
| R09 | 內測回收品質低 | Medium | Medium | Medium | 問卷無可行結論 | 測試問題設計不具體 | 統一測試腳本與問卷模板 | Producer |
| R10 | 範圍膨脹導致延期 | High | Medium | High | 不斷新增非 MVP 功能 | 缺乏範圍守門機制 | 任何新增需求需經 MVP 評估門 | Producer |

## 3. 每週更新流程

1. 週一更新機率/影響等級
2. 週三檢查觸發指標是否超標
3. 週五確認應對策略執行狀態
4. 連續兩週高風險未下降，升級為阻塞議題

## 4. 升級規則（Escalation）

- `Critical`：24 小時內提出修正方案
- `High`：72 小時內要有可驗證緩解措施
- `Medium`：納入下一個 Sprint 任務
- `Low`：持續監控即可

## 5. 風險指標門檻建議

| 指標 | 預警門檻 | 升級門檻 |
| --- | --- | --- |
| 平均 FPS | < 50 | < 45 |
| 低谷 FPS | < 40 | < 35 |
| Crash rate | > 1.5% | > 3.0% |
| 第 1 關通關率 | < 25% 或 > 65% | < 15% 或 > 75% |
| 平均升級次數 | < 5 或 > 12 | < 4 或 > 14 |

## 6. 根因驗收規則

每個風險關閉前必須具備：

- 已確認的根因描述
- 已實作的修正策略
- 修正前後對照數據
- 回歸測試結果

未滿足以上條件，風險不得標記為 `Closed`。
