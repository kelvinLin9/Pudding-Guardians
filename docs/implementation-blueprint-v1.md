# 實作藍圖 v1

## 1. 文件目的

本文件提供 MVP 的實作落地藍圖，聚焦：

- 專案資料夾結構
- 核心類別與責任
- 系統依賴順序
- 逐日開發排程（可直接執行）

## 2. 建議資料夾結構（Unity）

```text
Assets/
  _Project/
    Art/
    Audio/
    Prefabs/
      Player/
      Enemies/
      Projectiles/
      UI/
    Scenes/
      Boot.unity
      Lobby.unity
      Battle.unity
      Result.unity
    Scripts/
      Core/
      Gameplay/
      UI/
      Data/
      Systems/
      Utils/
    ScriptableObjects/
      Cards/
      Monsters/
      Levels/
      SpawnProfiles/
    Resources/
      Config/
```

## 3. 核心類別清單與責任

### 3.1 Core（框架）

- `GameBootstrap`
  - 初始化系統、載入設定、切場景入口
- `GameStateMachine`
  - 管理 `Idle/InBattle/LevelUpPause/Paused/Victory/Defeat`
- `EventBus`
  - 發送與訂閱遊戲事件，降低模組耦合
- `SaveService`
  - 負責解鎖進度、設定存讀取

### 3.2 Gameplay（戰鬥）

- `PlayerController`
  - 讀取輸入、驅動位移、處理受傷
- `PlayerStats`
  - 管理玩家即時屬性與加成重算
- `AutoAttackController`
  - 索敵、攻擊節奏、發射投射物
- `ProjectileController`
  - 子彈移動、命中判定、傷害結算
- `EnemyController`
  - 怪物 AI、追蹤、攻擊、死亡
- `EnemySpawner`
  - 依 `SpawnProfile` 進行動態刷怪
- `ExperienceOrb`
  - 經驗球吸收與回傳經驗值
- `LevelTimer`
  - 倒數計時與勝利觸發

### 3.3 Systems（系統）

- `LevelSystem`
  - 經驗累積、升級、需求經驗公式
- `CardSystem`
  - 卡池管理、三選一抽取、效果套用
- `RunDirector`
  - 單局規則總協調（開始、暫停、結束）
- `AnalyticsService`
  - 事件打點排程與送出
- `AudioService`
  - BGM/SFX 播放與音量控制

### 3.4 UI（介面）

- `HUDView`
  - HP、Exp、Level、Timer 更新
- `LevelUpPanel`
  - 三張卡 UI 顯示與選擇回傳
- `PausePanel`
  - 暫停與返回操作
- `ResultPanel`
  - 勝敗、統計顯示、下一步按鈕

### 3.5 Data（資料）

- `CardConfigSO`
- `MonsterConfigSO`
- `LevelConfigSO`
- `SpawnProfileSO`
- `GameBalanceConfigSO`

## 4. 關鍵資料流

### 4.1 戰鬥主循環

1. `RunDirector` 啟動關卡
2. `EnemySpawner` 開始依時間片段刷怪
3. `PlayerController` 移動，`AutoAttackController` 持續攻擊
4. `EnemyController` 死亡後產生 `ExperienceOrb`
5. `LevelSystem` 收到經驗後判定是否升級
6. 升級則切到 `LevelUpPause` 並開啟 `LevelUpPanel`
7. `CardSystem` 套用卡片效果到 `PlayerStats`
8. `LevelTimer` 倒數結束觸發 `Victory`，或玩家死亡觸發 `Defeat`
9. `ResultPanel` 顯示結果並進入下一流程

### 4.2 屬性重算原則

- `PlayerStats` 每次改動以「基礎值 + 卡片修正」重算
- 防止多次疊加造成數值飄移
- 全部戰鬥系統只讀 `PlayerStats` 最終值，不直接改基礎值

## 5. 逐日實作順序（10 個工作天）

## Day 1：專案骨架

- 建立資料夾結構、命名規範、場景骨架
- 完成 `GameBootstrap`、`GameStateMachine` 雛形
- 驗收：可從 `Boot` 進入 `Lobby`

## Day 2：玩家移動與邊界

- 完成 `PlayerController` 位移
- 完成地圖邊界碰撞
- 驗收：玩家可平滑移動且不穿牆

## Day 3：自動攻擊與子彈

- 完成 `AutoAttackController`
- 完成 `ProjectileController` 基礎命中
- 驗收：範圍內有怪時持續攻擊

## Day 4：怪物與生成

- 完成 `EnemyController`（近戰）
- 完成 `EnemySpawner`（時間驅動）
- 驗收：怪物持續生成並追擊玩家

## Day 5：經驗與升級

- 完成 `ExperienceOrb` 與 `LevelSystem`
- 接上 HUD 的等級與經驗條
- 驗收：可正常升級至少 3 次

## Day 6：三選一卡

- 完成 `CardSystem` 與 `LevelUpPanel`
- 完成 6 張卡片效果套用
- 驗收：升級時彈窗顯示三選一且數值生效

## Day 7：關卡結束與結果頁

- 完成 `LevelTimer` 與勝敗邏輯
- 完成 `ResultPanel` 與重試/下一關
- 驗收：3 分鐘勝利或死亡失敗皆可結算

## Day 8：關卡資料化與解鎖

- 建立 `LevelConfigSO` 與 `SpawnProfileSO`
- 完成 `SaveService` 解鎖進度保存
- 驗收：通關解鎖下一關且重啟後仍保留

## Day 9：音效與打點

- 完成 `AudioService`（BGM/SFX）
- 完成 `AnalyticsService` 基本事件
- 驗收：每場都有完整 start/end 事件

## Day 10：效能與穩定

- 加入物件池（怪物、子彈、經驗球）
- 修正主要 bug、完成 Android 測試包
- 驗收：中階機穩定 50 FPS 左右

## 6. 根因導向的技術策略

### 6.1 效能根因：動態建立銷毀過多

- 策略：怪物/子彈/經驗球全面改為 Object Pool
- 指標：GC spike 顯著下降、低谷 FPS 提升

### 6.2 狀態錯亂根因：流程切換分散

- 策略：所有戰鬥狀態只由 `RunDirector + GameStateMachine` 控制
- 指標：不再出現「暫停中仍受傷」等邏輯錯位

### 6.3 數值失衡根因：改值分散且不可追溯

- 策略：全部卡片效果經 `PlayerStats.Recalculate()` 統一計算
- 指標：卡片效果可重現、可追查、可調參

## 7. 完成定義（Implementation DoD）

- 10 關可玩，且每關可正常結算
- 卡片三選一機制穩定且可重複驗證
- 關卡解鎖與存檔無異常
- Android 測試包可在目標裝置安裝並遊玩
- 已建立下一輪優化 backlog（效能、手感、內容擴充）
