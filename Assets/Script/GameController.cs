using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System;

public class GameController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Board board;
    [SerializeField] private GameObject piecePrefab; 

    private Piece selectedPiece;
    private PieceColor currentPlayer;
    private bool isChaining = false;
    private Vector2Int lastMoveDirection;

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
        // can't select other pieces if chaining or not your turn
        if (piece.Color != currentPlayer && !isChaining)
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
                if (isChaining)
                {
                    // In chaining mode, prevent moving in the same direction as last move
                    int rowDiff = clickedCase.Row - selectedPiece.CurrentCase.Row;
                    int colDiff = clickedCase.Col - selectedPiece.CurrentCase.Col;
                    Vector2Int moveDirection = new Vector2Int(rowDiff, colDiff);

                    if (moveDirection == lastMoveDirection)
                    {
                        Debug.Log("Invalid move: Cannot move in the same direction as the last capture during chaining.");
                        return;
                    }
                }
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

        // Determine move direction
        int rowDiff = targetCase.Row - startCase.Row;
        int colDiff = targetCase.Col - startCase.Col;
        Vector2Int currentMoveDirection = new Vector2Int(rowDiff, colDiff);

        MovePiece(piece, targetCase);

        bool hasCaptured = HandleCapture(startCase, targetCase);

        if (hasCaptured)
        {
            // On enregistre la direction pour l'interdire au prochain coup
            lastMoveDirection = currentMoveDirection;

            // On vérifie si un autre coup est possible
            if (CanCaptureAgain(piece))
            {
                Debug.Log("Prise multiple possible ! Continuez à jouer.");
                isChaining = true;
                // On garde la pièce sélectionnée
                selectedPiece = piece;
                selectedPiece.SetSelected(true);
                return; // ON NE CHANGE PAS DE TOUR
            }
        }

        EndTurn();
    }

    private void EndTurn()
    {
        isChaining = false;
        lastMoveDirection = Vector2Int.zero;

        selectedPiece.SetSelected(false);
        selectedPiece = null;

        SwitchTurn();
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


    private bool HandleCapture(Case startCase, Case endCase)
    {
        int rowDiff = endCase.Row - startCase.Row;
        int colDiff = endCase.Col - startCase.Col;
        bool hasCaptured = false;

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

            hasCaptured = true;
        }
        else if (aspirationCaptured.Count > 0)
        {
            RemovePieces(aspirationCaptured);

            hasCaptured = true;
        }

        return hasCaptured;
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

        // After removing pieces, check for win condition
        StartCoroutine(WaitAndCheckWinCondition());
    }

    /// <summary>
    /// Check if the piece can capture again in a chaining move.
    /// </summary>
    private bool CanCaptureAgain(Piece piece)
    {
        Case currentCase = piece.CurrentCase;

        foreach (var neighbor in currentCase.Neighbors)
        {
            int rowDiff = neighbor.Row - currentCase.Row;
            int colDiff = neighbor.Col - currentCase.Col;
            Vector2Int direction = new Vector2Int(rowDiff, colDiff);

            // Cannot move in the same direction as last move
            if (direction == lastMoveDirection) 
                continue;

            if (!neighbor.IsOccupied)
            {

                List<Piece> percussionCaptured = CheckLineCapture(neighbor, rowDiff, colDiff, piece.Color);
                List<Piece> aspirationCaptured = CheckLineCapture(currentCase, -rowDiff, -colDiff, piece.Color);

                if (percussionCaptured.Count > 0 || aspirationCaptured.Count > 0)
                {
                    return true;
                }
            }
        }

        return false;
    }
 
    private void SwitchTurn()
    {
        currentPlayer = (currentPlayer == PieceColor.White) ? PieceColor.Black : PieceColor.White;
    }

    private IEnumerator WaitAndCheckWinCondition()
    {
        // Wait for the end of the frame to ensure all destructions are accounted for
        yield return new WaitForEndOfFrame();
        CheckWinCondition();
    }

    private void CheckWinCondition()
    {
        var allPieces = FindObjectsByType<Piece>(FindObjectsSortMode.None);

        int whiteCount = allPieces.Count(p => p.Color == PieceColor.White);
        int blackCount = allPieces.Count(p => p.Color == PieceColor.Black);

        if (whiteCount == 0)
        {
            Debug.Log("Black wins!");
            EndGame("Black wins!");
        }
        else if (blackCount == 0)
        {
            Debug.Log("White wins!");
            EndGame("White wins!");
        }
        else if (whiteCount == 1 && blackCount == 1)
        {
            Debug.Log("It's a draw!");
            EndGame("It's a draw!");
        }
    }

    private void EndGame(string message)
    {
        // TODO: Add end game UI here
        Debug.Log($"FIN DE PARTIE : {message}");
        
        // Disable the script to prevent further clicks
        this.enabled = false; 
    }
}