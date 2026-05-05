# Day 6 到 Day 10 執行計畫

## 1. 目標

本計畫把 Week 2 的成長系統拆成每日可執行任務，確保週五可交付「穩定三選一卡 + 資料驅動」。

## 2. Day 6（經驗與升級）

### 2.0 對應實作檔案

- `Assets/_Project/Scripts/Systems/LevelEvents.cs`
- `Assets/_Project/Scripts/Systems/LevelSystem.cs`
- `Assets/_Project/Scripts/Gameplay/ExperienceOrb.cs`
- `Assets/_Project/Scripts/Gameplay/EnemyController.cs`
- `docs/day-6-unity-editor-steps.md`

### 2.1 主任務

- [ ] 完成 `LevelSystem.AddExp()`
- [ ] 完成 `GetRequiredExp(level)` 與升級公式
- [ ] 完成升級事件通知（給 UI / CardSystem）

### 2.2 交付物

- [ ] 擊殺後可累積經驗
- [ ] 可連續升級（一次拿很多經驗）

### 2.3 驗收

- [ ] 升級次數與事件數一致
- [ ] 經驗條更新無倒退或跳值異常

## 3. Day 7（三選一卡）

### 3.0 對應實作檔案

- `Assets/_Project/Scripts/Data/CardEffectType.cs`
- `Assets/_Project/Scripts/Systems/CardSystem.cs`
- `Assets/_Project/Scripts/Systems/RunDirector.cs`
- `Assets/_Project/Scripts/Systems/LevelEvents.cs`
- `Assets/_Project/Scripts/UI/LevelUpPanel.cs`
- `Assets/_Project/Scripts/UI/CardOptionView.cs`
- `docs/day-7-unity-editor-steps.md`

### 3.1 主任務

- [ ] 完成 `CardSystem.DrawThreeChoices()`
- [ ] 完成 `LevelUpPanel` 顯示/選擇流程
- [ ] 完成選卡後回到戰鬥狀態

### 3.2 交付物

- [ ] 升級時可看到 3 張卡
- [ ] 點選卡片後效果可套用

### 3.3 驗收

- [ ] 不抽已滿級卡
- [ ] 無空白卡面或無法點選卡

## 4. Day 8（SO 資料驅動）

### 4.0 對應實作檔案

- `Assets/_Project/Scripts/Data/Configs/CardConfigSO.cs`
- `Assets/_Project/Scripts/Data/Configs/MonsterConfigSO.cs`
- `Assets/_Project/Scripts/Data/Configs/SpawnProfileSO.cs`
- `Assets/_Project/Scripts/Data/Configs/LevelConfigSO.cs`
- `Assets/_Project/Scripts/Data/Configs/CardDatabaseSO.cs`
- `Assets/_Project/Scripts/Data/Configs/LevelDatabaseSO.cs`
- `Assets/_Project/Scripts/Systems/CardSystem.cs`
- `Assets/_Project/Scripts/Gameplay/EnemySpawner.cs`
- `Assets/_Project/Scripts/Gameplay/EnemyController.cs`
- `Assets/_Project/Scripts/Systems/RunDirector.cs`
- `Assets/_Project/Scripts/UI/LevelUpPanel.cs`
- `docs/day-8-unity-editor-steps.md`

### 4.1 主任務

- [ ] 建立 `CardConfigSO` 六張
- [ ] 建立 `MonsterConfigSO` 五種
- [ ] 建立 `LevelConfigSO` 與 `SpawnProfileSO` 第 1 關

### 4.2 交付物

- [ ] 卡片與怪物數值可從 SO 讀取
- [ ] 關卡可透過 `LevelConfig` 控制

### 4.3 驗收

- [ ] 變更 SO 後行為可見
- [ ] 執行期無 null reference

## 5. Day 9（平衡首輪）

### 5.1 主任務

- [ ] 套用第 1 關 `0~180 秒` 曲線
- [ ] 調整卡片倍率到可玩區間
- [ ] 記錄 10 局測試數據

### 5.2 交付物

- [ ] 第 1 關壓力曲線可感知
- [ ] 平均升級次數落在目標區間

### 5.3 驗收

- [ ] 平均死亡時間接近目標
- [ ] 無單一卡片明顯壟斷

## 6. Day 10（收斂與回歸）

### 6.1 主任務

- [ ] 修正 Week 2 `P0/P1` 問題
- [ ] 跑回歸 smoke test（至少 20 局）
- [ ] 填寫 Week 2 回顧

### 6.2 交付物

- [ ] Week 2 可交付版本
- [ ] Week 3 開工輸入清單

### 6.3 驗收

- [ ] 三選一卡穩定
- [ ] SO 驅動穩定
- [ ] 無阻斷型缺陷

## 7. 每日回報模板

- 今日完成：
- 阻塞問題：
- 根因判斷：
- 明日第一件事：

## 8. 本週 DoD

- [ ] 升級系統可連續運作
- [ ] 三選一卡完整可玩
- [ ] 資料改動不需改主流程程式
- [ ] Week 2 回顧與風險更新完成
