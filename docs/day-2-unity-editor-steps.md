# Day 2 Unity Editor 手動接線步驟

## 1. 目標

完成 Day 2 的場景接線，讓玩家可移動、可受傷、可死亡。

## 2. 建立 Player 物件

在 `Battle` 場景建立 `Player`（或用 prefab）：

- 新增 `Rigidbody2D`
  - Body Type：Dynamic
  - Gravity Scale：0
  - Freeze Rotation Z：勾選
- 新增 `CapsuleCollider2D`（或 `CircleCollider2D`）

## 3. 掛上腳本

將以下腳本掛到 `Player`：

- `PlayerStats`
- `PlayerController`
- `PlayerInputProvider`

檢查引用：

- `PlayerController.playerStats` 指向同物件的 `PlayerStats`
- `PlayerController.rb` 指向同物件的 `Rigidbody2D`
- `PlayerInputProvider.playerController` 指向同物件的 `PlayerController`

> 補充：目前腳本已支援自動接線，以上欄位不手動拖也會嘗試自動抓取；  
> 但若 Console 出現 missing reference 錯誤，仍要回來手動補齊。

## 4. 建立地圖邊界

在 `Battle` 場景建立邊界碰撞：

- 建立 `Boundary` 空物件
- 加上 `BoxCollider2D` 或多段 `EdgeCollider2D`
- 勾選 `Is Trigger`：關閉

確保玩家碰撞層會與邊界碰撞層互動。

## 5. 快速受傷測試（建議）

暫時可在 Console 或測試按鍵呼叫：

- `PlayerController.TakeDamage(20f)`

重複呼叫直到 HP 歸零，確認死亡只觸發一次。

## 6. 驗收流程

1. 進入 `Battle` 場景
2. 用 `WASD` 或方向鍵移動 60 秒
3. 嘗試貼牆移動，確認無法出界
4. 觸發 5 次受傷
5. 觸發一次死亡並確認不重複

## 7. 常見問題

- 問題：角色不移動
  - 檢查 `Rigidbody2D` 是否存在且非 Kinematic
  - 檢查 `PlayerInputProvider` 是否掛在同物件

- 問題：角色穿牆
  - 檢查邊界碰撞器是否存在
  - 檢查 Layer Collision Matrix 是否允許碰撞

- 問題：死亡重複觸發
  - 檢查 `PlayerStats.IsDead` 防重入是否生效
