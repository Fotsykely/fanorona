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
    private SpriteRenderer contourRenderer;

    public PieceColor Color { get => color; protected set => color = value; }
    public Case CurrentCase { get => currentCase; set => currentCase = value; }

    private void Awake()
    {
        // Get The child named SelectionContour
        Transform contourTransform = transform.Find("SelectionContour");
        if (contourTransform != null)
        {
            contourRenderer = contourTransform.GetComponent<SpriteRenderer>();
            contourRenderer.enabled = false;
        }
    }

    public void Initialize(PieceColor pieceColor)
    {
        Color = pieceColor;
        GetComponent<SpriteRenderer>().color = (pieceColor == PieceColor.White) ? UnityEngine.Color.white : UnityEngine.Color.black;
    }

    public void SetSelected(bool isSelected)
    {
        if (contourRenderer != null)
        {
            contourRenderer.enabled = isSelected;
        }
    }
}
