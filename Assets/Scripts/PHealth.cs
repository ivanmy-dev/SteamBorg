using System.Collections;
using UnityEngine;

public class PHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private float respawnDelay = 3f;
    [SerializeField] private Transform respawnPoint;
    [SerializeField] private LayerMask obstacleLayer;

    [SerializeField]private int currentHealth;
    private PlayerManager playerManager;
    private Animator animator;
    private Rigidbody2D rb;

    private void Awake()
    {
        currentHealth = maxHealth;
        playerManager = GetComponent<PlayerManager>();
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    public void TakeDamage(int damage)
    {
        if (playerManager.IsInvulnerable || currentHealth <= 0)
            return;

        currentHealth -= damage;

        if (currentHealth > 0)
        {
            animator.SetTrigger("Hurt");
            playerManager.SetState(PlayerState.Hurt);
        }
        else
        {
            Die();
        }
    }

    private void Die()
    {
        currentHealth = 0;
        animator.SetBool("IsDead", true);
        playerManager.SetState(PlayerState.Dead);

        StartCoroutine(RespawnAfterDelay());
    }

    private IEnumerator RespawnAfterDelay()
    {
        yield return new WaitForSeconds(respawnDelay);
        Revive();
    }

    private void Revive()
    {
        currentHealth = maxHealth;

        if (respawnPoint != null)
        {
            transform.position = respawnPoint.position;
        }

        playerManager.ForceState(PlayerState.Idle);
        rb.linearVelocity = Vector2.zero;
        animator.SetBool("IsDead", false);
        animator.Play("Idle");
    }

    public void OnHurtAnimationEnd()
    {
        if (playerManager.CurrentState == PlayerState.Hurt)
            playerManager.SetState(PlayerState.Idle);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if ((obstacleLayer.value & (1 << collision.gameObject.layer)) != 0)
        {
            TakeDamage(1);
        }
    }
}