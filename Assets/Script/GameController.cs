using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class GameController : MonoBehaviour
{
    [Header("Game Settings")]
    [SerializeField] private GameObject piecePrefab; 

    [Header("Board Setup")]    
    [SerializeField] private List<Case> allCases = new List<Case>();

    private List<List<Case>> boardGrid = new List<List<Case>>();

    void Start()
    {
        InitializeGame();
    }

    private void InitializeGame()
    {
        BuildGrid();

        PlaceStartingPieces();
    }

    /// <summary>
    /// Get all cases in the scene and build the board grid structure.
    /// Based on their positions.
    /// </summary>
    private void BuildGrid()
    {
        allCases = new List<Case>(FindObjectsByType<Case>(FindObjectsSortMode.None));
        if (allCases == null || allCases.Count == 0) return;

        float eps = 0.2f;   // Tolerance for floating point comparison 
        List<float> rowYs = new List<float>();

        // Identify unique row Y positions
        foreach (var c in allCases)
        {
            float y = c.transform.position.y;
            if (!rowYs.Any(v => Mathf.Abs(v - y) < eps))    
                rowYs.Add(y);
        }

        // Sort Y positions from top to bottom
        rowYs = rowYs.OrderByDescending(v => v).ToList();

        // Build the grid
        foreach (var y in rowYs)
        {
            var rowCases = allCases
                .Where(c => Mathf.Abs(c.transform.position.y - y) < eps)
                .OrderBy(c => c.transform.position.x) // Sort left to right
                .ToList();
            boardGrid.Add(rowCases);
        }
    }

    /// <summary>
    /// Place starting pieces on the board according to game rules.
    /// </summary>
    private void PlaceStartingPieces()
    {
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

                SpawnPiece(currentCase, color);
            }
        }
    }

    void SpawnPiece(Case targetCase, PieceColor color)
    {
        GameObject newPieceObj = Instantiate(piecePrefab, targetCase.transform);
        newPieceObj.transform.localPosition = Vector3.zero;
        
        Piece pieceScript = newPieceObj.GetComponent<Piece>();
        pieceScript.Initialize(color);
        
        targetCase.SetPiece(pieceScript);
        newPieceObj.name = $"Piece_{color}";
    }
}