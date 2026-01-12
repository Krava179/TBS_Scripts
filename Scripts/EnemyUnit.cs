using System.Collections.Generic;
using UnityEngine;

public class EnemyUnit : MonoBehaviour
{
    [SerializeField] private int maxMoveDistance = 2;
    [SerializeField] private int attackRange = 1;

    [SerializeField] private float wGetCloser = 4f;
    [SerializeField] private float wEnableAttack = 25f;
    [SerializeField] private float wKeepDistanceLowHp = 10f;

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

    // Enemy turn: attack if in range, otherwise choose best move
    public void TakeTurn(PlayerUnit player)
    {
        if (player == null || grid == null) return;

        int distToPlayer = Manhattan(GridPos, player.GridPos);

        // Attack if possible
        if (distToPlayer <= attackRange)
        {
            anim?.SetTrigger("Attack");
            player.GetComponent<Health>()?.TakeDamage(1);
            return;
        }

        // evaluate all move options in radius
        Vector2Int bestMove = GridPos;
        float bestScore = float.NegativeInfinity;

        int currentDist = distToPlayer;

        var enemyHp = GetComponent<Health>();
        bool lowHp = enemyHp != null && enemyHp.HP <= 1;

        foreach (var pos in GetMoveOptions())
        {
            if (!grid.CanStandOn(pos)) continue;

            int newDist = Manhattan(pos, player.GridPos);
            float score = 0f;

            // Prefer positions that reduce distance
            score += (currentDist - newDist) * wGetCloser;

            // Big bonus if position enables attack next (dist <= attackRange)
            if (newDist <= attackRange) score += wEnableAttack;

            // If low HP avoid getting too close (dist==1), prefer dist==2
            if (lowHp)
            {
                if (newDist == 1) score -= wKeepDistanceLowHp;
                if (newDist == 2) score += wKeepDistanceLowHp * 0.5f;
            }

            score += Random.Range(0f, 0.05f);

            if (score > bestScore)
            {
                bestScore = score;
                bestMove = pos;
            }
        }

        if (bestMove != GridPos)
        {
            MoveTo(bestMove);
            Debug.Log($"Enemy moved to {bestMove} (score={bestScore:0.00})");
        }
        else
        {
            Debug.Log("Enemy can't move (blocked or no valid option).");
        }
    }

    private void MoveTo(Vector2Int target)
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

    // All positions with Manhattan distance <= maxMoveDistance excluding current
    private IEnumerable<Vector2Int> GetMoveOptions()
    {
        for (int dx = -maxMoveDistance; dx <= maxMoveDistance; dx++)
        {
            for (int dy = -maxMoveDistance; dy <= maxMoveDistance; dy++)
            {
                int dist = Mathf.Abs(dx) + Mathf.Abs(dy);
                if (dist == 0 || dist > maxMoveDistance) continue;

                yield return GridPos + new Vector2Int(dx, dy);
            }
        }
    }
}
