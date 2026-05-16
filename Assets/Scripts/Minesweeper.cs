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
    
    // -1 = Empty, 0 = Bomb, 1-8 = number cell
    private readonly int[,] _cells = new int[CellRows, CellColumns];
    
    // Tile Bases
    public TileBase hiddenTileBase;
    public TileBase revealedTileBase;
    public TileBase bombTileBase;
    public TileBase flagTileBase;
    public TileBase[] numbersTileBase;
    
    private void Awake()
    {
        _tilemap =  GetComponent<Tilemap>();
        _camera = Camera.main;
    }

    private void Start()
    {
        SetupBoard();
    }

    private void Update()
    {
        Vector3Int cellCoords = _tilemap.WorldToCell(_camera.ScreenToWorldPoint(Mouse.current.position.ReadValue()));
        // print(cellCoords);
        
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            bool containsBomb = Enumerable.Any(Enumerable.Cast<int>(_cells), cell => cell == 0);
            Vector2Int index = CellCoordsToIndex(cellCoords);
            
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

        PrintCells();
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

    private Vector2Int CellCoordsToIndex(Vector3Int cellCoords)
    {
        return new Vector2Int(cellCoords.x + CellRows/2, cellCoords.y + CellColumns/2);
    }
    
    private void RevealCell(Vector3Int cellCoords)
    {
        if(_tilemap.GetTile(cellCoords) == flagTileBase) return;
        
        Vector2Int index = CellCoordsToIndex(cellCoords);
        print(index);
        
        switch (_cells[index.x, index.y])
        {
            case -1:
                _tilemap.SetTile(cellCoords, revealedTileBase);
                CheckForBombsAround(cellCoords);
                break;
            case  0:
                _tilemap.SetTile(cellCoords, bombTileBase);
                GameOver();
                break;
        }
    }

    private void GameOver()
    {
        print("Game Over");
    }

    private int CheckForBombsAround(Vector3Int cellCoords)
    {
        if (_tilemap.GetTile(cellCoords) != hiddenTileBase)
        {
            
        }

        
        
        int bombCount = 0;
        
        for (int x = -1; x < 1; x++)
        {
            for (int y = -1; y < 1; y++)
            {
                if (x == 0 && y == 0) continue;
                
                Vector2Int index = CellCoordsToIndex(cellCoords);
                
                index.x += x;
                index.y += y;

                index.x = Mathf.Clamp(index.x, 0, _cells.GetLength(0));
                index.y = Mathf.Clamp(index.y, 0, _cells.GetLength(1));
                
                switch (_cells[index.x, index.y])
                {
                    case -1:
                        CheckForBombsAround(new Vector3Int(index.x, index.y, 0));
                        break;
                    case 0:
                        bombCount++;
                        break;
                }
            }
        }

        return bombCount;
    }
}
