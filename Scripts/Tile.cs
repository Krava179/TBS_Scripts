using UnityEngine;

public class Tile : MonoBehaviour
{
    [SerializeField] private Color _baseColor;
    [SerializeField] private Color _offsetColor;
    [SerializeField] private SpriteRenderer _renderer;
    [SerializeField] private GameObject _highlight;

    public Vector2Int GridPos { get; private set; }
    public bool Walkable { get; private set; } = true;

    private GridManager _grid;
    private bool _isOffset;

    public void Init(bool isOffset, Vector2Int gridPos, GridManager grid, bool walkable = true)
    {
        _isOffset = isOffset;
        _grid = grid;

        GridPos = gridPos;
        Walkable = walkable;

        ApplyBaseColor();
        if (_highlight != null) _highlight.SetActive(false);
    }

    private void OnMouseEnter()
    {
        if (_highlight != null) _highlight.SetActive(true);
    }

    private void OnMouseExit()
    {
        if (_highlight != null) _highlight.SetActive(false);
    }

    private void OnMouseDown()
    {
        if (_grid == null) return;
        _grid.OnTileClicked(this);
    }

    public void SetWalkable(bool value)
    {
        Walkable = value;
    }

    public void SetDangerVisual(bool danger)
    {
        if (_renderer == null) return;

        if (danger) _renderer.color = Color.gray;
        else ApplyBaseColor();
    }

    private void ApplyBaseColor()
    {
        if (_renderer == null) return;

        if (!Walkable)
            _renderer.color = Color.gray;
        else
            _renderer.color = _isOffset ? _offsetColor : _baseColor;
    }
}
