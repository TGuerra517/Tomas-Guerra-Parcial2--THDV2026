using UnityEngine;

public class PlayerJump : MonoBehaviour
{
    [SerializeField] private float jumpForce = 5f;

    [Header("Audio")]
    [SerializeField] private AudioClip sonidoSalto;
    [SerializeField] private AudioClip sonidoCaida;

    private Rigidbody rb;
    private bool isGrounded = false;
    private bool estuvoEnElAire = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (MenuPausa.EstaPausado)
            return;

        if ((Input.GetKeyDown(KeyCode.Space) ||
             Input.GetKeyDown(KeyCode.JoystickButton9)) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
            estuvoEnElAire = true;

            if (GestorAudio.Instancia != null)
            {
                GestorAudio.Instancia.ReproducirEfecto(sonidoSalto);
            }
        }
    }

    void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            // Solo se considera en el suelo si no está subiendo.
            if (rb.linearVelocity.y <= 0.1f)
            {
                if (!isGrounded && estuvoEnElAire)
                {
                    if (GestorAudio.Instancia != null)
                    {
                        GestorAudio.Instancia.ReproducirEfecto(sonidoCaida);
                    }

                    estuvoEnElAire = false;
                }

                isGrounded = true;
            }
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
            estuvoEnElAire = true;
        }
    }
}