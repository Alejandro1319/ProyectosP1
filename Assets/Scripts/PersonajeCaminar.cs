using UnityEngine;
using UnityEngine.InputSystem;

public class PersonajeCaminar : MonoBehaviour
{
    private Rigidbody2D cuerpoRigido2D;
    public float velocidadMovimiento;
    public float salto;
    public float radioPiso;
    public Transform checkPiso;
    public LayerMask queesPiso;
    public bool pisando;
    private bool recibeDanio;
    private bool atacando;
    private Animator ani;
    private float horInput;
    private AudioSource audioSalto;

    public GameObject golpeBasico;
    public float tiempoAtaque = 0.5f;
    public float retrasoActivacion = 0.5f;

    void Start()
    {
        audioSalto = GetComponent<AudioSource>();
        ani = GetComponent<Animator>();
        cuerpoRigido2D = GetComponent<Rigidbody2D>();

        if (golpeBasico != null)
        {
            golpeBasico.SetActive(false);
        }
    }

    void Update()
    {
        horInput = Input.GetAxisRaw("Horizontal");
        pisando = Physics2D.OverlapCircle(checkPiso.position, radioPiso, queesPiso);

        if (pisando && Input.GetKeyDown(KeyCode.Space))
        {
            saltar();
            audioSalto.Play();
        }

        ani.SetBool("salto", !pisando);
        ani.SetBool("RecibeDanio", recibeDanio);
        ani.SetBool("atacando", atacando);

        Movimiento();
    }

    void Movimiento()
    {
        if (!atacando)
        {
            cuerpoRigido2D.linearVelocity = new Vector2(horInput * velocidadMovimiento, cuerpoRigido2D.linearVelocity.y);
        }
        else
        {
            cuerpoRigido2D.linearVelocity = new Vector2(0, cuerpoRigido2D.linearVelocity.y);
        }

        ani.SetFloat("velocidad", Mathf.Abs(horInput));

        if (horInput > 0.1f)
        {
            Vector3 escala = transform.localScale;
            escala.x = Mathf.Abs(escala.x);
            transform.localScale = escala;
        }
        else if (horInput < -0.1f)
        {
            Vector3 escala = transform.localScale;
            escala.x = -Mathf.Abs(escala.x);
            transform.localScale = escala;
        }

        if (Input.GetKeyDown(KeyCode.E) && !atacando)
        {
            Atacando();
        }
    }

    void saltar()
    {
        cuerpoRigido2D.linearVelocity = new Vector2(cuerpoRigido2D.linearVelocity.x, salto);
    }

    public void RecibeDanio(Vector2 direction, int cantDanio)
    {
        if (!recibeDanio)
        {
            recibeDanio = true;
            Vector2 rebote = new Vector2(transform.position.x - direction.x, 1).normalized;
            float fuerzaRebote = 5f;
            cuerpoRigido2D.AddForce(rebote * fuerzaRebote, ForceMode2D.Impulse);
        }
    }

    public void DesactivaDanio()
    {
        recibeDanio = false;
    }

    public void Atacando()
    {
        atacando = true;
        Invoke(nameof(ActivarGolpe), retrasoActivacion);
        Invoke(nameof(DesactivaAtaque), tiempoAtaque);
    }

    private void ActivarGolpe()
    {
        if (golpeBasico != null)
        {
            golpeBasico.SetActive(true);
            Invoke(nameof(DesactivarGolpe), 0.2f);
        }
    }

    private void DesactivarGolpe()
    {
        if (golpeBasico != null)
        {
            golpeBasico.SetActive(false);
        }
    }

    public void DesactivaAtaque()
    {
        atacando = false;
    }
}
