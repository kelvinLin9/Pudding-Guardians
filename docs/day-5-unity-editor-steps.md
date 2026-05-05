# Day 5 Unity Editor 手動接線步驟

## 1. 目標

完成 Day 5 接線，讓 `Battle -> Result -> Lobby/Battle` 流程可跑通。

## 2. Battle 場景設定

### 2.1 建立 RunDirector 物件

1. 在 `Battle` 場景建立空物件 `RunDirector`
2. 掛上 `RunDirector` 腳本
3. 設定欄位：
   - `Run Duration Seconds`：`180`
   - `Level Id`：`1`
   - `Result Scene Name`：`Result`
   - `Game State Machine`：可手動指定（也可讓腳本自動抓）

### 2.2 確保敵人死亡事件可觸發

- `EnemyController` 已在死亡時發布 `EnemyDiedEvent`
- 不需額外接線，但要確認敵人 prefab 用的是新腳本

## 3. Result 場景設定

### 3.1 建立 UI

建立 Canvas，放以下文字元件（`Text`）：

- `TitleText`
- `LevelText`
- `KillText`
- `SurvivalText`

### 3.2 建立按鈕

新增兩顆按鈕：

- `RetryButton`
- `BackToLobbyButton`

### 3.3 掛上 ResultPanel

1. 建立空物件 `ResultPanel`
2. 掛 `ResultPanel` 腳本
3. 將四個 `Text` 拖到對應欄位
4. 按鈕事件綁定：
   - `RetryButton` -> `ResultPanel.OnClickRetry()`
   - `BackToLobbyButton` -> `ResultPanel.OnClickBackToLobby()`

## 4. Build Settings 確認

確保四個場景都在 Build Settings：

- `Boot`
- `Lobby`
- `Battle`
- `Result`

## 5. 驗收流程

1. 進入 `Battle`
2. 等待時間到 0，確認進 `Result` 且顯示 `Victory`
3. 再跑一次，讓玩家死亡，確認顯示 `Defeat`
4. 點 `Retry`，確認回到 `Battle`
5. 點 `BackToLobby`，確認回到 `Lobby`

## 6. 常見問題

- 問題：時間到但不跳場景
  - 檢查 `Result Scene Name` 是否正確
  - 檢查 `Result` 是否在 Build Settings

- 問題：結算資料全空
  - 檢查是否透過 `RunDirector.EndRun()` 結束
  - 檢查 `RunResultRuntime.HasResult` 是否為 true

- 問題：按鈕沒反應
  - 檢查 Button `OnClick` 綁定對象
  - 檢查 `ResultPanel` 是否在場景中啟用
