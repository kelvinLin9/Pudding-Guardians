# Unity 實作任務清單 v1

## 1. 文件目標

本文件將 MVP 系統拆成可直接實作的 Unity 任務，
粒度到 `class` 與 `method` 層級，並附上事件介面與驗收點。

## 2. 開發原則

- 單一職責：每個 class 只做一件核心工作
- 事件驅動：模組之間優先透過 `EventBus` 溝通
- 可測可調：數值從設定載入，不硬寫在流程內
- 根因修正：先解決架構問題，再調參數

## 3. Core 模組任務

### 3.1 `GameBootstrap`

- **責任**
  - 啟動遊戲與初始化服務
  - 載入全域設定與第一個可互動場景
- **必做方法**
  - `void InitializeServices()`
  - `void LoadGlobalConfigs()`
  - `void EnterLobby()`
- **驗收**
  - 啟動後可穩定進入 `Lobby`
  - 重進場景不重複初始化單例

### 3.2 `GameStateMachine`

- **責任**
  - 管理流程狀態轉換與狀態副作用
- **必做方法**
  - `void EnterState(GameState next)`
  - `void ExitState(GameState current)`
  - `bool CanTransition(GameState from, GameState to)`
  - `GameState GetCurrentState()`
- **驗收**
  - 禁止非法轉換（例如 `Defeat -> InBattle` 直跳）
  - 狀態切換具事件通知

### 3.3 `EventBus`

- **責任**
  - 遊戲內事件註冊、廣播、解除註冊
- **必做方法**
  - `void Subscribe<T>(Action<T> handler)`
  - `void Unsubscribe<T>(Action<T> handler)`
  - `void Publish<T>(T evt)`
- **驗收**
  - 重進關卡不殘留舊訂閱
  - 不因 listener 例外導致全域中斷

### 3.4 `SaveService`

- **責任**
  - 保存關卡解鎖、設定值、教學狀態
- **必做方法**
  - `void SaveProgress(PlayerProgress data)`
  - `PlayerProgress LoadProgress()`
  - `void SaveSettings(GameSettings settings)`
  - `GameSettings LoadSettings()`
- **驗收**
  - 檔案不存在時回退預設值
  - 壞檔時不閃退且可重建

## 4. Gameplay 模組任務

### 4.1 `PlayerStats`

- **責任**
  - 保存基礎屬性與卡片加成
  - 對外提供最終戰鬥屬性
- **必做方法**
  - `void SetBaseStats(BaseStats baseStats)`
  - `void ApplyModifier(StatModifier modifier)`
  - `void Recalculate()`
  - `float GetValue(StatType type)`
- **驗收**
  - 重複升級不發生浮動誤差擴大
  - 屬性改動後 UI 即時更新

### 4.2 `PlayerController`

- **責任**
  - 處理移動輸入、位移、受傷、死亡
- **必做方法**
  - `void SetMoveInput(Vector2 input)`
  - `void TickMovement(float deltaTime)`
  - `void TakeDamage(float amount)`
  - `void Heal(float amount)`
- **驗收**
  - 玩家不可出界
  - `CurrentHP <= 0` 只觸發一次死亡事件

### 4.3 `AutoAttackController`

- **責任**
  - 定時索敵並發射投射物
- **必做方法**
  - `void TickAttack(float deltaTime)`
  - `EnemyController FindNearestTarget()`
  - `void FireAt(EnemyController target)`
  - `bool HasValidTarget()`
- **驗收**
  - 無目標不開火
  - 攻速調整後射擊間隔正確變化

### 4.4 `ProjectileController`

- **責任**
  - 子彈飛行、命中、回收
- **必做方法**
  - `void Initialize(ProjectileContext context)`
  - `void TickMove(float deltaTime)`
  - `void OnHit(IDamageable target)`
  - `void Despawn()`
- **驗收**
  - 命中後只結算一次傷害
  - 超時或超距離會回收

### 4.5 `EnemyController`

- **責任**
  - 怪物移動、攻擊、受傷、死亡
- **必做方法**
  - `void Initialize(MonsterConfigSO config)`
  - `void TickAI(float deltaTime, Transform player)`
  - `void TakeDamage(float amount)`
  - `void Die()`
- **驗收**
  - 死亡事件會觸發掉落與計分
  - 遠程怪可按間隔發射投射物

### 4.6 `EnemySpawner`

- **責任**
  - 根據時間段與權重生成怪物
- **必做方法**
  - `void StartSpawn(LevelConfigSO levelConfig)`
  - `void TickSpawn(float elapsedSec)`
  - `Vector2 GetSpawnPosition()`
  - `MonsterConfigSO RollMonsterByWeight()`
- **驗收**
  - 怪物不會生成在玩家碰撞體內
  - 時間後段怪物壓力可觀察上升

### 4.7 `ExperienceOrb`

- **責任**
  - 經驗球吸附與回傳經驗
- **必做方法**
  - `void Initialize(int expValue)`
  - `void TryCollect(Transform player)`
  - `void Collect()`
- **驗收**
  - 吸收時經驗條正確增加
  - 物件回收不殘留碰撞狀態

## 5. Systems 模組任務

### 5.1 `LevelSystem`

- **責任**
  - 管理經驗、等級、升級觸發
- **必做方法**
  - `void AddExp(int amount)`
  - `int GetRequiredExp(int level)`
  - `bool TryLevelUp()`
  - `int GetCurrentLevel()`
- **驗收**
  - 單次大量經驗可連續升級
  - 升級事件數量與實際等級一致

### 5.2 `CardSystem`

- **責任**
  - 組卡池、抽三選一、套用卡片效果
- **必做方法**
  - `List<CardConfigSO> DrawThreeChoices()`
  - `bool IsCardAvailable(CardConfigSO card)`
  - `void PickCard(string cardId)`
  - `void ApplyCardEffect(CardConfigSO card)`
- **驗收**
  - 已滿級卡不再抽出
  - 卡片描述與實際效果一致

### 5.3 `RunDirector`

- **責任**
  - 協調單局開始、暫停、勝敗與結算
- **必做方法**
  - `void StartRun(LevelConfigSO level)`
  - `void PauseRun()`
  - `void ResumeRun()`
  - `void EndRun(RunResult result)`
- **驗收**
  - 暫停時不扣血、不刷新、不計時
  - 勝敗只進一次 `Result`

### 5.4 `AnalyticsService`

- **責任**
  - 送出遊玩事件與必要欄位
- **必做方法**
  - `void TrackSessionStart()`
  - `void TrackLevelStart(int levelId, string runId)`
  - `void TrackLevelUp(int level)`
  - `void TrackCardPick(string cardId, int level)`
  - `void TrackRunEnd(bool isClear)`
- **驗收**
  - 每局至少有 `start` 與 `end`
  - 事件送出失敗不阻塞主流程

### 5.5 `AudioService`

- **責任**
  - 管理 BGM/SFX 播放與音量
- **必做方法**
  - `void PlayBgm(string key)`
  - `void StopBgm()`
  - `void PlaySfx(string key)`
  - `void SetBgmVolume(float value)`
  - `void SetSfxVolume(float value)`
- **驗收**
  - 場景切換不重疊播放 BGM
  - 音量設定可持久化

## 6. UI 模組任務

### 6.1 `HUDView`

- **必做方法**
  - `void Bind(PlayerStats stats, LevelSystem levelSystem)`
  - `void SetHp(float current, float max)`
  - `void SetExp(float current, float required)`
  - `void SetTimer(float remainSec)`
- **驗收**
  - 戰鬥資訊即時更新且無明顯延遲

### 6.2 `LevelUpPanel`

- **必做方法**
  - `void Show(List<CardConfigSO> cards)`
  - `void Hide()`
  - `void OnClickCard(string cardId)`
- **驗收**
  - 顯示 3 張卡並只可選 1 張
  - 點擊後面板關閉並回到戰鬥

### 6.3 `ResultPanel`

- **必做方法**
  - `void Show(RunResultData data)`
  - `void OnClickRetry()`
  - `void OnClickNextLevel()`
  - `void OnClickBackToLobby()`
- **驗收**
  - 三個按鈕流程都能正常工作

## 7. 事件介面定義（第一版）

- `OnRunStarted(levelId, runId)`
- `OnRunPaused()`
- `OnRunResumed()`
- `OnRunEnded(result, levelId, runId)`
- `OnEnemyKilled(monsterId, expValue)`
- `OnPlayerDamaged(amount, currentHp)`
- `OnPlayerDied()`
- `OnExpGained(amount, totalExp)`
- `OnLevelUp(newLevel)`
- `OnCardChoicesGenerated(cardIds[])`
- `OnCardPicked(cardId)`

## 8. 實作順序（建議）

1. `Core`：`GameBootstrap`、`GameStateMachine`、`EventBus`
2. `Gameplay`：`PlayerController`、`EnemyController`、`AutoAttackController`
3. `Systems`：`LevelSystem`、`RunDirector`
4. `CardSystem` + `LevelUpPanel`
5. `ResultPanel` + `SaveService`
6. `AudioService` + `AnalyticsService`
7. 最後整體回歸與效能優化

## 9. 每個任務的完成定義（DoD）

- 有 method 簽名與最小可執行邏輯
- 有對應事件發送或接收
- 有至少 1 個正向驗收案例
- 有至少 1 個錯誤邊界案例
- 不新增高嚴重度 linter 問題

## 10. 下一份文件建議

完成本文件後，建議立刻新增 `docs/unity-code-skeleton-v1.md`，
內容是每個核心 class 的程式骨架範本，
可直接複製到 Unity 專案內作為起始檔案。
