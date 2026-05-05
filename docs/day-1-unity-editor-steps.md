# Day 1 Unity Editor 手動接線步驟

## 1. 目標

完成 Day 1 的 Unity Editor 手動設定，讓 `Boot -> Lobby` 能成功運作。

## 2. 建立場景

在 `Assets/_Project/Scenes` 建立以下場景：

- `Boot.unity`
- `Lobby.unity`
- `Battle.unity`
- `Result.unity`

## 3. 設定 Build Settings

1. 開啟 `File -> Build Settings`
2. 點選 `Add Open Scenes` 依序加入四個場景
3. 確認順序為：
   - `Boot`
   - `Lobby`
   - `Battle`
   - `Result`

## 4. Boot 場景接線

1. 開啟 `Boot.unity`
2. 建立空物件 `GameRoot`
3. 掛上 `GameStateMachine` 組件
4. 掛上 `GameBootstrap` 組件
5. 在 `GameBootstrap` 的 `Lobby Scene Name` 填入 `Lobby`
6. 把同物件上的 `GameStateMachine` 指到 `GameBootstrap.gameStateMachine`

## 5. 驗證流程

1. Play `Boot.unity`
2. 確認會自動切到 `Lobby`
3. 停止播放，再次播放確認可重複成功

## 6. 常見問題

- 問題：沒有切場景
  - 檢查 `Lobby` 是否已加入 Build Settings
- 問題：切場景後報錯
  - 檢查 `Lobby Scene Name` 是否拼寫完全一致
- 問題：重複建立 `GameBootstrap`
  - 檢查是否在多個場景放了相同物件
