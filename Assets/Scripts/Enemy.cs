using UnityEngine;

public class Enemy : MonoBehaviour
{
    public Transform player;
    public float detectionRadius = 5.0f;
    public float speed = 2.0f;
    private Rigidbody2D rb;
    private Vector2 movement;
    private Animator ani;
    private bool recibeDanio;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        ani = GetComponent<Animator>();
    }

    void Update()
    {
        if (recibeDanio)
            return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance < detectionRadius)
        {
            Vector2 direction = (player.position - transform.position).normalized;
            movement = new Vector2(direction.x, 0);
        }
        else
        {
            movement = Vector2.zero;
        }

        rb.MovePosition(rb.position + movement * speed * Time.deltaTime);

        float velocidadReal = Mathf.Abs(movement.x * speed);
        ani.SetFloat("Velocidad_Enemigo", velocidadReal);

        if (movement.x > 0.01f)
        {
            Vector3 escala = transform.localScale;
            escala.x = Mathf.Abs(escala.x);
            transform.localScale = escala;
        }
        else if (movement.x < -0.01f)
        {
            Vector3 escala = transform.localScale;
            escala.x = -Mathf.Abs(escala.x);
            transform.localScale = escala;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("punios"))
        {
            Vector2 directionDanio = new Vector2(collision.gameObject.transform.position.x, 0);
            RecibeDanio(directionDanio, 1);
        }
    }

    public void RecibeDanio(Vector2 direction, int cantDanio)
    {
        if (!recibeDanio)
        {
            recibeDanio = true;

            Vector2 rebote = new Vector2(transform.position.x - direction.x, 0).normalized;

            float fuerzaRebote = 8f;

            rb.AddForce(rebote * fuerzaRebote, ForceMode2D.Impulse);

            Invoke(nameof(DesactivaDanio), 0.4f);
        }
    }

    void DesactivaDanio()
    {
        recibeDanio = false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Vector2 directionDanio = new Vector2(transform.position.x, 0);
            collision.gameObject.GetComponent<PersonajeCaminar>().RecibeDanio(directionDanio, 1);
        }
    }
}