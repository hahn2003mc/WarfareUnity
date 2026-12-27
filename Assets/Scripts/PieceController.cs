using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class PieceController : MonoBehaviour
{
    public GameObject currentPosition;
    public Controller boardController;
    public GameObject Piece;
    public string pieceType;
    public string pieceColor;
    public bool canJump;
    public bool canSacrifice;
    public int movementLimit = 0;

    void Start()
    {
        pieceType = Piece.name.Replace("Black", "").Replace("White", "");
        pieceType = pieceType.Substring(0, pieceType.Length - 1);
        pieceColor = Piece.name.Substring(0, 5);

        if (pieceType == "General")
        {
            canJump = false;
            canSacrifice = true;
            movementLimit = 13;
        }
        if (pieceType == "Admiral")
        {
            canJump = false;
            canSacrifice = true;
            movementLimit = 13;
        }
        if (pieceType == "Army")
        {
            canJump = false;
            canSacrifice = false;
            movementLimit = 3;
        }
        if (pieceType == "Navy")
        {
            canJump = false;
            canSacrifice = false;
            movementLimit = 3;
        }
        if (pieceType == "Marines")
        {
            canJump = false;
            canSacrifice = false;
            movementLimit = 3;
        }
        if (pieceType == "AirForce")
        {
            canJump = true;
            canSacrifice = false;
            movementLimit = 3;
        }
        if (pieceType == "SS")
        {
            canJump = false;
            canSacrifice = false;
            movementLimit = 13;
        }
        if (pieceType == "JEL")
        {
            canJump = true;
            canSacrifice = false;
            // ???
            movementLimit = 2;
        }
    }

    // piece clicked --> generate legal moves
    private void OnMouseDown()
    {
        if (pieceColor == boardController.playerTurn)
        {
            List<string> legalMoves = boardController.GetLegalMoves(Piece, currentPosition, pieceType);
            boardController.ClearLegalMoves();
            boardController.DisplayLegalMoves(legalMoves);
        }
    }
}
