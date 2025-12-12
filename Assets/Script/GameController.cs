using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class GameController : MonoBehaviour
{
    public GameObject piecePrefab; 
    public List<Case> allCases = new List<Case>();

    void Start()
    {
        SetupBoard();
    }

    void SetupBoard()
    {
        allCases = new List<Case>(FindObjectsByType<Case>(FindObjectsSortMode.None));
        if (allCases == null || allCases.Count == 0) return;

        // 1. Augmentation de la tolérance (0.2f) pour gérer le placement manuel imparfait
        float eps = 0.2f; 
        List<float> rowYs = new List<float>();
        
        foreach (var c in allCases)
        {
            float y = c.transform.position.y;
            // On vérifie si on a déjà une ligne à cette hauteur (à peu près)
            if (!rowYs.Any(v => Mathf.Abs(v - y) < eps))
                rowYs.Add(y);
        }

        // On trie les Y du haut vers le bas
        rowYs = rowYs.OrderByDescending(v => v).ToList();

        // On construit la grille
        List<List<Case>> grid = new List<List<Case>>();
        foreach (var y in rowYs)
        {
            var rowCases = allCases
                .Where(c => Mathf.Abs(c.transform.position.y - y) < eps)
                .OrderBy(c => c.transform.position.x) // Tri gauche -> droite
                .ToList();
            grid.Add(rowCases);
        }

        int rows = grid.Count;
        Debug.Log($"Grille détectée : {rows} lignes.");

        // 2. Placement des pièces
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < grid[r].Count; c++)
            {
                Case current = grid[r][c];

                // --- CORRECTION PRINCIPALE : LE CENTRE VIDE ---
                // Si on est à la ligne du milieu (index 2) et colonne du milieu (index 4)
                if (r == 2 && c == 4) 
                {
                    continue; // On passe au suivant sans créer de pièce
                }

                PieceColor color;

                // Les 2 lignes du HAUT (0 et 1) -> TOUT NOIR
                if (r < 2) 
                {
                    color = PieceColor.Black;
                }
                // Les 2 lignes du BAS (3 et 4) -> TOUT BLANC
                else if (r > 2) 
                {
                    color = PieceColor.White;
                }
                // La ligne du MILIEU (2) -> ALTERNANCE
                else 
                {
                    // Motif classique Fanorona : Blanc, Noir, Blanc, Noir, [VIDE], Noir, Blanc, Noir, Blanc
                    // Indices : 0, 1, 2, 3, [4], 5, 6, 7, 8
                    
                    // Partie gauche (0,1,2,3)
                    if (c < 4) 
                        color = (c % 2 == 0) ? PieceColor.White : PieceColor.Black;
                    // Partie droite (5,6,7,8) - on inverse pour la symétrie ou on continue
                    else 
                        color = (c % 2 != 0) ? PieceColor.White : PieceColor.Black;
                }

                SpawnPiece(current, color);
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