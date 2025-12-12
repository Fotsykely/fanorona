using UnityEngine;
using System.Collections.Generic;
using System.Linq; // Nécessaire pour le tri

public class GameController : MonoBehaviour
{
    public GameObject piecePrefab; 
    
    // Liste pour stocker toutes les cases trouvées
    public List<Case> allCases = new List<Case>();

    void Start()
    {
        SetupBoard();
    }

    void SetupBoard()
    {
        // 1. Trouver toutes les cases dans la scène
        allCases = new List<Case>(FindObjectsByType<Case>(FindObjectsSortMode.None));

        // 2. Trier les cases pour avoir un ordre logique (Haut-Gauche vers Bas-Droite)
        // On trie par Y décroissant (du haut vers le bas), puis par X croissant
        allCases = allCases.OrderByDescending(c => c.transform.position.y)
                           .ThenBy(c => c.transform.position.x)
                           .ToList();

        // 3. Placer les pièces selon les règles du Fanorona (45 cases)
        for (int i = 0; i < allCases.Count; i++)
        {
            Case currentCase = allCases[i];

            // Les 2 premières lignes (indices 0 à 17) -> NOIRS
            if (i < 18) 
            {
                SpawnPiece(currentCase, PieceColor.Black);
            }
            // Les 2 dernières lignes (indices 27 à 44) -> BLANCS
            else if (i >= 27)
            {
                SpawnPiece(currentCase, PieceColor.White);
            }
            // La ligne du milieu (indices 18 à 26) -> ALTERNANCE
            else
            {
                // Pair = Blanc, Impair = Noir (ou inversement selon ta préférence)
                if (i % 2 == 0) SpawnPiece(currentCase, PieceColor.White);
                else SpawnPiece(currentCase, PieceColor.Black);
            }
        }
    }

    void SpawnPiece(Case targetCase, PieceColor color)
    {
        // Créer la pièce
        GameObject newPieceObj = Instantiate(piecePrefab);
        Piece pieceScript = newPieceObj.GetComponent<Piece>();
        
        // Initialiser
        pieceScript.Initialize(color);
        
        // Placer sur la case (ceci appelle ton SetPiece corrigé)
        targetCase.SetPiece(pieceScript);
        
        // Organisation dans la hiérarchie
        newPieceObj.transform.SetParent(targetCase.transform);
        newPieceObj.name = "Piece_" + targetCase.transform.position.x + "_" + targetCase.transform.position.y;
    }
}