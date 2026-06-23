using System.Collections.Generic;
using UnityEngine;

// 俄羅斯方塊生成管理器
// 負責產生下一個方塊、NEXT 預覽佇列，以及七袋隨機系統
public class TetrisPieceSpawner : MonoBehaviour
{
    // 單例模式，讓其他腳本可以用 TetrisPieceSpawner.I 存取
    public static TetrisPieceSpawner I;

    // 儲存接下來要出現的方塊
    Queue<int> nextQueue = new Queue<int>();

    // 七袋系統用的清單，裡面會放 1~7 七種方塊
    List<int> bag = new List<int>();

    // 記錄上一個產生的方塊種類，避免新一袋第一個跟上一個重複
    int lastGeneratedType = -1;

    void Awake()
    {
        // 將目前這個物件指定為方塊生成管理器
        I = this;
    }

    // 重置方塊生成器
    public void ResetSpawner()
    {
        // 清空 NEXT 佇列
        nextQueue.Clear();

        // 清空七袋資料
        bag.Clear();

        // 重置上一個方塊紀錄
        lastGeneratedType = -1;

        // 重新補滿 NEXT 佇列
        FillNextQueue();
    }

    // 補滿 NEXT 佇列
    public void FillNextQueue()
    {
        // 保持 NEXT 佇列至少有 3 個方塊
        while (nextQueue.Count < 3)
            nextQueue.Enqueue(GetNextBagType());
    }

    // 從七袋系統取得下一個方塊種類
    int GetNextBagType()
    {
        // 如果袋子空了，就重新建立一袋 1~7 的方塊
        if (bag.Count == 0)
        {
            // 建立包含七種方塊的清單
            bag = new List<int> { 1, 2, 3, 4, 5, 6, 7 };

            // 將袋子內的方塊順序打亂
            for (int i = 0; i < bag.Count; i++)
            {
                int r = Random.Range(i, bag.Count);

                int temp = bag[i];
                bag[i] = bag[r];
                bag[r] = temp;
            }

            // 如果新一袋第一個方塊剛好跟上一個方塊相同
            if (bag.Count > 1 && bag[0] == lastGeneratedType)
            {
                // 與第二個方塊交換，避免連續出現相同方塊
                int temp = bag[0];
                bag[0] = bag[1];
                bag[1] = temp;
            }
        }

        // 取出袋子中的第一個方塊
        int type = bag[0];

        // 從袋子中移除已取出的方塊
        bag.RemoveAt(0);

        // 記錄這次產生的方塊種類
        lastGeneratedType = type;

        // 回傳方塊種類
        return type;
    }

    // 生成下一個方塊
    public void SpawnNext()
    {
        // 確保 NEXT 佇列有足夠方塊
        FillNextQueue();

        // 從 NEXT 佇列取出第一個方塊
        int type = nextQueue.Dequeue();

        // 根據種類取得方塊形狀
        int[,] shape = TetrisShape.GetShape(type);

        // 計算方塊出生位置
        Vector2Int startPos = GetSpawnPosition(shape);

        // 取出方塊後，再次補滿 NEXT 佇列
        FillNextQueue();

        // 如果出生位置已經無法放置方塊，代表遊戲結束
        if (!TetrisGridManager.I.IsValidPosition(shape, startPos))
        {
            TetrisGameManager.I.GameOver();
            return;
        }

        // 建立新的方塊物件
        GameObject pieceObj = new GameObject("Piece_" + TetrisShape.GetName(type));

        // 加上方塊控制器
        TetrisPieceController controller = pieceObj.AddComponent<TetrisPieceController>();

        // 初始化方塊資料
        controller.Init(type, shape, startPos);

        // 新方塊生成後，允許玩家再次使用 HOLD
        TetrisHoldManager.I.canHold = true;

        // 播放生成方塊音效
        TetrisAudioManager.I.PlaySfx(520, 0.05f, 0.08f);
    }

    // 計算方塊生成位置
    public Vector2Int GetSpawnPosition(int[,] shape)
    {
        // 取得方塊寬度
        int shapeWidth = shape.GetLength(1);

        // 取得方塊高度
        int shapeHeight = shape.GetLength(0);

        // 讓方塊出現在棋盤上方中央
        return new Vector2Int(
            TetrisGridManager.I.width / 2 - shapeWidth / 2,
            TetrisGridManager.I.height - shapeHeight
        );
    }

    // 取得 NEXT 預覽資料
    public int[] GetNextPreview()
    {
        // 將 Queue 轉成陣列，方便 UI 顯示
        return nextQueue.ToArray();
    }
}