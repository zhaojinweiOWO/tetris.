using UnityEngine;

// 俄羅斯方塊形狀工具類別
// 負責儲存方塊顏色、取得方塊形狀、複製形狀、旋轉形狀與取得名稱
public static class TetrisShape
{
    // 方塊顏色陣列
    // 索引 0 不使用，索引 1~7 對應七種俄羅斯方塊
    public static readonly Color[] Colors =
    {
        Color.clear,                    // 0：空格，透明
        new Color(0.1f, 0.85f, 1f),      // 1：I 方塊，青色
        new Color(0.25f, 0.45f, 1f),     // 2：J 方塊，藍色
        new Color(1f, 0.45f, 0.1f),      // 3：L 方塊，橘色
        new Color(1f, 0.9f, 0.1f),       // 4：O 方塊，黃色
        new Color(0.25f, 0.9f, 0.35f),   // 5：S 方塊，綠色
        new Color(0.65f, 0.35f, 1f),     // 6：T 方塊，紫色
        new Color(1f, 0.25f, 0.45f)      // 7：Z 方塊，紅色
    };

    // 根據方塊種類取得對應形狀
    // type：方塊種類，1~7 分別代表 I、J、L、O、S、T、Z
    public static int[,] GetShape(int type)
    {
        switch (type)
        {
            case 1:
                // I 方塊
                return new int[,] { { 1, 1, 1, 1 } };

            case 2:
                // J 方塊
                return new int[,] { { 2, 0, 0 }, { 2, 2, 2 } };

            case 3:
                // L 方塊
                return new int[,] { { 0, 0, 3 }, { 3, 3, 3 } };

            case 4:
                // O 方塊
                return new int[,] { { 4, 4 }, { 4, 4 } };

            case 5:
                // S 方塊
                return new int[,] { { 0, 5, 5 }, { 5, 5, 0 } };

            case 6:
                // T 方塊
                return new int[,] { { 0, 6, 0 }, { 6, 6, 6 } };

            case 7:
                // Z 方塊
                return new int[,] { { 7, 7, 0 }, { 0, 7, 7 } };

            default:
                // 如果傳入錯誤的種類，預設回傳 O 方塊
                return new int[,] { { 4, 4 }, { 4, 4 } };
        }
    }

    // 複製一個二維陣列
    // 避免直接修改原始方塊形狀資料
    public static int[,] Clone(int[,] source)
    {
        // 取得來源陣列的高度
        int h = source.GetLength(0);

        // 取得來源陣列的寬度
        int w = source.GetLength(1);

        // 建立一個相同大小的新陣列
        int[,] result = new int[h, w];

        // 逐格複製來源陣列的內容
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                result[y, x] = source[y, x];

        // 回傳複製完成的新陣列
        return result;
    }

    // 將方塊形狀順時針旋轉 90 度
    public static int[,] Rotate(int[,] shape)
    {
        // 取得原本形狀的高度
        int h = shape.GetLength(0);

        // 取得原本形狀的寬度
        int w = shape.GetLength(1);

        // 旋轉後寬高會互換
        int[,] result = new int[w, h];

        // 將原本陣列的每一格轉換到旋轉後的位置
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                result[x, h - 1 - y] = shape[y, x];

        // 回傳旋轉後的新形狀
        return result;
    }

    // 根據方塊種類取得方塊名稱
    public static string GetName(int type)
    {
        switch (type)
        {
            case 1:
                return "I";

            case 2:
                return "J";

            case 3:
                return "L";

            case 4:
                return "O";

            case 5:
                return "S";

            case 6:
                return "T";

            case 7:
                return "Z";

            default:
                // 如果種類不存在，回傳「無」
                return "無";
        }
    }
}