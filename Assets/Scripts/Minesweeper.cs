using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Tilemap))]
public class Minesweeper : MonoBehaviour
{
    private const int CellRows = 30;
    private const int CellColumns = 16;
    private const int MineCount = 99;
    
    private Tilemap _tilemap;
    private Camera _camera;
    
    // -1 = Empty, 0 = Bomb, 1-8 = number cell
    private List<int> _cells = new List<int>();
    
    // Tile Bases
    public TileBase hiddenTileBase;
    public TileBase revealedTileBase;
    public TileBase bombTileBase;
    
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
        if (!Mouse.current.leftButton.wasPressedThisFrame) return;
        
        Vector3Int cellCoords = _tilemap.WorldToCell(_camera.ScreenToWorldPoint(Mouse.current.position.ReadValue()));
        // print(cellCoords);
        if (_cells.Contains(0))
        {
            RevealCell(cellCoords);
        }
        else
        {
            SetupMines();
        }
    }

    private void SetupBoard()
    {
        for (int y = -CellColumns/2; y < CellColumns/2; y++)
        {
            for (int x = -CellRows/2; x < CellRows/2; x++)
            {
                _tilemap.SetTile(new Vector3Int(x, y, 0), hiddenTileBase);
                _cells.Add(-1);
            }
        }
    }

    private void SetupMines()
    {
        for (int i = 0; i < MineCount; i++)
        {
            while (true)
            {
                int index = Random.Range(0, _cells.Count);

                if (_cells[index] == 0) continue;
                
                _cells[index] = 0;
                break;
            }
        }
    }
    
    private void RevealCell(Vector3Int cellCoords)
    {
        _tilemap.SetTile(cellCoords, revealedTileBase);
    }
}
