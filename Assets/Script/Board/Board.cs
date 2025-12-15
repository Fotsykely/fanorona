using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class Board : MonoBehaviour
{
    [Header("Board Setup")]
    [SerializeField] private List<Case> allCases = new List<Case>();

    public List<List<Case>> BoardGrid { get; private set; } = new List<List<Case>>();
    public int Rows => BoardGrid.Count;

    /// <summary>
    /// Build the board grid structure based on case positions.
    /// </summary>
    public void InitializeBoard()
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
            BoardGrid.Add(rowCases);
        }

        // Set coordinates for each case
        for (int r = 0; r < BoardGrid.Count; r++)
        {
            for (int c = 0; c < BoardGrid[r].Count; c++)
            {
                BoardGrid[r][c].SetCoordinates(r, c);
            }
        }

        LinkNeighbors();
    }

    /// <summary>
    /// Get the case at the specified row and column.
    /// </summary>
    /// <param name="row"></param>
    /// <param name="col"></param>
    /// <returns></returns>
    public Case GetCase(int row, int col)
    {
        if (row >= 0 && row < BoardGrid.Count && col >= 0 && col < BoardGrid[row].Count)
        {
            return BoardGrid[row][col];
        }
        return null;
    }

    /// <summary>
    /// Link neighboring cases based on board rules.
    /// </summary>
    private void LinkNeighbors()
    {
        int numRows = BoardGrid.Count;
        for (int r = 0; r < numRows; r++)
        {
            int numCols = BoardGrid[r].Count;
            for (int c = 0; c < numCols; c++)
            {
                Case currentCase = BoardGrid[r][c];
                currentCase.Neighbors.Clear();

                // Check hozizontal and vertical neighbors
                AddNeighborIfValid(currentCase, r - 1, c); // Up
                AddNeighborIfValid(currentCase, r + 1, c); // Down
                AddNeighborIfValid(currentCase, r, c - 1); // Left
                AddNeighborIfValid(currentCase, r, c + 1); // Right

                if ((r + c) % 2 == 0) // Diagonal neighbors only for even (r+c)
                {
                    AddNeighborIfValid(currentCase, r - 1, c - 1); // Up-Left
                    AddNeighborIfValid(currentCase, r - 1, c + 1); // Up-Right
                    AddNeighborIfValid(currentCase, r + 1, c - 1); // Down-Left
                    AddNeighborIfValid(currentCase, r + 1, c + 1); // Down-Right
                }
            }
        }
    }

    private void AddNeighborIfValid(Case currentCase, int r, int c)
    {
        Case neighbor = GetCase(r, c);
        if (neighbor != null)
        {
            currentCase.Neighbors.Add(neighbor);
        }
    }
}
