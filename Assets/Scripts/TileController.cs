using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TileController : MonoBehaviour
{
    public GameObject Tile;
    public GameObject occupyingPiece;
    public bool isOccupied = false;
    public Controller boardController;
    public string squareColor;

    private void Start()
    {
        Tile.SetActive(false);
    }
    // player selects a square to move to
    private void OnMouseDown()
    {
        boardController.MovePiece(Tile);
    }

    public void SetActive(bool var)
    {
        Tile.SetActive(var);
    }
}
