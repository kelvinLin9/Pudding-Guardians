# 文件總索引

## 1. 這份索引的用途

這份文件是整個專案文件系統的入口，幫你快速找到：

- 現在應該看哪份文件
- 每一週要執行哪些流程
- 新成員如何在 10 分鐘內接手

## 2. 文件分區地圖

## 2.1 規格與藍圖

- `mvp-spec.md`
- `mvp-system-spec-v1.md`
- `implementation-blueprint-v1.md`
- `master-execution-plan-v1.md`

## 2.2 任務與時程

- `task-breakdown-week1.md`
- `day-1-setup-checklist.md`
- `day-1-live-runbook.md`
- `day-2-to-day-5-execution.md`
- `day-6-to-day-10-execution.md`
- `day-11-to-day-15-execution.md`
- `day-16-to-day-20-execution.md`
- `day-21-to-day-25-execution.md`

## 2.3 每日開工模板

- `day-2-kickoff-template.md`
- `day-3-kickoff-template.md`
- `day-4-kickoff-template.md`
- `day-5-kickoff-template.md`

## 2.4 每週開工與回顧

- `week-0-kickoff-template.md`
- `week-1-retrospective-template.md`
- `week-2-kickoff-template.md`
- `week-2-retrospective-template.md`
- `week-3-kickoff-template.md`
- `week-3-retrospective-template.md`
- `week-4-kickoff-template.md`
- `week-4-retrospective-template.md`
- `week-5-kickoff-template.md`
- `week-5-retrospective-template.md`

## 2.5 技術實作

- `unity-implementation-tasks-v1.md`
- `unity-code-skeleton-v1.md`
- `unity-scriptableobject-templates-v1.md`
- `object-pool-architecture-v1.md`

## 2.6 品質與測試

- `bug-triage-template-v1.md`
- `playtest-protocol-v1.md`
- `risk-register-v1.md`

## 2.7 上架與發佈

- `google-play-release-checklist.md`

## 2.8 平衡與整合

- `game-balance-initial-table.md`
- `integration-checklist-v1.md`

## 3. 新成員 10 分鐘接手路徑

1. 先讀 `master-execution-plan-v1.md`
2. 再讀目前週次的 `week-X-kickoff-template.md`
3. 開工前讀當天 `day-X-kickoff-template.md` 或 `day-X-to-day-Y` 文件
4. 問題回報用 `bug-triage-template-v1.md`
5. 收工用對應 `retrospective` 或 end report 模板

## 4. 依週次使用建議

- Week 0：看 `week-0-kickoff-template.md` + 規格與藍圖文件
- Week 1：看 `task-breakdown-week1.md` + Day 1~5 文件
- Week 2：看 `week-2-kickoff-template.md` + Day 6~10 文件
- Week 3：看 `week-3-kickoff-template.md` + Day 11~15 文件
- Week 4：看 `week-4-kickoff-template.md` + Day 16~20 文件
- Week 5：看 `week-5-kickoff-template.md` + Day 21~25 文件

## 5. 每日必走流程

1. 開工前做 Start Gate
2. 依時間切片完成當日三個主任務
3. 跑當日 smoke test
4. 記錄阻塞與根因
5. 更新風險與明日第一件事

## 6. 文件維護規則

- 新增文件需同步更新此索引
- 文件改動要記錄到 `document-change-log.md`
- 不允許只改執行步驟而不更新驗收條件
