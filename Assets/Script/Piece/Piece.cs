using UnityEngine;

public enum PieceColor
{
    White,
    Black
}

[RequireComponent(typeof(SpriteRenderer))]
public class Piece : MonoBehaviour
{
    private PieceColor color;
    private Case currentCase;

    public PieceColor Color { get => color; protected set => color = value; }
    public Case CurrentCase { get => currentCase; set => currentCase = value; }

    public void Initialize(PieceColor pieceColor)
    {
        Color = pieceColor;
        GetComponent<SpriteRenderer>().color = (pieceColor == PieceColor.White) ? UnityEngine.Color.white : UnityEngine.Color.black;
    }

    private void OnMouseDown()
    {
        FindAnyObjectByType<GameController>().SelectPiece(this);
    }
}
