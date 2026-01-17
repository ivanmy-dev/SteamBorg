using UnityEngine;

public class Bala : MonoBehaviour
{
    [SerializeField] private float velocidad = 20f;
    [SerializeField] private float tiempoDeVida = 5f;
    [SerializeField] private LayerMask capasDeImpacto;
    [SerializeField] private int dañoBala = 1;

    private Rigidbody2D rb;
    private Animator animator;
    private bool impactado = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        if (rb != null)
        {
            rb.linearVelocity = transform.right * velocidad;
        }

        Destroy(gameObject, tiempoDeVida);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (impactado) return;

        if (((1 << other.gameObject.layer) & capasDeImpacto) != 0)
        {
            impactado = true;

            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;

            if (other.TryGetComponent(out Evida vidaEnemigo))
            {
                vidaEnemigo.TomarDaño(dañoBala);
            }

            if (animator != null)
            {
                animator.SetTrigger("Choque");
                float tiempoAnimacion = animator.GetCurrentAnimatorStateInfo(0).length;
                Destroy(gameObject, tiempoAnimacion);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}