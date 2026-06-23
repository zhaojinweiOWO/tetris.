using System.Collections.Generic;
using UnityEngine;

// 俄羅斯方塊控制器
// 負責控制目前正在下降的方塊
// 包含移動、旋轉、軟降、硬降、HOLD、鎖定方塊等功能
public class TetrisPieceController : MonoBehaviour
{
    // 目前方塊的種類，1~7 對應 I、J、L、O、S、T、Z
    public int type;

    // 目前方塊的形狀資料，用二維陣列表示
    // NonSerialized 代表 Unity 不會嘗試在 Inspector 儲存這個二維陣列
    [System.NonSerialized]
    public int[,] shape;

    // 方塊在棋盤格子座標中的位置
    public Vector2Int gridPos;

    // 儲存這個方塊實際顯示出來的小方塊物件
    public List<GameObject> blocks = new List<GameObject>();

    // 自動下落計時器
    float fallTimer = 0f;

    // 避免同一顆方塊重複鎖定
    bool isLocked = false;

    // 初始化方塊
    public void Init(int pieceType, int[,] pieceShape, Vector2Int startPos)
    {
        // 初始化時設定為尚未鎖定
        isLocked = false;

        // 設定方塊種類
        type = pieceType;

        // 複製方塊形狀，避免直接修改原始形狀資料
        shape = TetrisShape.Clone(pieceShape);

        // 設定方塊出生位置
        gridPos = startPos;

        // 建立方塊顯示物件
        CreateBlocks();

        // 更新方塊畫面位置
        UpdateVisual();

        // 更新落點提示
        TetrisGhostPiece.I.UpdateGhost(this);
    }

    void Update()
    {
        // 如果方塊已鎖定，就不再處理
        if (isLocked) return;

        // 如果遊戲未開始，不處理操作
        if (!TetrisGameManager.I.isPlaying) return;

        // 如果遊戲暫停，不處理操作
        if (TetrisGameManager.I.isPaused) return;

        // 如果遊戲結束，不處理操作
        if (TetrisGameManager.I.isGameOver) return;

        // 處理玩家輸入
        HandleInput();

        // 累加下落時間
        fallTimer += Time.deltaTime;

        // 到達下落間隔時，自動下降一格
        if (fallTimer >= TetrisGameManager.I.GetFallTime())
        {
            SoftDrop();
            fallTimer = 0f;
        }
    }

    // 處理鍵盤輸入
    void HandleInput()
    {
        // 左方向鍵：向左移動
        if (Input.GetKeyDown(KeyCode.LeftArrow))
            TryMove(Vector2Int.left);

        // 右方向鍵：向右移動
        if (Input.GetKeyDown(KeyCode.RightArrow))
            TryMove(Vector2Int.right);

        // 下方向鍵：軟降一格
        if (Input.GetKeyDown(KeyCode.DownArrow))
            SoftDrop();

        // 上方向鍵：旋轉方塊
        if (Input.GetKeyDown(KeyCode.UpArrow))
            TryRotate();

        // 空白鍵：硬下墜
        if (Input.GetKeyDown(KeyCode.Space))
            HardDrop();

        // Shift 鍵：使用 HOLD 功能
        if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift))
            TetrisHoldManager.I.Hold(this);
    }

    // 建立目前方塊的所有小方塊物件
    void CreateBlocks()
    {
        // 重新建立方塊前，先清除落點提示
        TetrisGhostPiece.I.ClearGhost();

        // 刪除原本的小方塊物件
        foreach (GameObject b in blocks)
        {
            if (b != null)
                Destroy(b);
        }

        // 清空小方塊清單
        blocks.Clear();

        // 取得方塊形狀高度
        int h = shape.GetLength(0);

        // 取得方塊形狀寬度
        int w = shape.GetLength(1);

        // 逐格讀取方塊形狀
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                // v 代表該格方塊種類，0 代表空格
                int v = shape[y, x];

                // 不是空格才建立方塊物件
                if (v != 0)
                {
                    // 建立一個小方塊
                    GameObject block = CreateBlock(TetrisShape.Colors[v], "Current Block");

                    // 設為目前方塊物件的子物件
                    block.transform.parent = transform;

                    // 加入清單，方便之後更新位置
                    blocks.Add(block);
                }
            }
        }
    }

    // 建立單一小方塊物件
    GameObject CreateBlock(Color color, string name)
    {
        // 建立 Quad 當作方塊外觀
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Quad);

        // 設定物件名稱
        obj.name = name;

        // 設定方塊大小，略小於格子大小，讓方塊間有縫隙
        obj.transform.localScale = Vector3.one * (TetrisGridManager.I.cellSize * 0.92f);

        // 取得 Renderer 並設定材質
        Renderer r = obj.GetComponent<Renderer>();
        r.material = new Material(Shader.Find("Sprites/Default"));

        // 設定方塊顏色
        r.material.color = color;

        return obj;
    }

    // 更新方塊在畫面上的位置與顏色
    public void UpdateVisual()
    {
        // 如果已經鎖定，就不更新活動方塊外觀
        if (isLocked) return;

        // blocks 清單索引
        int index = 0;

        // 取得形狀高度與寬度
        int h = shape.GetLength(0);
        int w = shape.GetLength(1);

        // 根據 shape 陣列更新每個小方塊位置
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                // v 代表該格方塊種類
                int v = shape[y, x];

                // 不是空格才需要更新
                if (v != 0)
                {
                    // 防止 blocks 數量不足造成錯誤
                    if (index >= blocks.Count)
                        return;

                    // 將 shape 陣列座標轉成棋盤格子座標
                    Vector2Int cell = new Vector2Int(
                        gridPos.x + x,
                        gridPos.y + (h - 1 - y)
                    );

                    // 將格子座標轉為 Unity 世界座標
                    blocks[index].transform.position = TetrisGridManager.I.GridToWorld(cell);

                    // 更新方塊顏色
                    blocks[index].GetComponent<Renderer>().material.color = TetrisShape.Colors[v];

                    // 移到下一個小方塊物件
                    index++;
                }
            }
        }
    }

    // 嘗試移動方塊
    bool TryMove(Vector2Int dir)
    {
        // 如果方塊已鎖定，不允許移動
        if (isLocked) return false;

        // 計算移動後的新位置
        Vector2Int newPos = gridPos + dir;

        // 如果新位置合法
        if (TetrisGridManager.I.IsValidPosition(shape, newPos))
        {
            // 套用新位置
            gridPos = newPos;

            // 更新畫面
            UpdateVisual();

            // 更新落點提示
            TetrisGhostPiece.I.UpdateGhost(this);

            // 播放移動音效
            TetrisAudioManager.I.PlaySfx(330, 0.035f, 0.04f);

            return true;
        }

        // 如果往下移動失敗，代表方塊到底或撞到其他方塊，需要鎖定
        if (dir == Vector2Int.down)
        {
            LockPiece();
        }

        return false;
    }

    // 軟降：往下移動一格
    void SoftDrop()
    {
        TryMove(Vector2Int.down);
    }

    // 硬降：直接落到底部
    void HardDrop()
    {
        // 如果已鎖定，不再處理
        if (isLocked) return;

        // 記錄硬降距離，用來加分
        int distance = 0;

        // 只要下一格有效，就持續往下移動
        while (TetrisGridManager.I.IsValidPosition(shape, gridPos + Vector2Int.down))
        {
            gridPos += Vector2Int.down;
            distance++;
        }

        // 根據硬降距離加分
        TetrisScoreManager.I.AddScore(distance * 2);

        // 更新畫面位置
        UpdateVisual();

        // 更新落點提示
        TetrisGhostPiece.I.UpdateGhost(this);

        // 播放硬降音效
        TetrisAudioManager.I.PlaySfx(160, 0.08f, 0.08f);

        // 硬降後直接鎖定方塊
        LockPiece();
    }

    // 嘗試旋轉方塊
    void TryRotate()
    {
        // 如果已鎖定，不再旋轉
        if (isLocked) return;

        // 取得旋轉後的形狀
        int[,] rotated = TetrisShape.Rotate(shape);

        // 如果原地旋轉有效
        if (TetrisGridManager.I.IsValidPosition(rotated, gridPos))
        {
            // 套用旋轉形狀
            shape = rotated;

            // 重新建立方塊物件
            CreateBlocks();

            // 更新畫面
            UpdateVisual();

            // 更新落點提示
            TetrisGhostPiece.I.UpdateGhost(this);

            // 播放旋轉音效
            TetrisAudioManager.I.PlaySfx(680, 0.05f, 0.06f);
        }
        // 如果原地不能旋轉，嘗試往左偏移一格後旋轉
        else if (TetrisGridManager.I.IsValidPosition(rotated, gridPos + Vector2Int.left))
        {
            gridPos += Vector2Int.left;
            shape = rotated;

            CreateBlocks();
            UpdateVisual();
            TetrisGhostPiece.I.UpdateGhost(this);
        }
        // 如果往左也不能旋轉，嘗試往右偏移一格後旋轉
        else if (TetrisGridManager.I.IsValidPosition(rotated, gridPos + Vector2Int.right))
        {
            gridPos += Vector2Int.right;
            shape = rotated;

            CreateBlocks();
            UpdateVisual();
            TetrisGhostPiece.I.UpdateGhost(this);
        }
    }

    // 替換目前方塊
    // 通常用在 HOLD 功能，把目前方塊換成 HOLD 裡面的方塊
    public void ReplacePiece(int newType, int[,] newShape)
    {
        // 替換後的方塊重新設定為未鎖定
        isLocked = false;

        // 設定新的方塊種類
        type = newType;

        // 複製新的方塊形狀
        shape = TetrisShape.Clone(newShape);

        // 重新計算出生位置
        gridPos = TetrisPieceSpawner.I.GetSpawnPosition(shape);

        // 重新建立方塊物件
        CreateBlocks();

        // 更新畫面
        UpdateVisual();

        // 更新落點提示
        TetrisGhostPiece.I.UpdateGhost(this);
    }

    // 鎖定方塊
    void LockPiece()
    {
        // 如果已經鎖定過，就直接結束，避免重複存入棋盤
        if (isLocked) return;

        // 標記為已鎖定
        isLocked = true;

        // 如果遊戲已經不在進行中，就不再處理
        if (!TetrisGameManager.I.isPlaying)
            return;

        // 清除落點提示
        TetrisGhostPiece.I.ClearGhost();

        // 將目前方塊存入棋盤資料
        TetrisGridManager.I.SavePiece(this);

        // 檢查並清除已填滿的行
        TetrisGridManager.I.ClearLines();

        // 關閉這個控制器，避免 Destroy 前還繼續 Update
        enabled = false;

        // 刪除目前活動方塊物件
        Destroy(gameObject);

        // 生成下一個方塊
        TetrisPieceSpawner.I.SpawnNext();
    }
}