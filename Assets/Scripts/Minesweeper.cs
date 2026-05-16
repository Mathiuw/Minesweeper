using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using Enumerable = System.Linq.Enumerable;

[RequireComponent(typeof(Tilemap))]
public class Minesweeper : MonoBehaviour
{
    private const int CellRows = 30;
    private const int CellColumns = 16;
    private const int MineCount = 99;
    
    private Tilemap _tilemap;
    private Camera _camera;
    
    // -1 = Empty, 0 = Bomb
    private readonly int[,] _cells = new int[CellRows, CellColumns];
    
    // Tile Bases
    public TileBase hiddenTileBase;
    public TileBase bombTileBase;
    public TileBase flagTileBase;
    public TileBase[] numbersTileBase;
    
    private void Awake()
    {
        _tilemap =  GetComponent<Tilemap>();
    }

    private void Start()
    {
        _camera = Camera.main;
        SetupBoard();
    }

    private void Update()
    {
        Vector3Int cellCoords = _tilemap.WorldToCell(_camera.ScreenToWorldPoint(Mouse.current.position.ReadValue()));
        // print(cellCoords);

        Vector2Int index = CellCoordsToIndex(cellCoords);
        
        if (index.x < 0 || index.y < 0 ||  index.x >= _cells.GetLength(0) || index.y >= _cells.GetLength(1))
        {
            // Debug.LogWarning("Mouse out of bounds");
            return;
        }
        
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            bool containsBomb = Enumerable.Any(Enumerable.Cast<int>(_cells), cell => cell == 0);
            
            
            if (!containsBomb)
            {
                SetupMines();
                _cells[index.x, index.y] = -1;
            }
        
            RevealCell(cellCoords);
        }

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            TileBase tileBase = _tilemap.GetTile(cellCoords);
            
            if (tileBase == flagTileBase)
            {
                _tilemap.SetTile(cellCoords, hiddenTileBase);
            }
            else if (tileBase == hiddenTileBase)
            {
                _tilemap.SetTile(cellCoords, flagTileBase);
            }
        }
    }

    private void SetupBoard()
    {
        // Setup Tileset
        for (int y = -CellColumns/2; y < CellColumns/2; y++)
        {
            for (int x = -CellRows/2; x < CellRows/2; x++)
            {
                _tilemap.SetTile(new Vector3Int(x, y, 0), hiddenTileBase);
            }
        }
        
        // Setup Cell Values
        for (int x = 0; x < CellRows; x++)
        {
            for (int y = 0; y < CellColumns; y++)
            {
                _cells[x, y] = -1;
            }
        }

        // PrintCells();
    }

    private void SetupMines()
    {
        for (int i = 0; i < MineCount; i++)
        {
            while (true)
            {
                int indexX = Random.Range(0, _cells.GetLength(0));
                int indexY = Random.Range(0, _cells.GetLength(1));
                
                if (_cells[indexX, indexY] == 0) continue;
                
                _cells[indexX, indexY] = 0;
                break;
            }
        }

        PrintCells();
    }

    private void PrintCells()
    {
        string cellsString = "";
        foreach (int cell in _cells)
        {
            cellsString += $" {cell}";
        }
        print(cellsString);
    }

    private static Vector2Int CellCoordsToIndex(Vector3Int cellCoords)
    {
        return new Vector2Int(cellCoords.x + CellRows/2, cellCoords.y + CellColumns/2);
    }
    
    private void RevealCell(Vector3Int cellCoords)
    {
        if (_tilemap.GetTile(cellCoords) != hiddenTileBase) return;

        if (!CheckForBomb(cellCoords))
        {
            CheckForBombsAround(cellCoords);
        }
        else
        {
            _tilemap.SetTile(cellCoords, bombTileBase);
            GameOver();
        }
    }

    private static void GameOver()
    {
        print("Game Over");
    }

    private bool CheckForBomb(Vector3Int cellCoords)
    {
        Vector2Int index = CellCoordsToIndex(cellCoords);

        switch (_cells[index.x, index.y])
        {
            case -1:
                return false;
            case 0:
                return true;
            default:
                Debug.LogError("cell number not valid");
                return false;
        }
    }
    
    private bool CheckForBomb(Vector2Int index)
    {
        switch (_cells[index.x, index.y])
        {
            case -1:
                return false;
            case 0:
                return true;
            default:
                Debug.LogError("cell number not valid");
                return false;
        }
    }
    
    private void CheckForBombsAround(Vector3Int cellCoords)
    {
        if (_tilemap.GetTile(cellCoords) != hiddenTileBase) return;

        int bombCount = 0;
        List<Vector3Int> emptyCoords = new();
        Vector2Int index = CellCoordsToIndex(cellCoords);
        
        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                Vector2Int aroundIndex = new Vector2Int(index.x + x, index.y + y);
                // aroundIndex.Clamp(Vector2Int.zero, new Vector2Int(_cells.GetLength(0), _cells.GetLength(1)));
                
                if (aroundIndex.x >= _cells.GetLength(0) || aroundIndex.y >= _cells.GetLength(1)) continue;
                if (aroundIndex.x < 0 || aroundIndex.y < 0) continue;
                if (x == 0 && y == 0) continue;
                if (aroundIndex == index) continue;
                if (aroundIndex == Vector2Int.zero) continue;
                
                // print($"around index: {aroundIndex}, for indexes: {x}, {y}");
                
                if (CheckForBomb(aroundIndex))
                {
                    bombCount++;
                }
                else
                {
                    emptyCoords.Add(new Vector3Int(cellCoords.x + x, cellCoords.y + y, 0));
                }
            }
        }
        
        // Set the tile according to the number of bombs around
        _tilemap.SetTile(cellCoords, numbersTileBase[bombCount]);
        print($"Tile: {cellCoords} of Index: {index}, has {bombCount} bombs around");

        if (bombCount != 0) return;
        
        foreach (Vector3Int emptyCoord in emptyCoords)
        {
            CheckForBombsAround(emptyCoord);
        }
    }
}
