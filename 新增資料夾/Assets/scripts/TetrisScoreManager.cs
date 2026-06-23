using System.Collections.Generic;
using UnityEngine;

// 俄羅斯方塊分數管理器
// 負責管理分數、等級、消除行數與 TOP 5 排行榜
public class TetrisScoreManager : MonoBehaviour
{
    // 單例模式，讓其他腳本可以用 TetrisScoreManager.I 存取
    public static TetrisScoreManager I;

    // 目前分數
    public int score = 0;

    // 目前等級，預設從 1 開始
    public int level = 1;

    // 目前總消除行數
    public int lines = 0;

    // TOP 5 排行榜
    // 由高分到低分排列
    public List<int> topScores = new List<int>();

    void Awake()
    {
        // 將目前物件指定為分數管理器
        I = this;
    }

    // 讀取 TOP 5 排行榜資料
    public void LoadBestScore()
    {
        // 先清空排行榜資料
        topScores.Clear();

        // 從 PlayerPrefs 讀取前五名分數
        for (int i = 0; i < 5; i++)
        {
            int value = PlayerPrefs.GetInt("UnityTetrisTopScore_" + i, 0);
            topScores.Add(value);
        }
    }

    // 重置本場遊戲分數資料
    public void ResetScore()
    {
        // 分數歸零
        score = 0;

        // 等級回到 1
        level = 1;

        // 消除行數歸零
        lines = 0;
    }

    // 增加指定分數
    public void AddScore(int value)
    {
        // 累加分數
        score += value;

        // 更新等級
        UpdateLevel();
    }

    // 增加消除行數與對應分數
    public void AddLines(int cleared)
    {
        // 累加消除行數
        lines += cleared;

        // 根據一次消除的行數計算分數
        // 1行=100、2行=400、3行=900、4行=1600
        score += cleared * cleared * 100;

        // 更新等級
        UpdateLevel();
    }

    // 更新等級
    void UpdateLevel()
    {
        // 每 5000 分提升一級
        level = score / 5000 + 1;
    }

    // 遊戲結束時，把本場分數加入 TOP 5
    public void SaveCurrentScoreToTop5()
    {
        // 如果分數小於等於 0，不加入排行榜
        if (score <= 0) return;

        // 將本場分數加入排行榜
        topScores.Add(score);

        // 由高分到低分排序
        topScores.Sort((a, b) => b.CompareTo(a));

        // 只保留前五名
        while (topScores.Count > 5)
        {
            topScores.RemoveAt(5);
        }

        // 將排行榜存入 PlayerPrefs
        for (int i = 0; i < 5; i++)
        {
            // 預設值為 0
            int value = 0;

            // 如果排行榜有資料則使用實際分數
            if (i < topScores.Count)
            {
                value = topScores[i];
            }

            // 儲存到本機
            PlayerPrefs.SetInt("UnityTetrisTopScore_" + i, value);
        }

        // 強制儲存資料
        PlayerPrefs.Save();
    }

    // 清除 TOP 5 排行榜
    public void ClearTop5()
    {
        // 清空記憶體中的排行榜資料
        topScores.Clear();

        // 刪除 PlayerPrefs 中的排行榜資料
        for (int i = 0; i < 5; i++)
        {
            // 刪除指定排名資料
            PlayerPrefs.DeleteKey("UnityTetrisTopScore_" + i);

            // 補上 0 分，保持排行榜固定有五筆資料
            topScores.Add(0);
        }

        // 儲存變更
        PlayerPrefs.Save();
    }

    // 取得指定名次的分數
    // index:
    // 0 = 第一名
    // 1 = 第二名
    // 2 = 第三名
    // 3 = 第四名
    // 4 = 第五名
    public int GetTopScore(int index)
    {
        // 如果索引超出範圍，回傳 0
        if (index < 0 || index >= topScores.Count)
            return 0;

        // 回傳指定排名分數
        return topScores[index];
    }
}