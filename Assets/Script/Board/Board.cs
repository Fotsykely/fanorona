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
}
