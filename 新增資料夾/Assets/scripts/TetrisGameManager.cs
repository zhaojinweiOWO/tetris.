using UnityEngine;

// 俄羅斯方塊遊戲管理器
// 負責控制整個遊戲狀態，例如開始遊戲、暫停、遊戲結束、下落速度等
public class TetrisGameManager : MonoBehaviour
{
    // 單例模式，讓其他腳本可以用 TetrisGameManager.I 存取
    public static TetrisGameManager I;

    // 是否正在遊戲中
    public bool isPlaying = false;

    // 是否暫停中
    public bool isPaused = false;

    // 是否遊戲結束
    public bool isGameOver = false;

    // 基礎下落時間
    // 數值越大，下落越慢；數值越小，下落越快
    public float baseFallTime = 0.8f;

    void Awake()
    {
        // 將目前這個物件指定為遊戲管理器
        I = this;
    }

    void Start()
    {
        // 初始化棋盤
        TetrisGridManager.I.SetupBoard();

        // 載入最高分或 TOP 5 分數資料
        TetrisScoreManager.I.LoadBestScore();

        // 預先補滿 NEXT 方塊佇列
        TetrisPieceSpawner.I.FillNextQueue();
    }

    void Update()
    {
        // 按下 Enter 鍵開始遊戲或重新開始遊戲
        if (Input.GetKeyDown(KeyCode.Return))
            StartGame();

        // 按下 P 鍵切換暫停狀態
        if (Input.GetKeyDown(KeyCode.P))
            TogglePause();
    }

    // 開始遊戲或重新開始遊戲
    public void StartGame()
    {
        // 重新開始前，先找到場上所有尚未鎖定的活動方塊
        TetrisPieceController[] pieces =
            FindObjectsByType<TetrisPieceController>(FindObjectsSortMode.None);

        // 刪除場上還沒鎖定的活動方塊
        // 避免重新開始後舊方塊殘留在畫面上
        foreach (TetrisPieceController piece in pieces)
        {
            Destroy(piece.gameObject);
        }

        // 清除落點提示
        TetrisGhostPiece.I.ClearGhost();

        // 設定遊戲狀態為進行中
        isPlaying = true;

        // 取消暫停狀態
        isPaused = false;

        // 取消 Game Over 狀態
        isGameOver = false;

        // 重置棋盤資料與已鎖定方塊
        TetrisGridManager.I.ResetGrid();

        // 重置分數、等級與消行數
        TetrisScoreManager.I.ResetScore();

        // 重置方塊生成器與 NEXT 佇列
        TetrisPieceSpawner.I.ResetSpawner();

        // 重置 HOLD 方塊資料
        TetrisHoldManager.I.ResetHold();

        // 生成第一個方塊
        TetrisPieceSpawner.I.SpawnNext();

        // 先停止舊的背景音樂，避免重複播放
        TetrisAudioManager.I.StopMusic();

        // 開始播放新的背景音樂
        TetrisAudioManager.I.StartMusic();
    }

    // 切換暫停狀態
    public void TogglePause()
    {
        // 如果遊戲沒有進行中或已經 Game Over，就不能暫停
        if (!isPlaying || isGameOver) return;

        // 暫停狀態反轉
        isPaused = !isPaused;
    }

    // 取得目前等級對應的方塊下落速度
    public float GetFallTime()
    {
        // 取得目前等級
        int level = TetrisScoreManager.I.level;

        // 每提升一級，下落時間減少 0.06 秒
        // 最快限制為 0.1 秒，避免速度過快
        return Mathf.Max(0.1f, baseFallTime - (level - 1) * 0.06f);
    }

    // 遊戲結束
    public void GameOver()
    {
        // 遊戲結束時，將本場分數存入 TOP 5 排行榜
        TetrisScoreManager.I.SaveCurrentScoreToTop5();

        // 停止遊戲
        isPlaying = false;

        // 設定為 Game Over 狀態
        isGameOver = true;

        // 清除落點提示
        TetrisGhostPiece.I.ClearGhost();

        // 停止背景音樂
        TetrisAudioManager.I.StopMusic();

        // 播放遊戲結束音效
        TetrisAudioManager.I.PlaySfx(180, 0.25f, 0.12f);
    }
}