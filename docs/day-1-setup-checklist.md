# Day 1 初始化執行清單

## 1. 目標

Day 1 的唯一目標是建立可持續開發的乾淨骨架，不追求內容量，追求後續迭代效率與穩定性。

## 2. 今日輸入文件

- `master-execution-plan-v1.md`
- `task-breakdown-week1.md`
- `unity-implementation-tasks-v1.md`
- `unity-code-skeleton-v1.md`

## 3. Unity 專案初始化

- [ ] 建立 Unity 2D 專案（固定版本，避免多人環境差異）
- [ ] 切換平台到 Android
- [ ] 設定包名（`applicationId`）與公司名稱
- [ ] 設定螢幕方向為直向
- [ ] 建立版本標記（`0.1.0-dev`）

## 4. 專案結構建立

建立以下路徑：

- [ ] `Assets/_Project/Scenes`
- [ ] `Assets/_Project/Scripts/Core`
- [ ] `Assets/_Project/Scripts/Gameplay`
- [ ] `Assets/_Project/Scripts/Systems`
- [ ] `Assets/_Project/Scripts/UI`
- [ ] `Assets/_Project/Scripts/Data`
- [ ] `Assets/_Project/Prefabs`
- [ ] `Assets/_Project/ScriptableObjects`

## 5. 場景骨架建立

- [ ] 建立 `Boot.unity`
- [ ] 建立 `Lobby.unity`
- [ ] 建立 `Battle.unity`
- [ ] 建立 `Result.unity`
- [ ] 把場景加入 Build Settings

## 6. 第一批核心腳本

按順序建立並確認可編譯：

1. [ ] `GameState.cs`
2. [ ] `EventBus.cs`
3. [ ] `GameStateMachine.cs`
4. [ ] `GameBootstrap.cs`（可先最小版本）

## 7. 接線任務

- [ ] 在 `Boot` 場景放置 `GameBootstrap` 物件
- [ ] 建立場景切換入口（先做 `Boot -> Lobby`）
- [ ] 狀態機初始設為 `Idle`
- [ ] 加入基本 Debug log（進場、切狀態、切場景）

## 8. 驗收項目（Day 1 DoD）

- [ ] 專案可正常開啟且無編譯錯誤
- [ ] 可從 `Boot` 進入 `Lobby`
- [ ] `GameStateMachine` 可切換至少兩個狀態
- [ ] 沒有阻斷型錯誤（閃退、場景黑屏）

## 9. 今日常見阻塞與解法

- 問題：場景可開但無法切換
  - 根因：場景未加入 Build Settings
  - 解法：補上四個場景並確認索引

- 問題：切到 Android 後資源異常
  - 根因：平台切換後未重建資源
  - 解法：重新 Reimport 關鍵資源並重啟 Unity

- 問題：腳本循環依賴
  - 根因：`Core` 與 `Gameplay` 互相引用
  - 解法：把共用型別下沉到 `Data` 或 `Core`

## 10. 下班前輸出

- [ ] 更新 `risk-register-v1.md`（至少填 1 條當日風險）
- [ ] 記錄 Day 1 實際完成項與未完成項
- [ ] 指派 Day 2 主要任務 owner
