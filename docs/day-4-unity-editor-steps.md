# Day 4 Unity Editor 手動接線步驟

## 1. 目標

完成 Day 4 接線，讓怪物可持續生成並追擊玩家。

## 2. 建立 Spawner 物件

在 `Battle` 場景建立空物件 `EnemySpawner`，掛上 `EnemySpawner` 腳本。

## 3. 設定基本參數

- `Player Target`：拖入 `Player` 物件（可空，腳本也會嘗試自動抓）
- `Spawn Radius`：建議先設 `10`
- `Segments`：先建立 2 段即可測

## 4. 建立兩段波次（最小可測）

### Segment 1（0~30 秒）

- `Start Time`: `0`
- `End Time`: `30`
- `Spawn Per Second`: `1.2`
- `Entries`: 加入至少 1 個 `Enemy` prefab（權重 `100`）

### Segment 2（30~60 秒）

- `Start Time`: `30`
- `End Time`: `60`
- `Spawn Per Second`: `1.8`
- `Entries`: 同樣加入 `Enemy` prefab（可多個權重）

## 5. 驗證流程

1. Play `Battle` 場景
2. 觀察 0~30 秒刷怪速度
3. 觀察 30~60 秒刷怪速度是否提高
4. 確認怪物會追向玩家
5. 確認怪物不會生成在玩家中心點

## 6. 常見問題

- 問題：完全不刷怪
  - 檢查 `Segments` 是否有資料
  - 檢查 `Entries` 是否有指定 prefab

- 問題：怪物刷出但不追人
  - 檢查 `Player Target` 是否正確
  - 檢查 `EnemyController` 是否掛在 prefab

- 問題：刷怪忽快忽慢
  - 檢查 `Spawn Per Second` 設定是否合理
  - 確認 `Start/End Time` 沒有重疊或空窗
