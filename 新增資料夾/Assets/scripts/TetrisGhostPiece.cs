using System.Collections.Generic;
using UnityEngine;

// 俄羅斯方塊落點提示管理器
// 負責顯示目前方塊最後會掉到哪個位置
public class TetrisGhostPiece : MonoBehaviour
{
    // 單例模式，讓其他腳本可以用 TetrisGhostPiece.I 存取
    public static TetrisGhostPiece I;

    // 儲存所有落點提示方塊物件
    List<GameObject> ghostBlocks = new List<GameObject>();

    void Awake()
    {
        // 將目前這個物件指定為落點提示管理器
        I = this;
    }

    // 更新落點提示
    // piece：目前正在操作的方塊
    public void UpdateGhost(TetrisPieceController piece)
    {
        // 更新前先清除舊的落點提示
        ClearGhost();

        // 如果沒有目前方塊，就直接結束
        if (piece == null) return;

        // 計算方塊最後會落下的位置
        Vector2Int ghostPos = GetGhostPosition(piece.shape, piece.gridPos);

        // 取得目前方塊形狀高度
        int h = piece.shape.GetLength(0);

        // 取得目前方塊形狀寬度
        int w = piece.shape.GetLength(1);

        // 逐格檢查目前方塊形狀
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                // v 代表該格方塊種類，0 代表空格
                int v = piece.shape[y, x];

                // 空格不需要建立提示方塊
                if (v == 0) continue;

                // 取得原本方塊顏色
                Color ghostColor = TetrisShape.Colors[v];

                // 設定透明度，讓落點提示呈現半透明效果
                ghostColor.a = 0.25f;

                // 建立一個 Quad 作為落點提示方塊
                GameObject ghost = GameObject.CreatePrimitive(PrimitiveType.Quad);

                // 設定物件名稱
                ghost.name = "Ghost Piece";

                // 設定提示方塊大小，比一般方塊稍微小一點
                ghost.transform.localScale = Vector3.one * (TetrisGridManager.I.cellSize * 0.82f);

                // 取得 Renderer 用來設定材質與顏色
                Renderer r = ghost.GetComponent<Renderer>();

                // 使用 Sprites/Default 材質
                r.material = new Material(Shader.Find("Sprites/Default"));

                // 套用半透明顏色
                r.material.color = new Color(ghostColor.r, ghostColor.g, ghostColor.b, 0.25f);

                // 計算提示方塊在棋盤上的格子座標
                Vector2Int cell = new Vector2Int(
                    ghostPos.x + x,
                    ghostPos.y + (h - 1 - y)
                );

                // 將格子座標轉成 Unity 世界座標
                // z 軸加 0.2f，讓提示方塊顯示在適當層級
                ghost.transform.position = TetrisGridManager.I.GridToWorld(cell) + new Vector3(0, 0, 0.2f);

                // 加入清單，方便之後清除
                ghostBlocks.Add(ghost);
            }
        }
    }

    // 計算落點位置
    // 從目前位置開始，一直往下測試，直到不能再往下為止
    Vector2Int GetGhostPosition(int[,] shape, Vector2Int startPos)
    {
        // 先將落點位置設為目前方塊位置
        Vector2Int ghostPos = startPos;

        // 只要往下一格仍然是合法位置，就繼續往下
        while (TetrisGridManager.I.IsValidPosition(shape, ghostPos + Vector2Int.down))
        {
            ghostPos += Vector2Int.down;
        }

        // 回傳最後合法的位置
        return ghostPos;
    }

    // 清除所有落點提示方塊
    public void ClearGhost()
    {
        // 刪除所有已建立的落點提示物件
        foreach (GameObject g in ghostBlocks)
        {
            if (g != null)
                Destroy(g);
        }

        // 清空清單
        ghostBlocks.Clear();
    }
}