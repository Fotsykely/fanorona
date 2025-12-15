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
            Debug.Log($"It's not your turn, it's {currentPlayer} to play.");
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
            if (IsValidMove(selectedPiece.CurrentCase, clickedCase))
            {
                MoveAndCapture(selectedPiece, clickedCase);
            }
            else
            {
                Debug.Log("Invalid move: Target case is not a neighbor.");
            }
        }
    }

    private bool IsValidMove(Case startCase, Case endCase)
    {
        return startCase.Neighbors.Contains(endCase);
    }

    private void MoveAndCapture(Piece piece, Case targetCase)
    {
        // Save the starting case before moving piece
        Case startCase = piece.CurrentCase;

        MovePiece(piece, targetCase);

        HandleCapture(startCase, targetCase);

        selectedPiece.SetSelected(false);
        selectedPiece = null; // Deselect after move

        SwicthTurn();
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


    private void HandleCapture(Case startCase, Case endCase)
    {
        int rowDiff = endCase.Row - startCase.Row;
        int colDiff = endCase.Col - startCase.Col;

        // Verify percussion capture
        List<Piece> percussionCaptured = CheckLineCapture(endCase, rowDiff, colDiff, currentPlayer);

        // Verify aspiration capture
        List<Piece> aspirationCaptured = CheckLineCapture(startCase, -rowDiff, -colDiff, currentPlayer);

        // NOTE: In the rule of fanorona, if both captures are possible, only one can be chosen.
        // Here we prioritize percussion capture over aspiration capture. Adjust as needed.
        // TODO: Implement player choice if both captures are possible.
        if (percussionCaptured.Count > 0)
        {
            RemovePieces(percussionCaptured);
        }
        else if (aspirationCaptured.Count > 0)
        {
            RemovePieces(aspirationCaptured);
        }
    }

    /// <summary>
    /// Check for capturable pieces in a line from the start case in the given direction.
    /// </summary>
    private List<Piece> CheckLineCapture(Case startCase, int rowDif, int colDiff, PieceColor attackerColor)
    {
        List<Piece> capturedPieces = new List<Piece>();

        int currentRow = startCase.Row + rowDif;
        int currentCol = startCase.Col + colDiff;

        while (true)
        {
            Case currentCase = board.GetCase(currentRow, currentCol);
            if (currentCase == null || !currentCase.IsOccupied)
                break;

            Piece currentPiece = currentCase.OccupiedBy;
            if (currentPiece.Color != attackerColor)
            {
                capturedPieces.Add(currentPiece);
            }
            else
            {
                break; // Stop if we reach a piece of the same color
            }

            currentRow += rowDif;
            currentCol += colDiff;
        }

        return capturedPieces;
    }

    private void RemovePieces(List<Piece> pieces)
    {
        foreach (var piece in pieces)
        {
            if (piece.CurrentCase != null)
            {
                piece.CurrentCase.OccupiedBy = null;
            }
            Destroy(piece.gameObject);
        }
    }
 
    private void SwicthTurn()
    {
        currentPlayer = (currentPlayer == PieceColor.White) ? PieceColor.Black : PieceColor.White;
    }
}