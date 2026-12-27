using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.UI.Image;

public class Controller : MonoBehaviour
{
    public GameObject BlackJEL1;
    public GameObject BlackJEL2;
    public GameObject BlackJEL3;
    public GameObject BlackSS1;
    public GameObject BlackSS2;
    public GameObject BlackArmy1;
    public GameObject BlackArmy2;
    public GameObject BlackArmy3;
    public GameObject BlackArmy4;
    public GameObject BlackNavy1;
    public GameObject BlackNavy2;
    public GameObject BlackNavy3;
    public GameObject BlackNavy4;
    public GameObject BlackMarine1;
    public GameObject BlackMarine2;
    public GameObject BlackMarine3;
    public GameObject BlackMarine4;
    public GameObject BlackMarine5;
    public GameObject BlackAirForce1;
    public GameObject BlackAirForce2;
    public GameObject BlackAirForce3;
    public GameObject BlackAirForce4;
    public GameObject BlackAirForce5;
    public GameObject BlackAirForce6;
    public GameObject BlackGeneral;
    public GameObject BlackAdmiral;

    public GameObject WhiteJEL1;
    public GameObject WhiteJEL2;
    public GameObject WhiteJEL3;
    public GameObject WhiteSS1;
    public GameObject WhiteSS2;
    public GameObject WhiteArmy1;
    public GameObject WhiteArmy2;
    public GameObject WhiteArmy3;
    public GameObject WhiteArmy4;
    public GameObject WhiteNavy1;
    public GameObject WhiteNavy2;
    public GameObject WhiteNavy3;
    public GameObject WhiteNavy4;
    public GameObject WhiteMarine1;
    public GameObject WhiteMarine2;
    public GameObject WhiteMarine3;
    public GameObject WhiteMarine4;
    public GameObject WhiteMarine5;
    public GameObject WhiteAirForce1;
    public GameObject WhiteAirForce2;
    public GameObject WhiteAirForce3;
    public GameObject WhiteAirForce4;
    public GameObject WhiteAirForce5;
    public GameObject WhiteAirForce6;
    public GameObject WhiteGeneral;
    public GameObject WhiteAdmiral;

    public GameObject A1;
    public GameObject A2;
    public GameObject A3;
    public GameObject A4;
    public GameObject A5;
    public GameObject A6;
    public GameObject A7;
    public GameObject A8;
    public GameObject A9;
    public GameObject A10;
    public GameObject A11;
    public GameObject A12;
    public GameObject A13;
    public GameObject B1;
    public GameObject B2;
    public GameObject B3;
    public GameObject B4;
    public GameObject B5;
    public GameObject B6;
    public GameObject B7;
    public GameObject B8;
    public GameObject B9;
    public GameObject B10;
    public GameObject B11;
    public GameObject B12;
    public GameObject B13;
    public GameObject C1;
    public GameObject C2;
    public GameObject C3;
    public GameObject C4;
    public GameObject C5;
    public GameObject C6;
    public GameObject C7;
    public GameObject C8;
    public GameObject C9;
    public GameObject C10;
    public GameObject C11;
    public GameObject C12;
    public GameObject C13;
    public GameObject D1;
    public GameObject D2;
    public GameObject D3;
    public GameObject D4;
    public GameObject D5;
    public GameObject D6;
    public GameObject D7;
    public GameObject D8;
    public GameObject D9;
    public GameObject D10;
    public GameObject D11;
    public GameObject D12;
    public GameObject D13;
    public GameObject E1;
    public GameObject E2;
    public GameObject E3;
    public GameObject E4;
    public GameObject E5;
    public GameObject E6;
    public GameObject E7;
    public GameObject E8;
    public GameObject E9;
    public GameObject E10;
    public GameObject E11;
    public GameObject E12;
    public GameObject E13;
    public GameObject F1;
    public GameObject F2;
    public GameObject F3;
    public GameObject F4;
    public GameObject F5;
    public GameObject F6;
    public GameObject F7;
    public GameObject F8;
    public GameObject F9;
    public GameObject F10;
    public GameObject F11;
    public GameObject F12;
    public GameObject F13;
    public GameObject G1;
    public GameObject G2;
    public GameObject G3;
    public GameObject G4;
    public GameObject G5;
    public GameObject G6;
    public GameObject G7;
    public GameObject G8;
    public GameObject G9;
    public GameObject G10;
    public GameObject G11;
    public GameObject G12;
    public GameObject G13;
    public GameObject H1;
    public GameObject H2;
    public GameObject H3;
    public GameObject H4;
    public GameObject H5;
    public GameObject H6;
    public GameObject H7;
    public GameObject H8;
    public GameObject H9;
    public GameObject H10;
    public GameObject H11;
    public GameObject H12;
    public GameObject H13;
    public GameObject I1;
    public GameObject I2;
    public GameObject I3;
    public GameObject I4;
    public GameObject I5;
    public GameObject I6;
    public GameObject I7;
    public GameObject I8;
    public GameObject I9;
    public GameObject I10;
    public GameObject I11;
    public GameObject I12;
    public GameObject I13;
    public GameObject J1;
    public GameObject J2;
    public GameObject J3;
    public GameObject J4;
    public GameObject J5;
    public GameObject J6;
    public GameObject J7;
    public GameObject J8;
    public GameObject J9;
    public GameObject J10;
    public GameObject J11;
    public GameObject J12;
    public GameObject J13;
    public GameObject K1;
    public GameObject K2;
    public GameObject K3;
    public GameObject K4;
    public GameObject K5;
    public GameObject K6;
    public GameObject K7;
    public GameObject K8;
    public GameObject K9;
    public GameObject K10;
    public GameObject K11;
    public GameObject K12;
    public GameObject K13;
    public GameObject L1;
    public GameObject L2;
    public GameObject L3;
    public GameObject L4;
    public GameObject L5;
    public GameObject L6;
    public GameObject L7;
    public GameObject L8;
    public GameObject L9;
    public GameObject L10;
    public GameObject L11;
    public GameObject L12;
    public GameObject L13;
    public GameObject M1;
    public GameObject M2;
    public GameObject M3;
    public GameObject M4;
    public GameObject M5;
    public GameObject M6;
    public GameObject M7;
    public GameObject M8;
    public GameObject M9;
    public GameObject M10;
    public GameObject M11;
    public GameObject M12;
    public GameObject M13;

    public string playerTurn;
    public string botColor;

    List<GameObject> Tiles = new List<GameObject>();
    List<GameObject> visibleTilesList = new List<GameObject>();

    List<GameObject> startingTiles = new List<GameObject>();
    List<GameObject> Pieces = new List<GameObject>();

    public int WhiteJELCounter = 3;
    public int BlackJELCounter = 3;

    GameObject currentPiece;
    GameObject currentPosition;

    int MINIMAX_SEARCH_DEPTH = 1;
    bool IS_BOT_PLAYING = true;

    bool GameOver = false;

    int rowMax = (int)'M' + 1;
    int rowMin = (int)'A' - 1;
    int colMax = 13 + 1;
    int colMin = 1 - 1;

    // values for pieces for bot implementation
    int MARINESVALUE = 4;
    int NAVYVALUE = 5;
    int ARMYVALUE = 5;
    int AIRFORCEVALUE = 6;
    int ADMIRALVALUE = 8;
    int GENERALVALUE = 8;
    int SSVALUE = 7;
    int JELVALUE = 100;

    public TMP_Text BlackValueText;
    public TMP_Text WhiteValueText;
    bool IsValidPath()
    {

        return true;
    }

    public List<string> GetLegalMoves(GameObject piece, GameObject position, string pieceType)
    {
        currentPiece = piece;
        currentPosition = position;
        string iteratePosition = position.name;
        bool canAdd;

        char row = iteratePosition[0];
        int column = int.Parse(iteratePosition.Substring(1));
        List<string> legalMoves = new List<string>();

        // calculate the possible squares
        List<string> possibleMoves = new List<string>();

        // for getting the movement limit of the piece
        PieceController pieceController = piece.GetComponent<PieceController>();

        if (pieceType == "Army")
        {
            int i = 0;
            canAdd = true;
            // same row movement --> row stays the same (right side)
            while (i < pieceController.movementLimit)
            {
                char part1 = row;
                int part2 = column + 2 * (i + 1); // army moves only on black squares rowwise
                if (part2 < colMax)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = part1 + (part2 - 1).ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                canAdd = false;
                                break;
                            }
                        }
                        j++;
                    }
                    // find the second obstructing tile
                    string obstructingTile2 = (char)part1 + part2.ToString();
                    j = 0;
                    while (j < Tiles.Count && canAdd)
                    {
                        if (Tiles[j].name == obstructingTile2)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }

                                // occupied by an enemy piece
                            }
                            // not obstructed by any piece, can add now
                            else
                            {
                                if (canAdd)
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                        }
                        j++;
                    }
                }
                if (!canAdd) { break; }
                i++;
            }

            i = 0;
            canAdd = true;
            // same row movement: left side
            while (i < pieceController.movementLimit)
            {
                char part1 = row;
                int part2 = column - 2 * (i + 1); // army moves only on black squares rowwise
                if (part2 > colMin)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)part1 + (part2 + 1).ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                canAdd = false;
                                break;
                            }
                        }
                        j++;
                    }
                    // find the second obstructing tile
                    string obstructingTile2 = part1 + part2.ToString();
                    j = 0;
                    while (j < Tiles.Count && canAdd)
                    {
                        if (Tiles[j].name == obstructingTile2)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }

                                // occupied by an enemy piece
                            }
                            // not obstructed by any piece, can add now
                            else
                            {
                                if (canAdd)
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                        }
                        j++;
                    }
                }
                if (!canAdd) { break; }
                i++;
            }





            i = 0;
            canAdd = true;
            // same column movement --> column stays the same (upward)
            while (i < pieceController.movementLimit)
            {
                int part1 = (int)row + 2 * (i + 1); // army moves only on black squares columnwise
                int part2 = column;
                if (part1 < rowMax)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)(part1 - 1) + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                canAdd = false;
                                break;
                            }
                        }
                        j++;
                    }
                    // find the second obstructing tile
                    string obstructingTile2 = (char)part1 + part2.ToString();
                    j = 0;
                    while (j < Tiles.Count && canAdd)
                    {
                        if (Tiles[j].name == obstructingTile2)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }

                                // occupied by an enemy piece
                            }
                            // not obstructed by any piece, can add now
                            else
                            {
                                if (canAdd)
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                        }
                        j++;
                    }
                }
                if (!canAdd) { break; }
                i++;
            }

            i = 0;
            canAdd = true;
            // same row movement: downward
            while (i < pieceController.movementLimit)
            {
                int part1 = (int)row - 2 * (i + 1); // army moves only on black squares rowwise
                int part2 = column;
                if (part1 > rowMin)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)(part1 + 1) + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                canAdd = false;
                                break;
                            }
                        }
                        j++;
                    }
                    // find the second obstructing tile
                    string obstructingTile2 = (char)part1 + part2.ToString();
                    j = 0;
                    while (j < Tiles.Count && canAdd)
                    {
                        if (Tiles[j].name == obstructingTile2)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }

                                // occupied by an enemy piece
                            }
                            // not obstructed by any piece, can add now
                            else
                            {
                                if (canAdd)
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                        }
                        j++;
                    }
                }
                if (!canAdd) { break; }
                i++;
            }






            // DIAGONAL MOVEMENT --> changing row and column

            // top right
            i = 0;
            canAdd = true;
            while (i < pieceController.movementLimit && canAdd)
            {
                int part1 = (int)row + (i + 1);
                int part2 = column + (i + 1);
                if ((part1 < rowMax) && (part2 < colMax))
                {
                    string result = (char)part1 + (part2.ToString());

                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == result)
                        {
                            GameObject Tile = Tiles[j];
                            TileController tileController = Tile.GetComponent<TileController>();
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }
                            }
                            else
                            {
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }


                }
                i++;
            }

            // top left
            i = 0;
            canAdd = true;
            while (i < pieceController.movementLimit && canAdd)
            {
                int part1 = (int)row + (i + 1);
                int part2 = column - (i + 1);
                if ((part1 < rowMax) && (part2 < colMax))
                {
                    string result = (char)part1 + (part2.ToString());

                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == result)
                        {
                            GameObject Tile = Tiles[j];
                            TileController tileController = Tile.GetComponent<TileController>();
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }
                            }
                            else
                            {
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }


                }
                i++;
            }

            // bottom right
            i = 0;
            canAdd = true;
            while (i < pieceController.movementLimit && canAdd)
            {
                int part1 = (int)row - (i + 1);
                int part2 = column + (i + 1);
                if ((part1 < rowMax) && (part2 < colMax))
                {
                    string result = (char)part1 + (part2.ToString());

                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == result)
                        {
                            GameObject Tile = Tiles[j];
                            TileController tileController = Tile.GetComponent<TileController>();
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }
                            }
                            else
                            {
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }


                }
                i++;
            }

            // bottom left
            i = 0;
            canAdd = true;
            while (i < pieceController.movementLimit && canAdd)
            {
                int part1 = (int)row - (i + 1);
                int part2 = column - (i + 1);
                if ((part1 < rowMax) && (part2 < colMax))
                {
                    string result = (char)part1 + (part2.ToString());

                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == result)
                        {
                            GameObject Tile = Tiles[j];
                            TileController tileController = Tile.GetComponent<TileController>();
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }
                            }
                            else
                            {
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }


                }
                i++;
            }

            return possibleMoves;

        }

        if (pieceType == "Navy")
        {
            int i = 0;
            canAdd = true;
            // same row movement --> row stays the same (right side)
            while (i < pieceController.movementLimit)
            {
                char part1 = row;
                int part2 = column + 2 * (i + 1); // army moves only on black squares rowwise
                if (part2 < colMax)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = part1 + (part2 - 1).ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                canAdd = false;
                                break;
                            }
                        }
                        j++;
                    }
                    // find the second obstructing tile
                    string obstructingTile2 = part1 + part2.ToString();
                    j = 0;
                    while (j < Tiles.Count && canAdd)
                    {
                        if (Tiles[j].name == obstructingTile2)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    string result = part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }

                                // occupied by an enemy piece
                            }
                            // not obstructed by any piece, can add now
                            else
                            {
                                if (canAdd)
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                        }
                        j++;
                    }
                }
                if (!canAdd) { break; }
                i++;
            }

            i = 0;
            canAdd = true;
            // same row movement: left side
            while (i < pieceController.movementLimit)
            {
                char part1 = row;
                int part2 = column - 2 * (i + 1); // army moves only on black squares rowwise
                if (part2 < colMax)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = part1 + (part2 + 1).ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                canAdd = false;
                                break;
                            }
                        }
                        j++;
                    }
                    // find the second obstructing tile
                    string obstructingTile2 = part1 + part2.ToString();
                    j = 0;
                    while (j < Tiles.Count && canAdd)
                    {
                        if (Tiles[j].name == obstructingTile2)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    string result = part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }

                                // occupied by an enemy piece
                            }
                            // not obstructed by any piece, can add now
                            else
                            {
                                if (canAdd)
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                        }
                        j++;
                    }
                }
                if (!canAdd) { break; }
                i++;
            }





            i = 0;
            canAdd = true;
            // same column movement --> column stays the same (upward)
            while (i < pieceController.movementLimit)
            {
                int part1 = (int)row + 2 * (i + 1); // army moves only on black squares columnwise
                int part2 = column;
                if (part1 < rowMax)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)(part1 - 1) + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                canAdd = false;
                                break;
                            }
                        }
                        j++;
                    }
                    // find the second obstructing tile
                    string obstructingTile2 = (char)part1 + part2.ToString();
                    j = 0;
                    while (j < Tiles.Count && canAdd)
                    {
                        if (Tiles[j].name == obstructingTile2)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }

                                // occupied by an enemy piece
                            }
                            // not obstructed by any piece, can add now
                            else
                            {
                                if (canAdd)
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                        }
                        j++;
                    }
                }
                if (!canAdd) { break; }
                i++;
            }

            i = 0;
            canAdd = true;
            // same column movement: downward
            while (i < pieceController.movementLimit)
            {
                int part1 = (int)row - 2 * (i + 1); // army moves only on black squares rowwise
                int part2 = column;
                if (part1 > rowMin)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)(part1 + 1) + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                canAdd = false;
                                break;
                            }
                        }
                        j++;
                    }
                    // find the second obstructing tile
                    string obstructingTile2 = (char)part1 + part2.ToString();
                    j = 0;
                    while (j < Tiles.Count && canAdd)
                    {
                        if (Tiles[j].name == obstructingTile2)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }

                                // occupied by an enemy piece
                            }
                            // not obstructed by any piece, can add now
                            else
                            {
                                if (canAdd)
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                        }
                        j++;
                    }
                }
                if (!canAdd) { break; }
                i++;
            }






            // DIAGONAL MOVEMENT --> changing row and column

            // top right
            i = 0;
            canAdd = true;
            while (i < pieceController.movementLimit && canAdd)
            {
                int part1 = (int)row + (i + 1);
                int part2 = column + (i + 1);
                if ((part1 < rowMax) && (part2 < colMax))
                {
                    string result = (char)part1 + (part2.ToString());

                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == result)
                        {
                            GameObject Tile = Tiles[j];
                            TileController tileController = Tile.GetComponent<TileController>();
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }
                            }
                            else
                            {
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }


                }
                i++;
            }

            // top left
            i = 0;
            canAdd = true;
            while (i < pieceController.movementLimit && canAdd)
            {
                int part1 = (int)row + (i + 1);
                int part2 = column - (i + 1);
                if ((part1 < rowMax) && (part2 < colMax))
                {
                    string result = (char)part1 + (part2.ToString());

                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == result)
                        {
                            GameObject Tile = Tiles[j];
                            TileController tileController = Tile.GetComponent<TileController>();
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }
                            }
                            else
                            {
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }


                }
                i++;
            }

            // bottom right
            i = 0;
            canAdd = true;
            while (i < pieceController.movementLimit && canAdd)
            {
                int part1 = (int)row - (i + 1);
                int part2 = column + (i + 1);
                if ((part1 < rowMax) && (part2 < colMax))
                {
                    string result = (char)part1 + (part2.ToString());

                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == result)
                        {
                            GameObject Tile = Tiles[j];
                            TileController tileController = Tile.GetComponent<TileController>();
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }
                            }
                            else
                            {
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }


                }
                i++;
            }

            // bottom left
            i = 0;
            canAdd = true;
            while (i < pieceController.movementLimit && canAdd)
            {
                int part1 = (int)row - (i + 1);
                int part2 = column - (i + 1);
                if ((part1 < rowMax) && (part2 < colMax))
                {
                    string result = (char)part1 + (part2.ToString());

                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == result)
                        {
                            GameObject Tile = Tiles[j];
                            TileController tileController = Tile.GetComponent<TileController>();
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }
                            }
                            else
                            {
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }


                }
                i++;
            }

            return possibleMoves;

        }

        if (pieceType == "AirForce")
        {
            int i = 0;
            // same row movement --> row stays the same (right side)
            while (i < pieceController.movementLimit)
            {
                char part1 = row;
                int part2 = column + (i + 1);
                if (part2 < colMax)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)part1 + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // do nothing; cannot capture a friendly piece
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                            // not occupied
                            else
                            {
                                string result = (char)part1 + (part2.ToString());
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }
                }
                i++;
            }

            i = 0;
            // same row movement --> left side
            while (i < pieceController.movementLimit)
            {
                char part1 = row;
                int part2 = column - (i + 1);
                if (part2 < colMax)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)part1 + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // do nothing; cannot capture a friendly piece
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                            else
                            {
                                string result = (char)part1 + (part2.ToString());
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }
                }
                i++;
            }



            i = 0;
            // same column movement --> upward
            while (i < pieceController.movementLimit)
            {
                int part1 = (int)row + (i + 1);
                int part2 = column;
                if (part2 < colMax)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)part1 + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // do nothing; cannot capture a friendly piece
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                            // not occupied
                            else
                            {
                                string result = (char)part1 + (part2.ToString());
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }
                }
                i++;
            }

            i = 0;
            // same column movement --> downward
            while (i < pieceController.movementLimit)
            {
                int part1 = (int)row - (i + 1);
                int part2 = column;
                if (part2 < colMax)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)part1 + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // do nothing; cannot capture a friendly piece
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                            // not occupied
                            else
                            {
                                string result = (char)part1 + (part2.ToString());
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }
                }
                i++;
            }


            // DIAGONAL MOVEMENT

            i = 0;
            // up and right
            while (i < pieceController.movementLimit)
            {
                int part1 = (int)row + (i + 1);
                int part2 = column + (i + 1);
                if (part2 < colMax)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)part1 + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // do nothing; cannot capture a friendly piece
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                            // not occupied
                            else
                            {
                                string result = (char)part1 + (part2.ToString());
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }
                }
                i++;
            }

            i = 0;
            // up and left
            while (i < pieceController.movementLimit)
            {
                int part1 = (int)row + (i + 1);
                int part2 = column - (i + 1);
                if (part2 < colMax)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)part1 + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // do nothing; cannot capture a friendly piece
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                            // not occupied
                            else
                            {
                                string result = (char)part1 + (part2.ToString());
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }
                }
                i++;
            }

            i = 0;
            // down and right
            while (i < pieceController.movementLimit)
            {
                int part1 = (int)row - (i + 1);
                int part2 = column + (i + 1);
                if (part2 < colMax)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)part1 + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // do nothing; cannot capture a friendly piece
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                            // not occupied
                            else
                            {
                                string result = (char)part1 + (part2.ToString());
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }
                }
                i++;
            }

            i = 0;
            // down and left
            while (i < pieceController.movementLimit)
            {
                int part1 = (int)row - (i + 1);
                int part2 = column - (i + 1);
                if (part2 < colMax)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)part1 + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // do nothing; cannot capture a friendly piece
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                            // not occupied
                            else
                            {
                                string result = (char)part1 + (part2.ToString());
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }
                }
                i++;
            }

            return possibleMoves;
        }

        if (pieceType == "JEL")
        {
            int i = 0;
            // same row movement --> row stays the same (right side)
            while (i < pieceController.movementLimit)
            {
                char part1 = row;
                int part2 = column + (i + 1);
                if (part2 < colMax)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)part1 + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);
                                // occupied by a friendly piece
                                if (obstructingPieceType == playerTurn)
                                {
                                    // do nothing; cannot capture a friendly piece
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                            // not occupied
                            else
                            {
                                string result = (char)part1 + (part2.ToString());
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }
                }
                i++;
            }

            i = 0;
            // same row movement --> left side
            while (i < pieceController.movementLimit)
            {
                char part1 = row;
                int part2 = column - (i + 1);
                if (part2 < colMax)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)part1 + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);
                                // occupied by a friendly piece
                                if (obstructingPieceType == playerTurn)
                                {
                                    // do nothing; cannot capture a friendly piece
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                            else
                            {
                                string result = (char)part1 + (part2.ToString());
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }
                }
                i++;
            }



            i = 0;
            // same column movement --> upward
            while (i < pieceController.movementLimit)
            {
                int part1 = (int)row + (i + 1);
                int part2 = column;
                if (part2 < colMax)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)part1 + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);
                                // occupied by a friendly piece
                                if (obstructingPieceType == playerTurn)
                                {
                                    // do nothing; cannot capture a friendly piece
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                            // not occupied
                            else
                            {
                                string result = (char)part1 + (part2.ToString());
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }
                }
                i++;
            }

            i = 0;
            // same column movement --> downward
            while (i < pieceController.movementLimit)
            {
                int part1 = (int)row - (i + 1);
                int part2 = column;
                if (part2 < colMax)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)part1 + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);
                                // occupied by a friendly piece
                                if (obstructingPieceType == playerTurn)
                                {
                                    // do nothing; cannot capture a friendly piece
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                            // not occupied
                            else
                            {
                                string result = (char)part1 + (part2.ToString());
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }
                }
                i++;
            }


            // DIAGONAL MOVEMENT

            i = 0;
            // up and right
            while (i < pieceController.movementLimit)
            {
                int part1 = (int)row + (i + 1);
                int part2 = column + (i + 1);
                if (part2 < colMax)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)part1 + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);
                                // occupied by a friendly piece
                                if (obstructingPieceType == playerTurn)
                                {
                                    // do nothing; cannot capture a friendly piece
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                            // not occupied
                            else
                            {
                                string result = (char)part1 + (part2.ToString());
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }
                }
                i++;
            }

            i = 0;
            // up and left
            while (i < pieceController.movementLimit)
            {
                int part1 = (int)row + (i + 1);
                int part2 = column - (i + 1);
                if (part2 < colMax)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)part1 + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);
                                // occupied by a friendly piece
                                if (obstructingPieceType == playerTurn)
                                {
                                    // do nothing; cannot capture a friendly piece
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                            // not occupied
                            else
                            {
                                string result = (char)part1 + (part2.ToString());
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }
                }
                i++;
            }

            i = 0;
            // down and right
            while (i < pieceController.movementLimit)
            {
                int part1 = (int)row - (i + 1);
                int part2 = column + (i + 1);
                if (part2 < colMax)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)part1 + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);
                                // occupied by a friendly piece
                                if (obstructingPieceType == playerTurn)
                                {
                                    // do nothing; cannot capture a friendly piece
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                            // not occupied
                            else
                            {
                                string result = (char)part1 + (part2.ToString());
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }
                }
                i++;
            }

            i = 0;
            // down and left
            while (i < pieceController.movementLimit)
            {
                int part1 = (int)row - (i + 1);
                int part2 = column - (i + 1);
                if (part2 < colMax)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)part1 + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);
                                // occupied by a friendly piece
                                if (obstructingPieceType == playerTurn)
                                {
                                    // do nothing; cannot capture a friendly piece
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                            // not occupied
                            else
                            {
                                string result = (char)part1 + (part2.ToString());
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }
                }
                i++;
            }

            return possibleMoves;
        }

        if (pieceType == "Marines")
        {
            int i = 0;
            canAdd = true;
            // same row movement --> row stays the same (right side)
            while (i < pieceController.movementLimit)
            {
                char part1 = row;
                int part2 = column + (i + 1); // army moves only on black squares rowwise
                if (part2 < colMax)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = part1 + (part2).ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                canAdd = false;
                                break;
                            }
                        }
                        j++;
                    }
                    // find the second obstructing tile
                    string obstructingTile2 = (char)part1 + part2.ToString();
                    j = 0;
                    while (j < Tiles.Count && canAdd)
                    {
                        if (Tiles[j].name == obstructingTile2)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    canAdd = false; // cannot capture non-diagonally
                                    break;
                                }

                                // occupied by an enemy piece
                            }
                            // not obstructed by any piece, can add now
                            else
                            {
                                if (canAdd)
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                        }
                        j++;
                    }
                }
                if (!canAdd) { break; }
                i++;
            }

            i = 0;
            canAdd = true;
            // same row movement: left side
            while (i < pieceController.movementLimit)
            {
                char part1 = row;
                int part2 = column - (i + 1); // army moves only on black squares rowwise
                if (part2 > colMin)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)part1 + (part2).ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                canAdd = false;
                                break;
                            }
                        }
                        j++;
                    }
                    // find the second obstructing tile
                    string obstructingTile2 = part1 + part2.ToString();
                    j = 0;
                    while (j < Tiles.Count && canAdd)
                    {
                        if (Tiles[j].name == obstructingTile2)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    canAdd = false; // cannot capture non-diagonally
                                    break;
                                }

                                // occupied by an enemy piece
                            }
                            // not obstructed by any piece, can add now
                            else
                            {
                                if (canAdd)
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                        }
                        j++;
                    }
                }
                if (!canAdd) { break; }
                i++;
            }





            i = 0;
            canAdd = true;
            // same column movement --> column stays the same (upward)
            while (i < pieceController.movementLimit)
            {
                int part1 = (int)row + (i + 1); // army moves only on black squares columnwise
                int part2 = column;
                if (part1 < rowMax)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)(part1) + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                canAdd = false;
                                break;
                            }
                        }
                        j++;
                    }
                    // find the second obstructing tile
                    string obstructingTile2 = (char)part1 + part2.ToString();
                    j = 0;
                    while (j < Tiles.Count && canAdd)
                    {
                        if (Tiles[j].name == obstructingTile2)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    canAdd = false;
                                    break;
                                }

                                // occupied by an enemy piece
                            }
                            // not obstructed by any piece, can add now
                            else
                            {
                                if (canAdd)
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                        }
                        j++;
                    }
                }
                if (!canAdd) { break; }
                i++;
            }

            i = 0;
            canAdd = true;
            // same row movement: downward
            while (i < pieceController.movementLimit)
            {
                int part1 = (int)row - (i + 1); // army moves only on black squares rowwise
                int part2 = column;
                if (part1 > rowMin)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)(part1) + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                canAdd = false;
                                break;
                            }
                        }
                        j++;
                    }
                    // find the second obstructing tile
                    string obstructingTile2 = (char)part1 + part2.ToString();
                    j = 0;
                    while (j < Tiles.Count && canAdd)
                    {
                        if (Tiles[j].name == obstructingTile2)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    canAdd = false;
                                    break;
                                }

                                // occupied by an enemy piece
                            }
                            // not obstructed by any piece, can add now
                            else
                            {
                                if (canAdd)
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                        }
                        j++;
                    }
                }
                if (!canAdd) { break; }
                i++;
            }






            // DIAGONAL MOVEMENT --> changing row and column

            // top right
            i = 0;
            canAdd = true;
            while (i < pieceController.movementLimit && canAdd)
            {
                int part1 = (int)row + (i + 1);
                int part2 = column + (i + 1);
                if ((part1 < rowMax) && (part2 < colMax))
                {
                    string result = (char)part1 + (part2.ToString());

                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == result)
                        {
                            GameObject Tile = Tiles[j];
                            TileController tileController = Tile.GetComponent<TileController>();
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }
                            }
                            else
                            {
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }


                }
                i++;
            }

            // top left
            i = 0;
            canAdd = true;
            while (i < pieceController.movementLimit && canAdd)
            {
                int part1 = (int)row + (i + 1);
                int part2 = column - (i + 1);
                if ((part1 < rowMax) && (part2 < colMax))
                {
                    string result = (char)part1 + (part2.ToString());

                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == result)
                        {
                            GameObject Tile = Tiles[j];
                            TileController tileController = Tile.GetComponent<TileController>();
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }
                            }
                            else
                            {
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }


                }
                i++;
            }

            // bottom right
            i = 0;
            canAdd = true;
            while (i < pieceController.movementLimit && canAdd)
            {
                int part1 = (int)row - (i + 1);
                int part2 = column + (i + 1);
                if ((part1 < rowMax) && (part2 < colMax))
                {
                    string result = (char)part1 + (part2.ToString());

                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == result)
                        {
                            GameObject Tile = Tiles[j];
                            TileController tileController = Tile.GetComponent<TileController>();
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }
                            }
                            else
                            {
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }


                }
                i++;
            }

            // bottom left
            i = 0;
            canAdd = true;
            while (i < pieceController.movementLimit && canAdd)
            {
                int part1 = (int)row - (i + 1);
                int part2 = column - (i + 1);
                if ((part1 < rowMax) && (part2 < colMax))
                {
                    string result = (char)part1 + (part2.ToString());

                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == result)
                        {
                            GameObject Tile = Tiles[j];
                            TileController tileController = Tile.GetComponent<TileController>();
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }
                            }
                            else
                            {
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }


                }
                i++;
            }

            return possibleMoves;
        }

        if (pieceType == "SS")
        {
            int i = 0;
            canAdd = true;
            // same row movement --> row stays the same (right side)
            while (i < pieceController.movementLimit)
            {
                char part1 = row;
                int part2 = column + (i + 1);
                if (part2 < colMax)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;
                    // find the first obstructing tile
                    string obstructingTile1 = (char)(part1) + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or a non-SS/JEL
                                if (obstructingPieceType == playerTurn)
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    if ((obstrucingPieceController.pieceType == "SS") || (obstrucingPieceController.pieceType == "JEL"))
                                    {
                                        string result = (char)part1 + (part2.ToString());
                                        possibleMoves.Add(result);
                                    }
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }
                            }
                            // not occupied
                            else 
                            {
                                string result = (char)part1 + (part2.ToString());
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }
                }
                if (!canAdd) { break; }
                i++;
            }

            i = 0;
            canAdd = true;
            // same row movement: left side
            while (i < pieceController.movementLimit)
            {
                char part1 = row;
                int part2 = column - (i + 1); // army moves only on black squares rowwise
                if (part2 > colMin)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)(part1) + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or a non-SS/JEL
                                if (obstructingPieceType == playerTurn)
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    if ((obstrucingPieceController.pieceType == "SS") || (obstrucingPieceController.pieceType == "JEL"))
                                    {
                                        string result = (char)part1 + (part2.ToString());
                                        possibleMoves.Add(result);
                                    }
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }
                            }
                            // not occupied
                            else
                            {
                                string result = (char)part1 + (part2.ToString());
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }
                }
                if (!canAdd) { break; }
                i++;
            }





            i = 0;
            canAdd = true;
            // same column movement --> column stays the same (upward)
            while (i < pieceController.movementLimit)
            {
                int part1 = (int)row + (i + 1); // army moves only on black squares columnwise
                int part2 = column;
                if (part1 < rowMax)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)(part1) + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or a non-SS/JEL
                                if (obstructingPieceType == playerTurn)
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    if ((obstrucingPieceController.pieceType == "SS") || (obstrucingPieceController.pieceType == "JEL"))
                                    {
                                        string result = (char)part1 + (part2.ToString());
                                        possibleMoves.Add(result);
                                    }
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }
                            }
                            // not occupied
                            else
                            {
                                string result = (char)part1 + (part2.ToString());
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }
                }
                if (!canAdd) { break; }
                i++;
            }

            i = 0;
            canAdd = true;
            // same row movement: downward
            while (i < pieceController.movementLimit)
            {
                int part1 = (int)row - (i + 1); // army moves only on black squares rowwise
                int part2 = column;
                if (part1 > rowMin)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)(part1) + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                /// occupied by a friendly piece or a non-SS/JEL
                                if (obstructingPieceType == playerTurn)
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    if ((obstrucingPieceController.pieceType == "SS") || (obstrucingPieceController.pieceType == "JEL"))
                                    {
                                        string result = (char)part1 + (part2.ToString());
                                        possibleMoves.Add(result);
                                    }
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }
                            }
                            // not occupied
                            else
                            {
                                string result = (char)part1 + (part2.ToString());
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }
                }
                if (!canAdd) { break; }
                i++;
            }






            // DIAGONAL MOVEMENT --> changing row and column

            // top right
            i = 0;
            canAdd = true;
            while (i < pieceController.movementLimit && canAdd)
            {
                int part1 = (int)row + (i + 1);
                int part2 = column + (i + 1);
                if ((part1 < rowMax) && (part2 < colMax))
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)(part1) + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or a non-SS/JEL
                                if (obstructingPieceType == playerTurn)
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    if ((obstrucingPieceController.pieceType == "SS") || (obstrucingPieceController.pieceType == "JEL"))
                                    {
                                        string result = (char)part1 + (part2.ToString());
                                        possibleMoves.Add(result);
                                    }
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }
                            }
                            // not occupied
                            else
                            {
                                string result = (char)part1 + (part2.ToString());
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }
                }
                if (!canAdd) { break; }
                i++;
            }

            // top left
            i = 0;
            canAdd = true;
            while (i < pieceController.movementLimit && canAdd)
            {
                int part1 = (int)row + (i + 1);
                int part2 = column - (i + 1);
                if ((part1 < rowMax) && (part2 < colMax))
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)(part1) + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or a non-SS/JEL
                                if (obstructingPieceType == playerTurn)
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    if ((obstrucingPieceController.pieceType == "SS") || (obstrucingPieceController.pieceType == "JEL"))
                                    {
                                        string result = (char)part1 + (part2.ToString());
                                        possibleMoves.Add(result);
                                    }
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }
                            }
                            // not occupied
                            else
                            {
                                string result = (char)part1 + (part2.ToString());
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }
                }
                if (!canAdd) { break; }
                i++;
            }

            // bottom right
            i = 0;
            canAdd = true;
            while (i < pieceController.movementLimit && canAdd)
            {
                int part1 = (int)row - (i + 1);
                int part2 = column + (i + 1);
                if ((part1 < rowMax) && (part2 < colMax))
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)(part1) + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or a non-SS/JEL
                                if (obstructingPieceType == playerTurn)
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    if ((obstrucingPieceController.pieceType == "SS") || (obstrucingPieceController.pieceType == "JEL"))
                                    {
                                        string result = (char)part1 + (part2.ToString());
                                        possibleMoves.Add(result);
                                    }
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }
                            }
                            // not occupied
                            else
                            {
                                string result = (char)part1 + (part2.ToString());
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }
                }
                if (!canAdd) { break; }
                i++;
            }

            // bottom left
            i = 0;
            canAdd = true;
            while (i < pieceController.movementLimit && canAdd)
            {
                int part1 = (int)row - (i + 1);
                int part2 = column - (i + 1);
                if ((part1 < rowMax) && (part2 < colMax))
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)(part1) + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or a non-SS/JEL
                                if (obstructingPieceType == playerTurn)
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    if ((obstrucingPieceController.pieceType == "SS") || (obstrucingPieceController.pieceType == "JEL"))
                                    {
                                        string result = (char)part1 + (part2.ToString());
                                        possibleMoves.Add(result);
                                    }
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }
                            }
                            // not occupied
                            else
                            {
                                string result = (char)part1 + (part2.ToString());
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }
                }
                if (!canAdd) { break; }
                i++;
            }

            return possibleMoves;
        }

        if (pieceType == "General")
        {
            int i = 0;
            canAdd = true;
            // same row movement --> row stays the same (right side)
            while (i < pieceController.movementLimit)
            {
                char part1 = row;
                int part2 = column + 2 * (i + 1); // army moves only on black squares rowwise
                if (part2 < colMax)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = part1 + (part2 - 1).ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                canAdd = false;
                                break;
                            }
                        }
                        j++;
                    }
                    // find the second obstructing tile
                    string obstructingTile2 = (char)part1 + part2.ToString();
                    j = 0;
                    while (j < Tiles.Count && canAdd)
                    {
                        if (Tiles[j].name == obstructingTile2)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }

                                // occupied by an enemy piece
                            }
                            // not obstructed by any piece, can add now
                            else
                            {
                                if (canAdd)
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                        }
                        j++;
                    }
                    // check if can sacrifice

                    // JEL Obstruction
                    string lastTileIteratedMin1 = (char)part1 + (part2 - 1).ToString();
                    {
                        j = 0;
                        while (j < Tiles.Count)
                        {
                            if (Tiles[j].name == lastTileIteratedMin1)
                            {
                                obstructingTile = Tiles[j];

                                TileController lastTile = obstructingTile.GetComponent<TileController>();

                                if (lastTile.isOccupied)
                                {
                                    GameObject lastPiece = lastTile.occupyingPiece;
                                    PieceController lastPieceController = lastPiece.GetComponent<PieceController>();

                                    if (lastPieceController.pieceType == "JEL" && lastPieceController.pieceColor != playerTurn)
                                    {
                                        string result = lastTileIteratedMin1;
                                        possibleMoves.Add(result);
                                    }
                                }
                            }
                            j++;
                        }
                    }

                    if (part2 + 1 == 13)
                    { 
                        string lastTileIteratedPlus1 = (char)part1 + (part2 + 1).ToString();
                        {
                            j = 0;
                            while (j < Tiles.Count)
                            {
                                if (Tiles[j].name == lastTileIteratedPlus1)
                                {
                                    obstructingTile = Tiles[j];

                                    TileController lastTile = obstructingTile.GetComponent<TileController>();

                                    if (lastTile.isOccupied)
                                    {
                                        GameObject lastPiece = lastTile.occupyingPiece;
                                        PieceController lastPieceController = lastPiece.GetComponent<PieceController>();

                                        if (lastPieceController.pieceType == "JEL" && lastPieceController.pieceColor != playerTurn)
                                        {
                                            string result = lastTileIteratedPlus1;
                                            possibleMoves.Add(result);
                                        }
                                    }
                                }
                                j++;
                            }
                        }
                    }

                }

                if (!canAdd) { break; }
                i++;
            }

            i = 0;
            canAdd = true;
            // same row movement: left side
            while (i < pieceController.movementLimit)
            {
                char part1 = row;
                int part2 = column - 2 * (i + 1); // army moves only on black squares rowwise
                if (part2 > colMin)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)part1 + (part2 + 1).ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                canAdd = false;
                                break;
                            }
                        }
                        j++;
                    }
                    // find the second obstructing tile
                    string obstructingTile2 = part1 + part2.ToString();
                    j = 0;
                    while (j < Tiles.Count && canAdd)
                    {
                        if (Tiles[j].name == obstructingTile2)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }

                                // occupied by an enemy piece
                            }
                            // not obstructed by any piece, can add now
                            else
                            {
                                if (canAdd)
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                        }
                        j++;
                    }

                    // JEL Obstruction
                    string lastTileIteratedPlus1 = (char)part1 + (part2 + 1).ToString();
                    {
                        j = 0;
                        while (j < Tiles.Count)
                        {
                            if (Tiles[j].name == lastTileIteratedPlus1)
                            {
                                obstructingTile = Tiles[j];

                                TileController lastTile = obstructingTile.GetComponent<TileController>();

                                if (lastTile.isOccupied)
                                {
                                    GameObject lastPiece = lastTile.occupyingPiece;
                                    PieceController lastPieceController = lastPiece.GetComponent<PieceController>();

                                    if (lastPieceController.pieceType == "JEL" && lastPieceController.pieceColor != playerTurn)
                                    {
                                        string result = lastTileIteratedPlus1;
                                        possibleMoves.Add(result);
                                    }
                                }
                            }
                            j++;
                        }
                    }

                    if (part2 - 1 == 1)
                    {
                        string lastTileIteratedMin1 = (char)part1 + (part2 - 1).ToString();
                        {
                            j = 0;
                            while (j < Tiles.Count)
                            {
                                if (Tiles[j].name == lastTileIteratedMin1)
                                {
                                    obstructingTile = Tiles[j];

                                    TileController lastTile = obstructingTile.GetComponent<TileController>();

                                    if (lastTile.isOccupied)
                                    {
                                        GameObject lastPiece = lastTile.occupyingPiece;
                                        PieceController lastPieceController = lastPiece.GetComponent<PieceController>();

                                        if (lastPieceController.pieceType == "JEL" && lastPieceController.pieceColor != playerTurn)
                                        {
                                            string result = lastTileIteratedMin1;
                                            possibleMoves.Add(result);
                                        }
                                    }
                                }
                                j++;
                            }
                        }
                    }

                }
                if (!canAdd) { break; }
                i++;
            }





            i = 0;
            canAdd = true;
            // same column movement --> column stays the same (upward)
            while (i < pieceController.movementLimit)
            {
                int part1 = (int)row + 2 * (i + 1); // army moves only on black squares columnwise
                int part2 = column;
                if (part1 < rowMax)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)(part1 - 1) + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                canAdd = false;
                                break;
                            }
                        }
                        j++;
                    }
                    // find the second obstructing tile
                    string obstructingTile2 = (char)part1 + part2.ToString();
                    j = 0;
                    while (j < Tiles.Count && canAdd)
                    {
                        if (Tiles[j].name == obstructingTile2)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }

                                // occupied by an enemy piece
                            }
                            // not obstructed by any piece, can add now
                            else
                            {
                                if (canAdd)
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                        }
                        j++;
                    }

                    // JEL Obstruction
                    string lastTileIteratedMin1 = (char)(part1 - 1) + (part2).ToString();
                    {
                        j = 0;
                        while (j < Tiles.Count)
                        {
                            if (Tiles[j].name == lastTileIteratedMin1)
                            {
                                obstructingTile = Tiles[j];

                                TileController lastTile = obstructingTile.GetComponent<TileController>();

                                if (lastTile.isOccupied)
                                {
                                    GameObject lastPiece = lastTile.occupyingPiece;
                                    PieceController lastPieceController = lastPiece.GetComponent<PieceController>();

                                    if (lastPieceController.pieceType == "JEL" && lastPieceController.pieceColor != playerTurn)
                                    {
                                        string result = lastTileIteratedMin1;
                                        possibleMoves.Add(result);
                                    }
                                }
                            }
                            j++;
                        }
                    }

                    if (part1 + 1 == (int)('M'))
                    {
                        string lastTileIteratedPlus1 = (char)(part1 + 1) + (part2).ToString();
                        {
                            j = 0;
                            while (j < Tiles.Count)
                            {
                                if (Tiles[j].name == lastTileIteratedPlus1)
                                {
                                    obstructingTile = Tiles[j];

                                    TileController lastTile = obstructingTile.GetComponent<TileController>();

                                    if (lastTile.isOccupied)
                                    {
                                        GameObject lastPiece = lastTile.occupyingPiece;
                                        PieceController lastPieceController = lastPiece.GetComponent<PieceController>();

                                        if (lastPieceController.pieceType == "JEL" && lastPieceController.pieceColor != playerTurn)
                                        {
                                            string result = lastTileIteratedPlus1;
                                            possibleMoves.Add(result);
                                        }
                                    }
                                }
                                j++;
                            }
                        }
                    }
                }
                if (!canAdd) { break; }
                i++;
            }

            i = 0;
            canAdd = true;
            // same row movement: downward
            while (i < pieceController.movementLimit)
            {
                int part1 = (int)row - 2 * (i + 1); // army moves only on black squares rowwise
                int part2 = column;
                if (part1 > rowMin)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)(part1 + 1) + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                canAdd = false;
                                break;
                            }
                        }
                        j++;
                    }
                    // find the second obstructing tile
                    string obstructingTile2 = (char)part1 + part2.ToString();
                    j = 0;
                    while (j < Tiles.Count && canAdd)
                    {
                        if (Tiles[j].name == obstructingTile2)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }

                                // occupied by an enemy piece
                            }
                            // not obstructed by any piece, can add now
                            else
                            {
                                if (canAdd)
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                        }
                        j++;
                    }


                    // JEL Obstruction
                    string lastTileIteratedPlus1 = (char)(part1 + 1) + (part2).ToString();
                    {
                        j = 0;
                        while (j < Tiles.Count)
                        {
                            if (Tiles[j].name == lastTileIteratedPlus1)
                            {
                                obstructingTile = Tiles[j];

                                TileController lastTile = obstructingTile.GetComponent<TileController>();

                                if (lastTile.isOccupied)
                                {
                                    GameObject lastPiece = lastTile.occupyingPiece;
                                    PieceController lastPieceController = lastPiece.GetComponent<PieceController>();

                                    if (lastPieceController.pieceType == "JEL" && lastPieceController.pieceColor != playerTurn)
                                    {
                                        string result = lastTileIteratedPlus1;
                                        possibleMoves.Add(result);
                                    }
                                }
                            }
                            j++;
                        }
                    }

                    if (part1 - 1 == (int)('A'))
                    {
                        string lastTileIteratedMin1 = (char)(part1 - 1) + (part2).ToString();
                        {
                            j = 0;
                            while (j < Tiles.Count)
                            {
                                if (Tiles[j].name == lastTileIteratedMin1)
                                {
                                    obstructingTile = Tiles[j];

                                    TileController lastTile = obstructingTile.GetComponent<TileController>();

                                    if (lastTile.isOccupied)
                                    {
                                        GameObject lastPiece = lastTile.occupyingPiece;
                                        PieceController lastPieceController = lastPiece.GetComponent<PieceController>();

                                        if (lastPieceController.pieceType == "JEL" && lastPieceController.pieceColor != playerTurn)
                                        {
                                            string result = lastTileIteratedMin1;
                                            possibleMoves.Add(result);
                                        }
                                    }
                                }
                                j++;
                            }
                        }
                    }

                }
                if (!canAdd) { break; }
                i++;
            }






            // DIAGONAL MOVEMENT --> changing row and column

            // top right
            i = 0;
            canAdd = true;
            while (i < pieceController.movementLimit && canAdd)
            {
                int part1 = (int)row + (i + 1);
                int part2 = column + (i + 1);
                if ((part1 < rowMax) && (part2 < colMax))
                {
                    string result = (char)part1 + (part2.ToString());

                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == result)
                        {
                            GameObject Tile = Tiles[j];
                            TileController tileController = Tile.GetComponent<TileController>();
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }
                            }
                            else
                            {
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }


                }
                i++;
            }

            // top left
            i = 0;
            canAdd = true;
            while (i < pieceController.movementLimit && canAdd)
            {
                int part1 = (int)row + (i + 1);
                int part2 = column - (i + 1);
                if ((part1 < rowMax) && (part2 < colMax))
                {
                    string result = (char)part1 + (part2.ToString());

                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == result)
                        {
                            GameObject Tile = Tiles[j];
                            TileController tileController = Tile.GetComponent<TileController>();
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }
                            }
                            else
                            {
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }


                }
                i++;
            }

            // bottom right
            i = 0;
            canAdd = true;
            while (i < pieceController.movementLimit && canAdd)
            {
                int part1 = (int)row - (i + 1);
                int part2 = column + (i + 1);
                if ((part1 < rowMax) && (part2 < colMax))
                {
                    string result = (char)part1 + (part2.ToString());

                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == result)
                        {
                            GameObject Tile = Tiles[j];
                            TileController tileController = Tile.GetComponent<TileController>();
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }
                            }
                            else
                            {
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }


                }
                i++;
            }

            // bottom left
            i = 0;
            canAdd = true;
            while (i < pieceController.movementLimit && canAdd)
            {
                int part1 = (int)row - (i + 1);
                int part2 = column - (i + 1);
                if ((part1 < rowMax) && (part2 < colMax))
                {
                    string result = (char)part1 + (part2.ToString());

                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == result)
                        {
                            GameObject Tile = Tiles[j];
                            TileController tileController = Tile.GetComponent<TileController>();
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }
                            }
                            else
                            {
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }


                }
                i++;
            }

            return possibleMoves;

        }

        if (pieceType == "Admiral")
        {
            int i = 0;
            canAdd = true;
            // same row movement --> row stays the same (right side)
            while (i < pieceController.movementLimit)
            {
                char part1 = row;
                int part2 = column + 2 * (i + 1); // army moves only on black squares rowwise
                if (part2 < colMax)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = part1 + (part2 - 1).ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                canAdd = false;
                                break;
                            }
                        }
                        j++;
                    }
                    // find the second obstructing tile
                    string obstructingTile2 = part1 + part2.ToString();
                    j = 0;
                    while (j < Tiles.Count && canAdd)
                    {
                        if (Tiles[j].name == obstructingTile2)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    string result = part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }

                                // occupied by an enemy piece
                            }
                            // not obstructed by any piece, can add now
                            else
                            {
                                if (canAdd)
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                        }
                        j++;
                    }
                    // JEL Obstruction
                    string lastTileIteratedMin1 = (char)part1 + (part2 - 1).ToString();
                    {
                        j = 0;
                        while (j < Tiles.Count)
                        {
                            if (Tiles[j].name == lastTileIteratedMin1)
                            {
                                obstructingTile = Tiles[j];

                                TileController lastTile = obstructingTile.GetComponent<TileController>();

                                if (lastTile.isOccupied)
                                {
                                    GameObject lastPiece = lastTile.occupyingPiece;
                                    PieceController lastPieceController = lastPiece.GetComponent<PieceController>();

                                    if (lastPieceController.pieceType == "JEL" && lastPieceController.pieceColor != playerTurn)
                                    {
                                        string result = lastTileIteratedMin1;
                                        possibleMoves.Add(result);
                                    }
                                }
                            }
                            j++;
                        }
                    }

                    if (part2 + 1 == 13)
                    {
                        string lastTileIteratedPlus1 = (char)part1 + (part2 + 1).ToString();
                        {
                            j = 0;
                            while (j < Tiles.Count)
                            {
                                if (Tiles[j].name == lastTileIteratedPlus1)
                                {
                                    obstructingTile = Tiles[j];

                                    TileController lastTile = obstructingTile.GetComponent<TileController>();

                                    if (lastTile.isOccupied)
                                    {
                                        GameObject lastPiece = lastTile.occupyingPiece;
                                        PieceController lastPieceController = lastPiece.GetComponent<PieceController>();

                                        if (lastPieceController.pieceType == "JEL" && lastPieceController.pieceColor != playerTurn)
                                        {
                                            string result = lastTileIteratedPlus1;
                                            possibleMoves.Add(result);
                                        }
                                    }
                                }
                                j++;
                            }
                        }
                    }
                }
                if (!canAdd) { break; }
                i++;
            }

            i = 0;
            canAdd = true;
            // same row movement: left side
            while (i < pieceController.movementLimit)
            {
                char part1 = row;
                int part2 = column - 2 * (i + 1); // army moves only on black squares rowwise
                if (part2 < colMax)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = part1 + (part2 + 1).ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                canAdd = false;
                                break;
                            }
                        }
                        j++;
                    }
                    // find the second obstructing tile
                    string obstructingTile2 = part1 + part2.ToString();
                    j = 0;
                    while (j < Tiles.Count && canAdd)
                    {
                        if (Tiles[j].name == obstructingTile2)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    string result = part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }

                                // occupied by an enemy piece
                            }
                            // not obstructed by any piece, can add now
                            else
                            {
                                if (canAdd)
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                        }
                        j++;
                    }
                    // JEL Obstruction
                    string lastTileIteratedPlus1 = (char)part1 + (part2 + 1).ToString();
                    {
                        j = 0;
                        while (j < Tiles.Count)
                        {
                            if (Tiles[j].name == lastTileIteratedPlus1)
                            {
                                obstructingTile = Tiles[j];

                                TileController lastTile = obstructingTile.GetComponent<TileController>();

                                if (lastTile.isOccupied)
                                {
                                    GameObject lastPiece = lastTile.occupyingPiece;
                                    PieceController lastPieceController = lastPiece.GetComponent<PieceController>();

                                    if (lastPieceController.pieceType == "JEL" && lastPieceController.pieceColor != playerTurn)
                                    {
                                        string result = lastTileIteratedPlus1;
                                        possibleMoves.Add(result);
                                    }
                                }
                            }
                            j++;
                        }
                    }

                    if (part2 - 1 == 1)
                    {
                        string lastTileIteratedMin1 = (char)part1 + (part2 - 1).ToString();
                        {
                            j = 0;
                            while (j < Tiles.Count)
                            {
                                if (Tiles[j].name == lastTileIteratedMin1)
                                {
                                    obstructingTile = Tiles[j];

                                    TileController lastTile = obstructingTile.GetComponent<TileController>();

                                    if (lastTile.isOccupied)
                                    {
                                        GameObject lastPiece = lastTile.occupyingPiece;
                                        PieceController lastPieceController = lastPiece.GetComponent<PieceController>();

                                        if (lastPieceController.pieceType == "JEL" && lastPieceController.pieceColor != playerTurn)
                                        {
                                            string result = lastTileIteratedMin1;
                                            possibleMoves.Add(result);
                                        }
                                    }
                                }
                                j++;
                            }
                        }
                    }
                }
                if (!canAdd) { break; }
                i++;
            }





            i = 0;
            canAdd = true;
            // same column movement --> column stays the same (upward)
            while (i < pieceController.movementLimit)
            {
                int part1 = (int)row + 2 * (i + 1); // army moves only on black squares columnwise
                int part2 = column;
                if (part1 < rowMax)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)(part1 - 1) + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                canAdd = false;
                                break;
                            }
                        }
                        j++;
                    }
                    // find the second obstructing tile
                    string obstructingTile2 = (char)part1 + part2.ToString();
                    j = 0;
                    while (j < Tiles.Count && canAdd)
                    {
                        if (Tiles[j].name == obstructingTile2)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }

                                // occupied by an enemy piece
                            }
                            // not obstructed by any piece, can add now
                            else
                            {
                                if (canAdd)
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                        }
                        j++;
                    }
                    // JEL Obstruction
                    string lastTileIteratedMin1 = (char)(part1 - 1) + (part2).ToString();
                    {
                        j = 0;
                        while (j < Tiles.Count)
                        {
                            if (Tiles[j].name == lastTileIteratedMin1)
                            {
                                obstructingTile = Tiles[j];

                                TileController lastTile = obstructingTile.GetComponent<TileController>();

                                if (lastTile.isOccupied)
                                {
                                    GameObject lastPiece = lastTile.occupyingPiece;
                                    PieceController lastPieceController = lastPiece.GetComponent<PieceController>();

                                    if (lastPieceController.pieceType == "JEL" && lastPieceController.pieceColor != playerTurn)
                                    {
                                        string result = lastTileIteratedMin1;
                                        possibleMoves.Add(result);
                                    }
                                }
                            }
                            j++;
                        }
                    }

                    if (part1 + 1 == (int)('M'))
                    {
                        string lastTileIteratedPlus1 = (char)(part1 + 1) + (part2).ToString();
                        {
                            j = 0;
                            while (j < Tiles.Count)
                            {
                                if (Tiles[j].name == lastTileIteratedPlus1)
                                {
                                    obstructingTile = Tiles[j];

                                    TileController lastTile = obstructingTile.GetComponent<TileController>();

                                    if (lastTile.isOccupied)
                                    {
                                        GameObject lastPiece = lastTile.occupyingPiece;
                                        PieceController lastPieceController = lastPiece.GetComponent<PieceController>();

                                        if (lastPieceController.pieceType == "JEL" && lastPieceController.pieceColor != playerTurn)
                                        {
                                            string result = lastTileIteratedPlus1;
                                            possibleMoves.Add(result);
                                        }
                                    }
                                }
                                j++;
                            }
                        }
                    }
                }
                if (!canAdd) { break; }
                i++;
            }

            i = 0;
            canAdd = true;
            // same column movement: downward
            while (i < pieceController.movementLimit)
            {
                int part1 = (int)row - 2 * (i + 1); // army moves only on black squares rowwise
                int part2 = column;
                if (part1 > rowMin)
                {
                    // find the potentially obstructing tiles
                    GameObject obstructingTile;

                    // find the first obstructing tile
                    string obstructingTile1 = (char)(part1 + 1) + part2.ToString();
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == obstructingTile1)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                canAdd = false;
                                break;
                            }
                        }
                        j++;
                    }
                    // find the second obstructing tile
                    string obstructingTile2 = (char)part1 + part2.ToString();
                    j = 0;
                    while (j < Tiles.Count && canAdd)
                    {
                        if (Tiles[j].name == obstructingTile2)
                        {
                            obstructingTile = Tiles[j];
                            TileController tileController = obstructingTile.GetComponent<TileController>();
                            // once found, check to see if that tile is occupied
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }

                                // occupied by an enemy piece
                            }
                            // not obstructed by any piece, can add now
                            else
                            {
                                if (canAdd)
                                {
                                    string result = (char)part1 + (part2.ToString());
                                    possibleMoves.Add(result);
                                }
                            }
                        }
                        j++;
                    }
                    // JEL Obstruction
                    string lastTileIteratedPlus1 = (char)(part1 + 1) + (part2).ToString();
                    {
                        j = 0;
                        while (j < Tiles.Count)
                        {
                            if (Tiles[j].name == lastTileIteratedPlus1)
                            {
                                obstructingTile = Tiles[j];

                                TileController lastTile = obstructingTile.GetComponent<TileController>();

                                if (lastTile.isOccupied)
                                {
                                    GameObject lastPiece = lastTile.occupyingPiece;
                                    PieceController lastPieceController = lastPiece.GetComponent<PieceController>();

                                    if (lastPieceController.pieceType == "JEL" && lastPieceController.pieceColor != playerTurn)
                                    {
                                        string result = lastTileIteratedPlus1;
                                        possibleMoves.Add(result);
                                    }
                                }
                            }
                            j++;
                        }
                    }

                    if (part1 - 1 == (int)('A'))
                    {
                        string lastTileIteratedMin1 = (char)(part1 - 1) + (part2).ToString();
                        {
                            j = 0;
                            while (j < Tiles.Count)
                            {
                                if (Tiles[j].name == lastTileIteratedMin1)
                                {
                                    obstructingTile = Tiles[j];

                                    TileController lastTile = obstructingTile.GetComponent<TileController>();

                                    if (lastTile.isOccupied)
                                    {
                                        GameObject lastPiece = lastTile.occupyingPiece;
                                        PieceController lastPieceController = lastPiece.GetComponent<PieceController>();

                                        if (lastPieceController.pieceType == "JEL" && lastPieceController.pieceColor != playerTurn)
                                        {
                                            string result = lastTileIteratedMin1;
                                            possibleMoves.Add(result);
                                        }
                                    }
                                }
                                j++;
                            }
                        }
                    }
                }
                if (!canAdd) { break; }
                i++;
            }






            // DIAGONAL MOVEMENT --> changing row and column

            // top right
            i = 0;
            canAdd = true;
            while (i < pieceController.movementLimit && canAdd)
            {
                int part1 = (int)row + (i + 1);
                int part2 = column + (i + 1);
                if ((part1 < rowMax) && (part2 < colMax))
                {
                    string result = (char)part1 + (part2.ToString());

                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == result)
                        {
                            GameObject Tile = Tiles[j];
                            TileController tileController = Tile.GetComponent<TileController>();
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }
                            }
                            else
                            {
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }


                }
                i++;
            }

            // top left
            i = 0;
            canAdd = true;
            while (i < pieceController.movementLimit && canAdd)
            {
                int part1 = (int)row + (i + 1);
                int part2 = column - (i + 1);
                if ((part1 < rowMax) && (part2 < colMax))
                {
                    string result = (char)part1 + (part2.ToString());

                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == result)
                        {
                            GameObject Tile = Tiles[j];
                            TileController tileController = Tile.GetComponent<TileController>();
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }
                            }
                            else
                            {
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }


                }
                i++;
            }

            // bottom right
            i = 0;
            canAdd = true;
            while (i < pieceController.movementLimit && canAdd)
            {
                int part1 = (int)row - (i + 1);
                int part2 = column + (i + 1);
                if ((part1 < rowMax) && (part2 < colMax))
                {
                    string result = (char)part1 + (part2.ToString());

                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == result)
                        {
                            GameObject Tile = Tiles[j];
                            TileController tileController = Tile.GetComponent<TileController>();
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }
                            }
                            else
                            {
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }


                }
                i++;
            }

            // bottom left
            i = 0;
            canAdd = true;
            while (i < pieceController.movementLimit && canAdd)
            {
                int part1 = (int)row - (i + 1);
                int part2 = column - (i + 1);
                if ((part1 < rowMax) && (part2 < colMax))
                {
                    string result = (char)part1 + (part2.ToString());

                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == result)
                        {
                            GameObject Tile = Tiles[j];
                            TileController tileController = Tile.GetComponent<TileController>();
                            if (tileController.isOccupied)
                            {
                                string obstructingPieceType = tileController.occupyingPiece.name;
                                obstructingPieceType = obstructingPieceType.Substring(0, 5);

                                GameObject obstructingPiece = tileController.occupyingPiece;
                                PieceController obstrucingPieceController = obstructingPiece.GetComponent<PieceController>();

                                // occupied by a friendly piece or an SS
                                if (obstructingPieceType == playerTurn || (obstrucingPieceController.pieceType == "SS"))
                                {
                                    // cannot capture a friendly piece
                                    canAdd = false;
                                    break;
                                }
                                // occupied by an enemy piece
                                else
                                {
                                    possibleMoves.Add(result);
                                    canAdd = false; // cannot move past the square the enemy is on
                                    break;
                                }
                            }
                            else
                            {
                                possibleMoves.Add(result);
                            }
                        }
                        j++;
                    }


                }
                i++;
            }

            return possibleMoves;

        }

        return null;


    }
    


    public void DisplayLegalMoves(List<string> legalMoves) 
    {
        if (GameOver)
        { return; }

        int i = 0;
        // iterate through the list of legal moves
        while (i < legalMoves.Count)
        {
            string legalTile = legalMoves[i];

            // pull that move from the list of tiles and set it to be visible
            int j = 0;
            while (j < Tiles.Count)
            {
                if (Tiles[j].name == legalTile)
                {
                    Tiles[j].SetActive(true);

                    // add the tile to the list of visible tiles
                    visibleTilesList.Add(Tiles[j]);
                    
                    // move the tile to the foreground
                    Vector3 tilePosition = Tiles[j].transform.position;
                    Tiles[j].transform.position = new Vector3(tilePosition.x, tilePosition.y, -7.0f);

                    PieceController currentPieceController = currentPiece.GetComponent<PieceController>();
                    TileController currentTileController = Tiles[j].GetComponent<TileController>();

                    // sacrifice
                    if ((currentPieceController.pieceType == "General" && currentTileController.squareColor == "white") || (currentPieceController.pieceType == "Admiral" && currentTileController.squareColor == "black"))
                    {
                        // set the tile color to red
                        Tiles[j].GetComponent<Renderer>().material.color = new Color(10.0f, 0.39f, 0.39f, 10.0f);
                    }

                    else
                    {
                        // set the tile color to green
                        Tiles[j].GetComponent<Renderer>().material.color = new Color(0.39f, 1.0f, 0.39f, 10.0f);
                    }
                }
                j++;
            }
            i++;
        }
    }



    public void ClearLegalMoves()
    {
        // clear the list of visible tiles
        visibleTilesList.Clear();

        int j = 0;
        while (j < Tiles.Count)
        {
            // move the tile to the background
            Vector3 tilePosition = Tiles[j].transform.position;
            Tiles[j].transform.position = new Vector3(tilePosition.x, tilePosition.y, 1.0f);
            // set the tile to inactive
            Tiles[j].SetActive(false);
            j++;
        }
    }



    private bool CheckGameOver()
    {
        if (BlackJELCounter == 1)
        {
            Debug.Log("White wins");
            return true;
        }
        if (WhiteJELCounter == 1)
        {
            Debug.Log("Black wins");
            return true;
        }
        return false;
    }


    // BUG: for some reason, whatever piece the bot moves from is not set to inactive
    public void MovePiece(GameObject newPosition)
    {
        if (GameOver)
        {
            return;
        }

        // guaranteed to be a legal move since tiles are not accessible if they are not legal

        TileController currentTile = currentPosition.GetComponent<TileController>();
        TileController newTile = newPosition.GetComponent<TileController>();
        PieceController pieceController = currentPiece.GetComponent<PieceController>();

        // check if the current move is a capture
        if (newTile.isOccupied)
        {
            PieceController capturedPieceController = newTile.occupyingPiece.GetComponent<PieceController>();

            // check if the current move is a sacrifice --> can only move to opposite color space upon a JEL capture/sacrifice
            if ((pieceController.pieceType == "General" && newTile.squareColor == "white") || (pieceController.pieceType == "Admiral" && newTile.squareColor == "black"))
            {
                // deactivate the captured piece
                newTile.occupyingPiece.SetActive(false);
                Pieces.Remove(newTile.occupyingPiece);

                if (playerTurn == "White")
                {
                    BlackJELCounter -= 1;
                }
                else
                {
                    WhiteJELCounter -= 1;
                }

                // set the old tile to unoccupied
                currentTile.occupyingPiece = null;
                currentTile.isOccupied = false;

                newTile.occupyingPiece = null;
                newTile.isOccupied = false;

                // do not set the new tile to occupied

                // deactivate the sacrificed piece
                currentPiece.SetActive(false);
                Pieces.Remove(currentPiece);

                // clear the legal moves
                ClearLegalMoves();
                currentPiece = null;
                currentPosition = null;

                GameOver = CheckGameOver();

                if (playerTurn == "White")
                {
                    playerTurn = "Black";
                }
                else
                {
                    playerTurn = "White";
                }

                if (IS_BOT_PLAYING)
                {
                    BotMove();
                }

                int tempVal2 = EvaluationFunction(GetBoardState());
                if (tempVal2 > 0) 
                {
                    // white is winning
                    WhiteValueText.text = tempVal2.ToString();
                    BlackValueText.text = "0";
                }
                else 
                {
                    // black is winning
                    WhiteValueText.text = "0";
                    BlackValueText.text = (tempVal2).ToString();
                }

                return;
            }

            // non-sacrifice capture

            // check if captured piece is a JEL

            if (capturedPieceController.pieceType == "JEL")
            {
                if (playerTurn == "White")
                {
                    BlackJELCounter -= 1;
                }
                else
                {
                    WhiteJELCounter -= 1;
                }
            }

            // deactivate the captured piece
            newTile.occupyingPiece.SetActive(false);
            Pieces.Remove(newTile.occupyingPiece);
        }

        // set the old tile to unoccupied
        currentTile.occupyingPiece = null;
        currentTile.isOccupied = false;

        // set the new tile to occupied
        newTile.isOccupied = true;

        // move the piece on the board
        Vector3 newPiecePosition = newPosition.transform.position;
        currentPiece.transform.position = new Vector3(newPiecePosition.x, newPiecePosition.y, -1.3f);


        // set the piece's tile to the new tile
        pieceController.currentPosition = newPosition;
        newTile.occupyingPiece = currentPiece;

        // clear the legal moves
        ClearLegalMoves();
        currentPiece = null;
        currentPosition = null;

        GameOver = CheckGameOver();

        if (playerTurn == "White")
        {
            playerTurn = "Black";
        }
        else
        {
            playerTurn = "White";
        }

        if (IS_BOT_PLAYING)
        {
            BotMove();
        }

        int tempVal = EvaluationFunction(GetBoardState());
        if (tempVal > 0)
        {
            // white is winning
            WhiteValueText.text = tempVal.ToString();
            BlackValueText.text = "0";
        }
        else
        {
            // black is winning
            WhiteValueText.text = "0";
            BlackValueText.text = (tempVal).ToString();
        }
    }





























    public class BoardState
    {
        public string CurrentPlayer {  get; set; }
        public int WhiteJELs { get; set; }
        public int BlackJELs {  get; set; }
        public List<TileState> Tiles { get; set; }
        public List<PieceState> Pieces { get; set; }
    }

    public class TileState
    {
        public string Name { get; set; }
        public GameObject OccupyingPiece { get; set; }
        public bool IsOccupied { get; set; }
        public string SquareColor { get; set; }
    
    }

    public class PieceState
    {
        public string CurrentPosition { get; set; }
        public string Name {  get; set; }
        public string PieceType { get; set; }
        public string PieceColor { get; set; }
        public bool CanJump {  get; set; }
        public bool CanSacrifice { get; set; }
        public int MovementLimit {  get; set; }
    }








    public BoardState GetBoardState()
    {
        BoardState currentState = new BoardState
        {
            CurrentPlayer = playerTurn,
            WhiteJELs = WhiteJELCounter,
            BlackJELs = BlackJELCounter,
            Tiles = new List<TileState>(),
            Pieces = new List<PieceState>()
        };

        foreach (GameObject tile in Tiles)
        { 
            TileController tileController = tile.GetComponent<TileController>();
            TileState tileState = new TileState
            {
                Name = tile.name,
                IsOccupied = tileController.isOccupied,
                OccupyingPiece = tileController.occupyingPiece
            };

            currentState.Tiles.Add(tileState);
        }

        foreach (GameObject piece in Pieces)
        {
            PieceController pieceController = piece.GetComponent<PieceController>();
            PieceState pieceState = new PieceState
            {
                CurrentPosition = pieceController.currentPosition.name,
                Name = pieceController.name,
                PieceType = pieceController.pieceType,
                PieceColor = pieceController.pieceColor,
                CanJump = pieceController.canJump,
                CanSacrifice = pieceController.canSacrifice,
                MovementLimit = pieceController.movementLimit
            };

            currentState.Pieces.Add(pieceState);
        }

        return currentState;
    }







    public BoardState CloneBoardState(BoardState boardState)
    {
        BoardState cloneState = new BoardState
        {
            CurrentPlayer = boardState.CurrentPlayer,
            WhiteJELs = boardState.WhiteJELs,
            BlackJELs = boardState.BlackJELs,
            Tiles = boardState.Tiles,
            Pieces = boardState.Pieces
        };

        foreach (GameObject tile in Tiles)
        {
            TileController tileController = tile.GetComponent<TileController>();
            TileState tileState = new TileState
            {
                Name = tile.name,
                IsOccupied = tileController.isOccupied,
                OccupyingPiece = tileController.occupyingPiece
            };

            cloneState.Tiles.Add(tileState);
        }

        foreach (GameObject piece in Pieces)
        {
            PieceController pieceController = piece.GetComponent<PieceController>();
            PieceState pieceState = new PieceState
            {
                CurrentPosition = pieceController.currentPosition.name,
                Name = pieceController.name,
                PieceType = pieceController.pieceType,
                PieceColor = pieceController.pieceColor,
                CanJump = pieceController.canJump,
                CanSacrifice = pieceController.canSacrifice,
                MovementLimit = pieceController.movementLimit
            };

            cloneState.Pieces.Add(pieceState);
        }

        return cloneState;
    }










    // generate a new boardState after applying a move to a clone of the board's current state
    BoardState SimulateMove(BoardState currentState, PieceController selectedPiece, TileController targetTile)
    {

        if (GameOver)
        {
            return currentState;
        }

        BoardState cloneState = CloneBoardState(currentState);

        TileState currentTileState = cloneState.Tiles.Find(t => t.Name == selectedPiece.currentPosition.name);
        TileState targetTileState = cloneState.Tiles.Find(t => t.Name == targetTile.name);
        PieceState currentPieceState = cloneState.Pieces.Find(p => p.Name == selectedPiece.name);

        if (targetTileState.IsOccupied)
        {
            PieceState occupyingPieceState = cloneState.Pieces.Find(p => p.Name == targetTileState.OccupyingPiece.name);
            if (occupyingPieceState != null)
            {
                cloneState.Pieces.Remove(occupyingPieceState);

                if (occupyingPieceState.PieceType == "JEL")
                {
                    if (playerTurn == "White")
                        cloneState.BlackJELs -= 1;
                    else
                        cloneState.WhiteJELs -= 1;
                }
            }
        }

        currentTileState.OccupyingPiece = null;
        currentTileState.IsOccupied = false;

        targetTileState.OccupyingPiece = selectedPiece.gameObject;
        targetTileState.IsOccupied = true;

        if (currentPieceState != null)
        {
            currentPieceState.CurrentPosition = targetTileState.Name;
        }

        GameOver = CheckGameOver();

        return cloneState;
    }











    // function to assign a value to a potential board state
    // white is maximizing player
    public int EvaluationFunction(BoardState boardState)
    {
        int totalValue = 0;

        foreach (PieceState pieceState in boardState.Pieces)
        { 
            if (pieceState.PieceColor == "White")
            {
                if (pieceState.PieceType == "Army")
                {
                    totalValue += ARMYVALUE;
                }
                if (pieceState.PieceType == "Navy")
                {
                    totalValue += NAVYVALUE;
                }
                if (pieceState.PieceType == "AirForce")
                {
                    totalValue += AIRFORCEVALUE;
                }
                if (pieceState.PieceType == "Marines")
                {
                    totalValue += MARINESVALUE;
                }
                if (pieceState.PieceType == "General")
                {
                    totalValue += GENERALVALUE;
                }
                if (pieceState.PieceType == "Admiral")
                {
                    totalValue += ADMIRALVALUE;
                }
                if (pieceState.PieceType == "SS")
                {
                    totalValue += SSVALUE;
                }
                if (pieceState.PieceType == "JEL")
                {
                    totalValue += JELVALUE;
                }
            }
            if (pieceState.PieceColor == "Black")
            {
                if (pieceState.PieceType == "Army")
                {
                    totalValue -= ARMYVALUE;
                }
                if (pieceState.PieceType == "Navy")
                {
                    totalValue -= NAVYVALUE;
                }
                if (pieceState.PieceType == "AirForce")
                {
                    totalValue -= AIRFORCEVALUE;
                }
                if (pieceState.PieceType == "Marines")
                {
                    totalValue -= MARINESVALUE;
                }
                if (pieceState.PieceType == "General")
                {
                    totalValue -= GENERALVALUE;
                }
                if (pieceState.PieceType == "Admiral")
                {
                    totalValue -= ADMIRALVALUE;
                }
                if (pieceState.PieceType == "SS")
                {
                    totalValue -= SSVALUE;
                }
                if (pieceState.PieceType == "JEL")
                {
                    totalValue -= JELVALUE;
                }
            }
        }

        return totalValue;
    }









    // returns the best piece/move combination
    (string piece, string move, int evalValue) Minimax_FindBestMove(string mm_playerTurn, int depth, BoardState potentialState)
    {
        int evalValue = 0;

        GameOver = CheckGameOver();
        if (depth == 0 || GameOver)
        {
            // assign a value to the board state
            evalValue = EvaluationFunction(potentialState);
            return (null, null, evalValue);
        }

        int bestValue;
        if (mm_playerTurn == "White")
        {
            bestValue = int.MinValue;
        }
        else
        {
            bestValue = int.MaxValue;
        }
        string bestPiece = null;
        string bestMove = null;

        // check the legal moves for each piece
        foreach (GameObject piece in Pieces)
        {

            PieceController pieceController = piece.GetComponent<PieceController>();
            GameObject currentPosition1 = pieceController.currentPosition;
            string pieceType = pieceController.pieceType;
            string pieceColor = pieceController.pieceColor;

            if (pieceColor == mm_playerTurn)
            {
                foreach (string move in GetLegalMoves(piece, currentPosition1, pieceType))
                {
                    TileController tileController = null;
                    int j = 0;
                    while (j < Tiles.Count)
                    {
                        if (Tiles[j].name == move)
                        {
                            tileController = Tiles[j].GetComponent<TileController>();
                        }
                        j++;
                    }

                    // clone the current board state
                    BoardState currentState = CloneBoardState(GetBoardState());
                    // simulate a potential move and store the resulting board state
                    BoardState potentialBoardState = SimulateMove(currentState, pieceController, tileController);

                    int childValue;
                    // recursively call minimax
                    if (mm_playerTurn == "White")
                    {
                        (_, _, childValue) = Minimax_FindBestMove("Black", depth - 1, potentialBoardState);
                    }
                    else
                    {
                        (_, _, childValue) = Minimax_FindBestMove("White", depth - 1, potentialBoardState);
                    }

                    // check if that value has a greater absolute value than the highest state found previously

                    // minimizing
                    if (mm_playerTurn == "Black")
                    {
                        if (childValue < bestValue)
                        { 
                            bestValue = childValue;
                            bestPiece = piece.name;
                            bestMove = move;
                        }
                    }
                    // maximizing
                    else if (mm_playerTurn == "White")
                    {
                        if (childValue > bestValue)
                        {
                            bestValue = childValue;
                            bestPiece = piece.name;
                            bestMove = move;
                        }
                    }


                }
            }
        }

        return (bestPiece, bestMove, evalValue);
    }










    public IEnumerator WaitAndBotMove(float time, GameObject bestMoveObject)
    {
        yield return new WaitForSeconds(time);

        MovePiece(bestMoveObject);
    }






    // performs the best move found by the minimax search
    void BotMove() 
    {
        if (playerTurn != botColor)
        {
            return;
        }

        (string bestPiece, string bestMove, int evalValue) = Minimax_FindBestMove(playerTurn, MINIMAX_SEARCH_DEPTH, GetBoardState());
        GameObject bestMoveObject = Tiles[0];
        int j = 0;
        while (j < Tiles.Count) 
        {
            if (Tiles[j].name == bestMove)
            {
                bestMoveObject = Tiles[j];
            }
            j++;
        }
        j = 0;
        GameObject bestPieceObject = Pieces[0];
        while (j < Pieces.Count)
        {
            if (Pieces[j].name == bestPiece)
            {
                bestPieceObject = Pieces[j];
            }
            j++;
        }

        // set the best piece to move to the current piece
        currentPiece = bestPieceObject;
        PieceController pieceController = currentPiece.GetComponent<PieceController>();
        currentPosition = pieceController.currentPosition;

        // wait for 2 seconds and move the bot's piece
        StartCoroutine(WaitAndBotMove(2.0f, bestMoveObject));
    }




















    void Start()
    {
        playerTurn = "White";
        botColor = "Black";

        Tiles = new List<GameObject> { A1, A2, A3, A4, A5, A6, A7, A8, A9, A10, A11, A12, A13, B1, B2, B3, B4, B5, B6, B7, B8, B9, B10, B11, B12, B13, C1, C2, C3, C4, C5, C6, C7, C8, C9, C10, C11, C12, C13, D1, D2, D3, D4, D5, D6, D7, D8, D9, D10, D11, D12, D13, E1, E2, E3, E4, E5, E6, E7, E8, E9, E10, E11, E12, E13, F1, F2, F3, F4, F5, F6, F7, F8, F9, F10, F11, F12, F13, G1, G2, G3, G4, G5, G6, G7, G8, G9, G10, G11, G12, G13, H1, H2, H3, H4, H5, H6, H7, H8, H9, H10, H11, H12, H13, I1, I2, I3, I4, I5, I6, I7, I8, I9, I10, I11, I12, I13, J1, J2, J3, J4, J5, J6, J7, J8, J9, J10, J11, J12, J13, K1, K2, K3, K4, K5, K6, K7, K8, K9, K10, K11, K12, K13, L1, L2, L3, L4, L5, L6, L7, L8, L9, L10, L11, L12, L13, M1, M2, M3, M4, M5, M6, M7, M8, M9, M10, M11, M12, M13 };
        startingTiles = new List<GameObject> { A1, A2, A3, A4, A5, A6, A7, A8, A9, A10, A11, A12, A13, B1, B2, B3, B4, B5, B6, B7, B8, B9, B10, B11, B12, B13, L1, L2, L3, L4, L5, L6, L7, L8, L9, L10, L11, L12, L13, M1, M2, M3, M4, M5, M6, M7, M8, M9, M10, M11, M12, M13 };
        Pieces = new List<GameObject> {WhiteJEL1, WhiteAirForce4, WhiteAdmiral, WhiteSS2, WhiteAirForce6, WhiteAirForce3, WhiteJEL2, WhiteAirForce5, WhiteAirForce2, WhiteGeneral, WhiteSS1, WhiteAirForce1, WhiteJEL3, WhiteArmy1, WhiteNavy4, WhiteArmy3, WhiteNavy2, WhiteMarine3, WhiteMarine4, WhiteMarine1, WhiteMarine5, WhiteMarine2, WhiteNavy3, WhiteArmy2, WhiteNavy1, WhiteArmy4, BlackArmy4, BlackNavy4, BlackArmy3, BlackNavy2, BlackMarine3, BlackMarine2, BlackMarine5, BlackMarine1, BlackMarine4, BlackNavy1, BlackArmy2, BlackNavy3, BlackArmy1, BlackJEL3, BlackAirForce5, BlackAdmiral, BlackSS2, BlackAirForce1, BlackAirForce2, BlackJEL2, BlackAirForce4, BlackAirForce6, BlackGeneral, BlackSS1, BlackAirForce3, BlackJEL1};
        int i = 0;
        while (i < startingTiles.Count)
        {
            TileController tileController = startingTiles[i].GetComponent<TileController>();
            if (tileController != null)
            {
                tileController.isOccupied = true;
            }

            PieceController pieceController = Pieces[i].GetComponent<PieceController>();
            if (pieceController != null)
            {
                pieceController.currentPosition = startingTiles[i];
                tileController.occupyingPiece = Pieces[i];
            }
            i++;

        }
        if (BlackValueText == null)
        {
            BlackValueText = GameObject.Find("BlackText").GetComponent<TMP_Text>();
        }

        if (WhiteValueText == null)
        {
            WhiteValueText = GameObject.Find("WhiteText").GetComponent<TMP_Text>();
        }
        BlackValueText.text = "0";
        WhiteValueText.text = "0";

    }

}
