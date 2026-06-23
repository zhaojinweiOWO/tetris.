using UnityEngine;

// 俄羅斯方塊 HOLD 管理器
// 負責暫存目前方塊，讓玩家可以保留一個方塊之後再使用
public class TetrisHoldManager : MonoBehaviour
{
    // 單例模式，讓其他腳本可以用 TetrisHoldManager.I 存取
    public static TetrisHoldManager I;

    // 目前 HOLD 的方塊種類
    // -1 代表目前沒有 HOLD 方塊
    public int holdType = -1;

    // 目前 HOLD 的方塊形狀
    [System.NonSerialized]
    public int[,] holdShape = null;

    // 是否可以使用 HOLD
    // 通常每個方塊只能 HOLD 一次
    public bool canHold = true;

    void Awake()
    {
        // 將目前這個物件指定為 HOLD 管理器
        I = this;
    }

    // 重置 HOLD 狀態
    public void ResetHold()
    {
        // 清空 HOLD 方塊種類
        holdType = -1;

        // 清空 HOLD 方塊形狀
        holdShape = null;

        // 允許玩家使用 HOLD
        canHold = true;
    }

    // 執行 HOLD 功能
    // current：目前正在操作的方塊
    public void Hold(TetrisPieceController current)
    {
        // 如果目前不能 HOLD，就直接結束
        if (!canHold) return;

        // 如果目前 HOLD 區沒有方塊
        if (holdShape == null)
        {
            // 將目前方塊存入 HOLD
            holdType = current.type;
            holdShape = TetrisShape.Clone(current.shape);

            // 刪除目前正在操作的方塊
            Destroy(current.gameObject);

            // 清除落點提示
            TetrisGhostPiece.I.ClearGhost();

            // 產生下一個方塊
            TetrisPieceSpawner.I.SpawnNext();
        }
        else
        {
            // 暫存原本 HOLD 的方塊種類
            int tempType = holdType;

            // 暫存原本 HOLD 的方塊形狀
            int[,] tempShape = TetrisShape.Clone(holdShape);

            // 將目前方塊放進 HOLD
            holdType = current.type;
            holdShape = TetrisShape.Clone(current.shape);

            // 把原本 HOLD 的方塊換回目前操作方塊
            current.ReplacePiece(tempType, tempShape);
        }

        // 使用過 HOLD 後，本回合不允許再次 HOLD
        canHold = false;

        // 播放 HOLD 音效
        TetrisAudioManager.I.PlaySfx(760, 0.08f, 0.08f);
    }
}