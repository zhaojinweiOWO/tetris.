using UnityEngine;

// 俄羅斯方塊棋盤管理器
// 負責管理棋盤資料、格子物件、座標轉換、碰撞檢查、消行與方塊鎖定
public class TetrisGridManager : MonoBehaviour
{
    // 單例模式，讓其他腳本可以用 TetrisGridManager.I 存取
    public static TetrisGridManager I;

    // 棋盤寬度，標準俄羅斯方塊為 10 格
    public int width = 10;

    // 棋盤高度，標準俄羅斯方塊為 20 格
    public int height = 20;

    // 每一格在 Unity 世界座標中的大小
    public float cellSize = 0.5f;

    // 棋盤資料陣列
    // 0 代表空格，1~7 代表不同種類的方塊
    [System.NonSerialized]
    public int[,] board;

    // 棋盤上已鎖定方塊的 GameObject 物件
    [System.NonSerialized]
    public GameObject[,] boardObjects;

    void Awake()
    {
        // 將目前這個物件指定為棋盤管理器
        I = this;
    }

    // 初始化棋盤
    public void SetupBoard()
    {
        // 建立棋盤資料陣列
        board = new int[width, height];

        // 建立棋盤物件陣列
        boardObjects = new GameObject[width, height];

        // 建立棋盤背景
        CreateBoardBackground();

        // 設定攝影機
        SetupCamera();
    }

    // 設定攝影機
    void SetupCamera()
    {
        // 取得場景中的主攝影機
        Camera cam = Camera.main;

        // 如果場景中沒有主攝影機，就建立一個新的
        if (cam == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            cam = camObj.AddComponent<Camera>();

            // 設定標籤為 MainCamera，讓 Camera.main 可以找到
            camObj.tag = "MainCamera";
        }

        // 使用正交攝影機，適合 2D 遊戲
        cam.orthographic = true;

        // 設定攝影機顯示範圍大小
        cam.orthographicSize = 6.2f;

        // 設定攝影機位置
        cam.transform.position = new Vector3(1.8f, 0.6f, -10f);

        // 設定背景顏色
        cam.backgroundColor = new Color(0.02f, 0.03f, 0.08f);
    }

    // 建立棋盤背景
    void CreateBoardBackground()
    {
        // 建立一個 Quad 作為棋盤背景
        GameObject bg = GameObject.CreatePrimitive(PrimitiveType.Quad);

        // 設定背景物件名稱
        bg.name = "Board Background";

        // 設定背景位置在棋盤中央
        // Vector3.forward 讓背景稍微往前，避免與方塊重疊造成顯示問題
        bg.transform.position = GridToWorld(new Vector2(width / 2f - 0.5f, height / 2f - 0.5f)) + Vector3.forward;

        // 設定背景大小，稍微比棋盤大一點
        bg.transform.localScale = new Vector3(width * cellSize + 0.12f, height * cellSize + 0.12f, 1f);

        // 取得 Renderer 設定材質與顏色
        Renderer r = bg.GetComponent<Renderer>();
        r.material = new Material(Shader.Find("Sprites/Default"));
        r.material.color = new Color(0.02f, 0.04f, 0.12f);
    }

    // 重置棋盤資料與已存在的方塊物件
    public void ResetGrid()
    {
        // 如果棋盤物件陣列已存在
        if (boardObjects != null)
        {
            // 逐格檢查並刪除已鎖定的方塊物件
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    if (boardObjects[x, y] != null)
                        Destroy(boardObjects[x, y]);
                }
            }
        }

        // 重新建立空棋盤資料
        board = new int[width, height];

        // 重新建立空棋盤物件陣列
        boardObjects = new GameObject[width, height];
    }

    // 將格子座標轉換成 Unity 世界座標
    public Vector3 GridToWorld(Vector2 grid)
    {
        // 計算棋盤左下角的世界座標起點 X
        float originX = -width * cellSize / 2f;

        // 計算棋盤左下角的世界座標起點 Y
        float originY = -height * cellSize / 2f;

        // 回傳該格中心點的世界座標
        return new Vector3(
            originX + grid.x * cellSize + cellSize / 2f,
            originY + grid.y * cellSize + cellSize / 2f,
            0
        );
    }

    // 檢查某個方塊形狀放在指定位置是否有效
    public bool IsValidPosition(int[,] shape, Vector2Int pos)
    {
        // 取得方塊形狀高度
        int h = shape.GetLength(0);

        // 取得方塊形狀寬度
        int w = shape.GetLength(1);

        // 逐格檢查方塊形狀
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                // 0 代表空格，不需要檢查碰撞
                if (shape[y, x] == 0) continue;

                // 計算此格在棋盤上的 X 座標
                int gx = pos.x + x;

                // 計算此格在棋盤上的 Y 座標
                // h - 1 - y 是為了把陣列座標轉成棋盤座標
                int gy = pos.y + (h - 1 - y);

                // 超出左右邊界或掉到棋盤底部以下，位置無效
                if (gx < 0 || gx >= width || gy < 0)
                    return false;

                // 如果在棋盤高度內，且該格已經有方塊，位置無效
                if (gy < height && board[gx, gy] != 0)
                    return false;
            }
        }

        // 所有格子都合法，代表位置有效
        return true;
    }

    // 檢查目前活動方塊如果放在指定位置，是否會完成任何一行
    public bool ActiveCompletesLine(int[,] shape, Vector2Int pos)
    {
        // 複製一份棋盤資料，避免真的改到目前棋盤
        int[,] temp = (int[,])board.Clone();

        // 取得方塊形狀高度
        int h = shape.GetLength(0);

        // 取得方塊形狀寬度
        int w = shape.GetLength(1);

        // 先把目前活動方塊暫時放到 temp 棋盤中
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                // 空格不處理
                if (shape[y, x] == 0) continue;

                // 計算棋盤座標
                int gx = pos.x + x;
                int gy = pos.y + (h - 1 - y);

                // 確認座標在棋盤範圍內才寫入
                if (gx >= 0 && gx < width && gy >= 0 && gy < height)
                    temp[gx, gy] = shape[y, x];
            }
        }

        // 檢查 temp 棋盤是否有任一行被填滿
        for (int y = 0; y < height; y++)
        {
            // 預設該行是滿的
            bool full = true;

            // 檢查該行每一格
            for (int x = 0; x < width; x++)
            {
                // 只要有一格是 0，代表這行沒有滿
                if (temp[x, y] == 0)
                {
                    full = false;
                    break;
                }
            }

            // 如果這行是滿的，回傳 true
            if (full) return true;
        }

        // 沒有任何一行被填滿
        return false;
    }

    // 將目前活動方塊存入棋盤，變成已鎖定方塊
    public void SavePiece(TetrisPieceController piece)
    {
        // 取得目前方塊形狀
        int[,] shape = piece.shape;

        // 取得目前方塊位置
        Vector2Int pos = piece.gridPos;

        // 取得形狀高度
        int h = shape.GetLength(0);

        // 取得形狀寬度
        int w = shape.GetLength(1);

        // 對應 piece.blocks 清單用的索引
        int blockIndex = 0;

        // 逐格檢查目前方塊
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                // 取得該格數值
                int v = shape[y, x];

                // 0 代表空格，不需要存入棋盤
                if (v == 0) continue;

                // 計算棋盤座標
                int gx = pos.x + x;
                int gy = pos.y + (h - 1 - y);

                // 如果方塊鎖定時超出棋盤上方，代表遊戲結束
                if (gy >= height)
                {
                    TetrisGameManager.I.GameOver();
                    return;
                }

                // 將方塊種類存進棋盤資料
                board[gx, gy] = v;

                // 將方塊物件存進棋盤物件陣列
                boardObjects[gx, gy] = piece.blocks[blockIndex];

                // 改名為已鎖定方塊
                boardObjects[gx, gy].name = "Locked Block";

                // 解除父物件，避免刪除活動方塊時一起被刪掉
                boardObjects[gx, gy].transform.parent = null;

                // 移到下一個方塊物件
                blockIndex++;
            }
        }
    }

    // 檢查並清除已填滿的行
    public void ClearLines()
    {
        // 本次消除的行數
        int cleared = 0;

        // 從下往上檢查每一行
        for (int y = 0; y < height; y++)
        {
            // 預設該行已填滿
            bool full = true;

            // 檢查該行每一格
            for (int x = 0; x < width; x++)
            {
                // 只要有一格是空的，代表該行沒有滿
                if (board[x, y] == 0)
                {
                    full = false;
                    break;
                }
            }

            // 如果該行已填滿
            if (full)
            {
                // 刪除該行
                DeleteLine(y);

                // 將上方行數往下移動
                MoveLinesDown(y);

                // 因為上方行往下移，所以 y-- 重新檢查同一高度
                y--;

                // 累加消除行數
                cleared++;
            }
        }

        // 如果有消除至少一行
        if (cleared > 0)
        {
            // 增加消行分數
            TetrisScoreManager.I.AddLines(cleared);

            // 播放消行音效
            TetrisAudioManager.I.PlaySfx(900, 0.08f, 0.1f);
        }
    }

    // 刪除指定行
    void DeleteLine(int y)
    {
        // 刪除該行每一格的方塊
        for (int x = 0; x < width; x++)
        {
            // 如果該格有物件，就刪除物件
            if (boardObjects[x, y] != null)
                Destroy(boardObjects[x, y]);

            // 清空棋盤資料
            board[x, y] = 0;

            // 清空棋盤物件資料
            boardObjects[x, y] = null;
        }
    }

    // 將指定行上方的所有行往下移動一格
    void MoveLinesDown(int startY)
    {
        // 從被刪除行的上一行開始往上檢查
        for (int y = startY + 1; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                // 如果該格有方塊
                if (board[x, y] != 0)
                {
                    // 將資料移到下一行
                    board[x, y - 1] = board[x, y];

                    // 將物件也移到下一行
                    boardObjects[x, y - 1] = boardObjects[x, y];

                    // 清空原本位置資料
                    board[x, y] = 0;
                    boardObjects[x, y] = null;

                    // 如果移動後的位置有物件，更新它的世界座標
                    if (boardObjects[x, y - 1] != null)
                        boardObjects[x, y - 1].transform.position += Vector3.down * cellSize;
                }
            }
        }
    }
}