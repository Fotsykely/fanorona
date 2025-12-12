using UnityEngine;

public enum PieceColor
{
    None,
    White,
    Black
}

public class Piece : MonoBehaviour
{
    public PieceColor Color = PieceColor.None;
    public Case CurrentCase;

    public void Initialize(PieceColor pieceColor)
    {
        Color = pieceColor;
    }
}
