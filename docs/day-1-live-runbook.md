# Day 1 即時執行手冊

## 1. 目標

今天只做一件事：完成可穩定進入 `Lobby` 的核心骨架，並留下可接續 Day 2 的乾淨狀態。

## 2. 任務切片（建議）

### 0:00 - 0:30（環境與骨架）

- [ ] 建立 Unity 專案與 Android 平台設定
- [ ] 建立 `Assets/_Project` 目錄結構
- [ ] 建立四個場景：`Boot/Lobby/Battle/Result`

### 0:30 - 1:30（Core 腳本）

- [ ] 建立 `GameState.cs`
- [ ] 建立 `EventBus.cs`
- [ ] 建立 `GameStateMachine.cs`
- [ ] 建立 `GameBootstrap.cs` 最小版本

### 1:30 - 2:00（接線）

- [ ] 在 `Boot` 場景掛 `GameBootstrap`
- [ ] 加入 Build Settings 場景清單
- [ ] 完成 `Boot -> Lobby` 切換

### 2:00 - 2:30（基本驗收）

- [ ] 啟動遊戲可進入 `Lobby`
- [ ] 狀態可從 `Idle` 切到至少另一個狀態
- [ ] Console 無阻斷型錯誤

### 2:30 - 3:00（收尾）

- [ ] 更新 `risk-register-v1.md` 今日風險
- [ ] 補齊 Day 1 完成記錄
- [ ] 指派 Day 2 owner 與第一件任務

## 3. 當日硬門檻（沒達成不收工）

- [ ] 專案可開啟且可編譯
- [ ] `Boot -> Lobby` 可穩定通過
- [ ] 所有核心腳本均可編譯
- [ ] 有完整 Day 1 收工回報

## 4. 卡住時處理順序

1. 先確認場景是否已加入 Build Settings
2. 再檢查腳本命名與 namespace 是否一致
3. 再檢查物件是否真的掛在場景
4. 最後才進入深層除錯

## 5. 今日禁止事項

- 不做升級卡片
- 不做怪物平衡
- 不做上架素材
- 不做額外功能擴張

以上都延後到對應日程，避免 Day 1 失焦。
