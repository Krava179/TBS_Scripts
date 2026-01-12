using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int maxHp = 3;

    public int HP { get; private set; }
    public bool IsDead => HP <= 0;

    private Animator anim;
    private GridManager grid; 

    private void Awake()
    {
        HP = maxHp;
        anim = GetComponent<Animator>();
        grid = FindObjectOfType<GridManager>();
    }

    public void TakeDamage(int dmg)
    {
        if (IsDead) return;

        HP -= dmg;
        Debug.Log($"{name} HP = {HP}");

        if (HP <= 0) Die();
    }

    private void Die()
    {
        Debug.Log($"{name} died");

        anim?.SetTrigger("Die");

        // If player died game over + lose text
        if (GetComponent<PlayerUnit>() != null)
        {
            TurnManager.Instance?.SetGameOver();
            grid?.SetLose();
            Destroy(gameObject, 1.2f);
            return;
        }

        // If enemy died destroy after animation
        if (GetComponent<EnemyUnit>() != null)
        {
            Destroy(gameObject, 1.2f);
        }
    }
}
