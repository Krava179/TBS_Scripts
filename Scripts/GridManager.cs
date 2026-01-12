using UnityEngine;

public class GridManager : MonoBehaviour
{
    // Grid
    [SerializeField] private int _width = 10;
    [SerializeField] private int _height = 10;
    [SerializeField] private Tile _tilePrefab;

    // Camera
    [SerializeField] private Transform _cam;

    // Units
    [SerializeField] private PlayerUnit _playerPrefab;
    [SerializeField] private EnemyUnit _enemyPrefab;

    // Zone shrinking
    [SerializeField] private int shrinkEveryRounds = 5;
    [SerializeField] private int shrinkDamage = 1;

    private Tile[,] _tiles;
    private PlayerUnit _player;
    private EnemyUnit _enemy;

    // Safe zone bounds
    private int safeMinX, safeMaxX, safeMinY, safeMaxY;

    // UI helpers
    public Health PlayerHealth => _player != null ? _player.GetComponent<Health>() : null;
    public Health EnemyHealth => _enemy != null ? _enemy.GetComponent<Health>() : null;
    public string LastResultText { get; private set; } = "";

    private void Start()
    {
        GenerateGrid();
    }

    private void GenerateGrid()
    {
        _tiles = new Tile[_width, _height];

        for (int x = 0; x < _width; x++)
        {
            for (int y = 0; y < _height; y++)
            {
                var tile = Instantiate(_tilePrefab, new Vector3(x, y, 0f), Quaternion.identity);
                tile.name = $"Tile {x} {y}";

                bool isOffset = (x + y) % 2 == 1;
                tile.Init(isOffset, new Vector2Int(x, y), this, walkable: true);

                _tiles[x, y] = tile;
            }
        }

        CenterCamera();
        SpawnUnits();
        InitSafeZone();
    }

    private void CenterCamera()
    {
        if (_cam == null) return;

        _cam.position = new Vector3(
            _width / 2f - 0.5f,
            _height / 2f - 0.5f,
            -10f
        );
    }

    private void SpawnUnits()
    {
        _player = Instantiate(_playerPrefab);
        _player.Init(this, new Vector2Int(0, 0));

        _enemy = Instantiate(_enemyPrefab);
        _enemy.Init(this, new Vector2Int(_width - 1, _height - 1));
    }

    private void InitSafeZone()
    {
        safeMinX = 0;
        safeMinY = 0;
        safeMaxX = _width - 1;
        safeMaxY = _height - 1;
    }

    public Tile GetTile(Vector2Int pos)
    {
        if (pos.x < 0 || pos.x >= _width) return null;
        if (pos.y < 0 || pos.y >= _height) return null;
        return _tiles[pos.x, pos.y];
    }

    public bool IsOccupied(Vector2Int pos)
    {
        if (_player != null && _player.GridPos == pos) return true;
        if (_enemy != null && _enemy.GridPos == pos) return true;
        return false;
    }

    public bool CanStandOn(Vector2Int pos)
    {
        var t = GetTile(pos);
        if (t == null || !t.Walkable) return false;
        if (IsOccupied(pos)) return false;
        return true;
    }

    public void OnTileClicked(Tile tile)
    {
        if (tile == null) return;
        if (TurnManager.Instance == null) return;
        if (TurnManager.Instance.State == GameState.GameOver) return;
        if (_player == null || _enemy == null) return;
        if (!TurnManager.Instance.IsPlayerTurn()) return;

        // if clicked on tile with enemy - attack
        if (tile.GridPos == _enemy.GridPos)
        {
            TryPlayerAttack();
            return;
        }

        // if tile is walkable - move
        TryPlayerMove(tile);
    }

    private void TryPlayerAttack()
    {
        if (!_player.CanAttack(_enemy.GridPos))
        {
            Debug.Log("BLOCKED: enemy too far to attack");
            return;
        }

        _player.GetComponent<Animator>()?.SetTrigger("Attack");
        _enemy.GetComponent<Health>()?.TakeDamage(1);

        if (EnemyHealth != null && EnemyHealth.IsDead)
        {
            LastResultText = "YOU WIN!\nEnemy defeated.";
            TurnManager.Instance.SetGameOver();
            return;
        }

        TurnManager.Instance.EndTurn();
        RunEnemyTurn();
    }

    private void TryPlayerMove(Tile tile)
    {
        if (!tile.Walkable) return;
        if (!_player.CanMoveTo(tile.GridPos))
        {
            Debug.Log("BLOCKED: too far (max 2 tiles)");
            return;
        }

        _player.MoveTo(tile.GridPos);

        TurnManager.Instance.EndTurn();
        RunEnemyTurn();
    }

    private void RunEnemyTurn()
    {
        if (TurnManager.Instance.State == GameState.GameOver) return;
        if (_enemy == null) return;

        var enemyHp = EnemyHealth;
        if (enemyHp == null || enemyHp.IsDead) return;

        _enemy.TakeTurn(_player);

        // Switch back to player turn
        TurnManager.Instance.EndTurn();

        // Round finished after both players took turns
        TurnManager.Instance.OnRoundFinished();

        // If timeout decide result by HP
        if (TurnManager.Instance.State == GameState.GameOver)
        {
            ResolveTimeoutResult();
            return;
        }

        // Shrink zone each N rounds
        if (TurnManager.Instance.RoundCount % shrinkEveryRounds == 0)
        {
            ShrinkZone();
        }
    }

    private void ResolveTimeoutResult()
    {
        int pHp = PlayerHealth != null ? PlayerHealth.HP : 0;
        int eHp = EnemyHealth != null ? EnemyHealth.HP : 0;

        if (pHp > eHp) LastResultText = "YOU WIN!\nTime is up (You have higher HP).";
        else if (pHp < eHp) LastResultText = "YOU LOSE!\nTime is up (You have lower HP).";
        else LastResultText = "DRAW!\nTime is up (Both Players have equal HP).";
    }

    public void SetLose()
    {
        LastResultText = "YOU LOSE!\nPlayer defeated.";
    }

    public void SetDraw()
    {
        LastResultText = "DRAW!\nMax rounds reached";
    }

    private bool IsInsideSafeZone(Vector2Int p)
    {
        return p.x >= safeMinX && p.x <= safeMaxX &&
               p.y >= safeMinY && p.y <= safeMaxY;
    }

    private void ShrinkZone()
    {
        // No more shrinking possible
        if (safeMinX >= safeMaxX || safeMinY >= safeMaxY) return;

        safeMinX++; safeMinY++;
        safeMaxX--; safeMaxY--;

        // Update tiles visuals and walkability
        for (int x = 0; x < _width; x++)
        {
            for (int y = 0; y < _height; y++)
            {
                var pos = new Vector2Int(x, y);
                var tile = GetTile(pos);
                if (tile == null) continue;

                bool inside = IsInsideSafeZone(pos);
                tile.SetWalkable(inside);
                tile.SetDangerVisual(!inside);
            }
        }

        ApplyZoneDamageIfNeeded();
    }

    private void ApplyZoneDamageIfNeeded()
    {
        if (_player != null && !IsInsideSafeZone(_player.GridPos))
            PlayerHealth?.TakeDamage(shrinkDamage);

        if (_enemy != null && !IsInsideSafeZone(_enemy.GridPos))
            EnemyHealth?.TakeDamage(shrinkDamage);
    }

}
