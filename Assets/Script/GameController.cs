using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class GameController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Board board;
    [SerializeField] private GameObject piecePrefab; 

    private Piece selectedPiece;
    private PieceColor currentPlayer;

    void Start()
    {
        InitializeGame();
    }

    private void InitializeGame()
    {
        board.InitializeBoard();

        PlaceStartingPieces();
        currentPlayer = PieceColor.White; // White starts first
    }

    /// <summary>
    /// Place starting pieces on the board according to game rules.
    /// </summary>
    private void PlaceStartingPieces()
    {
        var boardGrid = board.BoardGrid;
        int rows = boardGrid.Count;
        if (rows == 0) return;

        int centerRowIndex = rows / 2;

        for (int r = 0; r < rows; r++)
        {
            int cols = boardGrid[r].Count;
            int centerColIndex = cols / 2;

            for (int c = 0; c < cols; c++)
            {
                Case currentCase = boardGrid[r][c];

                // Skip the center case
                if (r == centerRowIndex && c == centerColIndex)
                    continue;

                PieceColor color = GetStartingColor(centerRowIndex, r, centerColIndex, c);

                SpawnPiece(currentCase, color);
            }
        }
    }

    private static PieceColor GetStartingColor(int centerRowIndex, int r, int centerColIndex, int c)
    {
        PieceColor color;
        if (r < centerRowIndex) // Top half
        {
            color = PieceColor.Black;
        }
        else if (r > centerRowIndex) // Bottom half
        {
            color = PieceColor.White;
        }
        else // Middle row
        {
            // Alternate colors, skipping center
            // Left side
            if (c < centerColIndex)
                color = (c % 2 == 0) ? PieceColor.White : PieceColor.Black;
            // Right side
            else
                color = (c % 2 != 0) ? PieceColor.White : PieceColor.Black;
        }

        return color;
    }

    private void SpawnPiece(Case targetCase, PieceColor color)
    {
        GameObject newPieceObj = Instantiate(piecePrefab, targetCase.transform);
        newPieceObj.transform.localPosition = Vector3.zero;
        
        Piece pieceScript = newPieceObj.GetComponent<Piece>();
        pieceScript.Initialize(color);
        
        targetCase.SetPiece(pieceScript);
        newPieceObj.name = $"Piece_{color}";
    }

    public void SelectPiece(Piece piece)
    {
        if (piece.Color != currentPlayer)
        {
            Debug.Log($"Ce n'est pas encore ton tour, c'est au {currentPlayer} de joué.");
            return;
        }

        // Deselect previous piece if any
        if (selectedPiece != null)
        {
            selectedPiece.SetSelected(false);
        }
        
        selectedPiece = piece;
        selectedPiece.SetSelected(true);
    }

    public void OnCaseClicked(Case clickedCase)
    {
        if (selectedPiece != null && !clickedCase.IsOccupied)
        {
            if (selectedPiece.CurrentCase.Neighbors.Contains(clickedCase))
            {
                MovePiece(selectedPiece, clickedCase);
                selectedPiece.SetSelected(false);
                selectedPiece = null; // Deselect after move

                SwicthTurn();
            }
            else
            {
                Debug.Log("Invalid move: Target case is not a neighbor.");
            }
        }
    }

    private void MovePiece(Piece piece, Case targetCase)
    {
        // Implement piece movement logic here
        if (piece.CurrentCase != null)
        {
            piece.CurrentCase.OccupiedBy = null;
        }

        targetCase.SetPiece(piece);
    }

    private void SwicthTurn()
    {
        currentPlayer = (currentPlayer == PieceColor.White) ? PieceColor.Black : PieceColor.White;
    }
}