using UnityEngine;

// 俄羅斯方塊 UI 管理器
// 負責顯示標題、按鈕、分數、TOP 5、HOLD、NEXT、規則、暫停與 Game Over 畫面
public class TetrisUIManager : MonoBehaviour
{
    // 單例模式，讓其他腳本可以用 TetrisUIManager.I 存取
    public static TetrisUIManager I;

    void Awake()
    {
        // 將目前這個物件指定為 UI 管理器
        I = this;
    }

    void OnGUI()
    {
        // ==========================
        // 防止 Manager 尚未初始化
        // ==========================

        if (TetrisGameManager.I == null) return;
        if (TetrisScoreManager.I == null) return;
        if (TetrisAudioManager.I == null) return;
        if (TetrisPieceSpawner.I == null) return;
        if (TetrisHoldManager.I == null) return;

        // ==========================
        // UI 樣式設定
        // ==========================

        GUIStyle title = new GUIStyle(GUI.skin.label);
        title.fontSize = 24;
        title.normal.textColor = Color.white;
        title.fontStyle = FontStyle.Bold;

        GUIStyle text = new GUIStyle(GUI.skin.label);
        text.fontSize = 16;
        text.normal.textColor = Color.white;

        GUIStyle button = new GUIStyle(GUI.skin.button);
        button.fontSize = 18;

        // 顯示遊戲標題
        GUI.Label(new Rect(20, 15, 300, 40), "俄羅斯方塊", title);

        // 音樂開關按鈕
        if (GUI.Button(new Rect(Screen.width - 190, 15, 160, 38),
            TetrisAudioManager.I.musicEnabled ? "音樂：開" : "音樂：關", button))
        {
            // 切換背景音樂開關
            TetrisAudioManager.I.ToggleMusic();
        }

        // 音效開關按鈕
        if (GUI.Button(new Rect(Screen.width - 190, 60, 160, 38),
            TetrisAudioManager.I.sfxEnabled ? "音效：開" : "音效：關", button))
        {
            // 切換音效開關
            TetrisAudioManager.I.ToggleSfx();
        }

        // 遊戲尚未開始，且不是 Game Over 時，顯示開始畫面
        if (!TetrisGameManager.I.isPlaying && !TetrisGameManager.I.isGameOver)
        {
            // 顯示開始提示
            GUI.Label(new Rect(20, 60, 520, 30), "Enter / 點擊開始遊戲", text);

            // 遊戲規則說明區塊
            GUI.Box(new Rect(20, 105, 520, 210), "");
            GUI.Label(new Rect(40, 125, 500, 30), "遊戲規則", title);
            GUI.Label(new Rect(40, 165, 500, 30), "← →：左右移動    ↑：旋轉    ↓：軟降", text);
            GUI.Label(new Rect(40, 195, 500, 30), "Space：硬下墜    Shift：HOLD    P：暫停", text);
            GUI.Label(new Rect(40, 225, 500, 30), "右側會顯示 NEXT 3，下方半透明方塊是落點提示。", text);
            GUI.Label(new Rect(40, 255, 500, 30), "每 5000 分提升一點下落速度，分數會存入 TOP 5。", text);

            // 開始遊戲按鈕
            if (GUI.Button(new Rect(20, 335, 180, 50), "開始遊戲", button))
            {
                TetrisGameManager.I.StartGame();
            }
        }

        // Game Over 畫面
        if (TetrisGameManager.I.isGameOver)
        {
            // 顯示 Game Over 標題
            GUI.Label(new Rect(20, 60, 300, 30), "Game Over", title);

            // 顯示本場分數
            GUI.Label(new Rect(20, 95, 300, 30), "分數：" + TetrisScoreManager.I.score, text);

            // 顯示排行榜標題
            GUI.Label(new Rect(20, 130, 260, 30), "TOP 5", title);

            // 顯示前五名分數
            for (int i = 0; i < 5; i++)
            {
                GUI.Label(
                    new Rect(20, 165 + i * 25, 260, 25),
                    (i + 1) + ". " + TetrisScoreManager.I.GetTopScore(i),
                    text
                );
            }

            // 重新開始按鈕
            if (GUI.Button(new Rect(20, 300, 180, 40), "重新開始", button))
            {
                TetrisGameManager.I.StartGame();
            }

            // 清除排行榜按鈕
            if (GUI.Button(new Rect(20, 350, 180, 40), "清除排行榜", button))
            {
                TetrisScoreManager.I.ClearTop5();
            }
        }

        // 遊戲進行中畫面
        if (TetrisGameManager.I.isPlaying)
        {
            // 顯示目前分數、等級與消除行數
            GUI.Label(new Rect(20, 60, 260, 30), "分數：" + TetrisScoreManager.I.score, text);
            GUI.Label(new Rect(20, 90, 260, 30), "等級：" + TetrisScoreManager.I.level, text);
            GUI.Label(new Rect(20, 120, 260, 30), "消行：" + TetrisScoreManager.I.lines, text);

            // 顯示 TOP 5 排行榜
            GUI.Label(new Rect(20, 155, 260, 30), "TOP 5", title);

            // 顯示前五名分數
            for (int i = 0; i < 5; i++)
            {
                GUI.Label(
                    new Rect(20, 190 + i * 25, 260, 25),
                    (i + 1) + ". " + TetrisScoreManager.I.GetTopScore(i),
                    text
                );
            }

            // 遊戲中也可以清除排行榜
            if (GUI.Button(new Rect(20, 320, 150, 35), "清除排行榜", button))
            {
                TetrisScoreManager.I.ClearTop5();
            }

            // HOLD 區塊
            GUI.Label(new Rect(20, 370, 200, 30), "HOLD", title);
            GUI.Box(new Rect(20, 405, 120, 90), "");

            // 如果目前沒有 HOLD 方塊
            if (TetrisHoldManager.I.holdType == -1)
            {
                GUI.Label(new Rect(55, 435, 100, 30), "無", text);
            }
            else
            {
                // 顯示 HOLD 方塊預覽
                DrawMiniPiece(TetrisHoldManager.I.holdType, 55, 425, 18);
            }

            // NEXT 區塊標題
            GUI.Label(new Rect(Screen.width - 210, 115, 200, 30), "NEXT", title);

            // 取得下一批方塊資料
            int[] next = TetrisPieceSpawner.I.GetNextPreview();

            // 顯示最多 3 個 NEXT 方塊
            for (int i = 0; i < next.Length && i < 3; i++)
            {
                // 計算每個 NEXT 方塊區塊的 Y 位置
                float boxY = 150 + i * 78;

                // NEXT 方塊外框
                GUI.Box(new Rect(Screen.width - 220, boxY, 180, 68), "");

                // 顯示 NEXT 順序
                GUI.Label(new Rect(Screen.width - 205, boxY + 22, 40, 25), (i + 1) + ".", text);

                // 繪製 NEXT 方塊預覽
                DrawMiniPiece(next[i], Screen.width - 155, boxY + 15, 15);
            }

            // 操作說明移到右下角，避免蓋住棋盤
            float ruleX = Screen.width - 360;
            float ruleY = Screen.height - 155;

            // 操作說明外框
            GUI.Box(new Rect(ruleX, ruleY, 340, 125), "");

            // 操作說明文字
            GUI.Label(new Rect(ruleX + 15, ruleY + 15, 310, 25), "← → 移動   ↑ 旋轉   ↓ 軟降", text);
            GUI.Label(new Rect(ruleX + 15, ruleY + 43, 310, 25), "Space 硬降   Shift HOLD", text);
            GUI.Label(new Rect(ruleX + 15, ruleY + 71, 310, 25), "P 暫停   每 5000 分加速", text);
            GUI.Label(new Rect(ruleX + 15, ruleY + 99, 310, 25), "半透明方塊為下落位置提示", text);

            // 如果遊戲暫停，顯示 PAUSE
            if (TetrisGameManager.I.isPaused)
            {
                GUI.Label(new Rect(Screen.width / 2 - 70, 40, 200, 50), "PAUSE", title);
            }
        }
    }

    // 繪製小型方塊預覽
    // type：方塊種類
    // startX、startY：繪製起始位置
    // size：每一格方塊大小
    void DrawMiniPiece(int type, float startX, float startY, float size)
    {
        // 取得指定種類的方塊形狀
        int[,] shape = TetrisShape.GetShape(type);

        // 取得指定種類的方塊顏色
        Color color = TetrisShape.Colors[type];

        // 取得方塊形狀高度與寬度
        int h = shape.GetLength(0);
        int w = shape.GetLength(1);

        // 計算偏移量，讓小方塊預覽能置中顯示
        float offsetX = (4 - w) * size * 0.5f;
        float offsetY = (3 - h) * size * 0.5f;

        // 暫存原本 GUI 顏色
        Color oldColor = GUI.color;

        // 將 GUI 顏色改成方塊顏色
        GUI.color = color;

        // 逐格檢查方塊形狀
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                // 不是 0 的位置才代表有方塊
                if (shape[y, x] != 0)
                {
                    // 繪製單一小方塊
                    GUI.DrawTexture(
                        new Rect(
                            startX + offsetX + x * size,
                            startY + offsetY + y * size,
                            size - 2,
                            size - 2
                        ),
                        Texture2D.whiteTexture
                    );
                }
            }
        }

        // 還原原本 GUI 顏色，避免影響其他 UI
        GUI.color = oldColor;
    }
}