# Day 7 Unity Editor 手動接線步驟

## 1. 目標

完成 Day 7 接線，打通「升級 -> 三選一卡 -> 套用效果 -> 回到戰鬥」。

## 2. 建立 LevelUpPanel UI

在 `Battle` 場景 Canvas 下建立：

- `LevelUpPanel`（整體面板）
- 三個卡片按鈕（`CardOptionView`）
  - 每個按鈕內放 `TitleText` 與 `DescriptionText`

將三個卡片按鈕物件掛上 `CardOptionView`。

## 3. 掛接 LevelUpPanel

1. 在 `LevelUpPanel` 根物件掛上 `LevelUpPanel` 腳本
2. 將三個 `CardOptionView` 拖進 `Option Views` 清單
3. `LevelUpPanel` 物件預設可維持啟用，腳本會在 `Awake` 自動隱藏

## 4. 掛接 CardSystem

在 `Battle` 場景建立空物件 `CardSystem` 並掛上 `CardSystem` 腳本：

- `Player Stats`：拖入 `Player` 身上的 `PlayerStats`
- `Level Up Panel`：拖入 `LevelUpPanel` 物件
- `Cards`：可先用預設（腳本會自帶 4 張）

## 5. RunDirector 與升級暫停

`RunDirector` 已會自動訂閱：

- `LevelUpEvent`：切到 `LevelUpPause` 並暫停時間
- `CardPickedEvent`：回到 `InBattle` 並恢復時間

通常不需要額外手動接線，只要確保 `RunDirector` 在 `Battle` 場景啟用。

## 6. 驗證流程

1. 進入 `Battle`
2. 擊殺怪物直到升級
3. 確認跳出三選一卡面板
4. 點一張卡後面板關閉並回到戰鬥
5. 觀察角色能力有變化（例如攻速、移速、HP）

## 7. 常見問題

- 問題：升級了但沒跳面板
  - 檢查 `CardSystem` 是否存在且啟用
  - 檢查 `LevelUpPanel` 是否正確指定

- 問題：點卡片沒反應
  - 檢查 `CardOptionView` 是否掛在按鈕物件
  - 檢查按鈕是否可互動（Interactable）

- 問題：選卡後仍停在暫停狀態
  - 檢查 `RunDirector` 是否存在
  - 檢查 `CardPickedEvent` 是否有發出（可先加 log）
