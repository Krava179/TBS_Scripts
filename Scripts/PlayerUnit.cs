using UnityEngine;

public class PlayerUnit : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private int maxMoveDistance = 2;

    public Vector2Int GridPos { get; private set; }

    private GridManager grid;
    private Animator anim;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    public void Init(GridManager gridManager, Vector2Int startPos)
    {
        grid = gridManager;
        SetPosition(startPos);
    }

    public bool CanMoveTo(Vector2Int target)
    {
        return Manhattan(GridPos, target) <= maxMoveDistance;
    }

    public bool CanAttack(Vector2Int target)
    {
        return Manhattan(GridPos, target) <= 1;
    }

    public void MoveTo(Vector2Int target)
    {
        anim?.SetBool("isMoving", true);
        SetPosition(target);
        anim?.SetBool("isMoving", false);
    }

    private void SetPosition(Vector2Int pos)
    {
        GridPos = pos;
        transform.position = new Vector3(pos.x, pos.y, 0f);
    }

    private static int Manhattan(Vector2Int a, Vector2Int b)
    {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }
}
