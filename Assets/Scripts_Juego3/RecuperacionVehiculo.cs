using UnityEngine;

public class RecuperacionVehiculo : MonoBehaviour
{
    [Header("Deteccion de pista")]
    [SerializeField] private LayerMask capaPista;
    [SerializeField] private float distanciaRaycast = 2f;
    [SerializeField] private DatosVehiculo datosVehiculo;

    [SerializeField] private GestorCarrera gestorCarrera;

    [Header("Audio")]
    [SerializeField] private AudioClip sonidoRecuperacion;
    [Range(0f, 3f)]
    [SerializeField] private float volumenRecuperacion = 1f;

    private Vector3 posicionRecuperacion;
    private Quaternion rotacionRecuperacion;

    private float tiempoFueraPista;

    void Start()
    {
        posicionRecuperacion = transform.position;
        rotacionRecuperacion = transform.rotation;
    }

    void Update()
    {
        if (gestorCarrera.CarreraFinalizada)
            return;

        if (MenuPausa.EstaPausado || Time.timeScale == 0f)
            return;

        Vector3 origenRaycast = transform.position + Vector3.up * 1f;

        bool sobrePista = Physics.Raycast(
            origenRaycast,
            Vector3.down,
            distanciaRaycast,
            capaPista
        );

        Debug.DrawRay(
            origenRaycast,
            Vector3.down * distanciaRaycast,
            sobrePista ? Color.green : Color.red
        );

    

        Debug.DrawRay(
    transform.position,
    Vector3.down * distanciaRaycast,
    sobrePista ? Color.green : Color.red
);

        if (sobrePista)
        {
            tiempoFueraPista = 0f;
        }
        else
        {
            tiempoFueraPista += Time.deltaTime;

            if (tiempoFueraPista >= datosVehiculo.toleranciaFueraPista)
            {
                RecuperarVehiculo();
            }
        }
    }

    public void ActualizarPuntoRecuperacion(Transform punto)
    {
        posicionRecuperacion = punto.position;
        rotacionRecuperacion = punto.rotation;
    }

    private void RecuperarVehiculo()
    {
        transform.position = posicionRecuperacion;
        transform.rotation = rotacionRecuperacion;

        tiempoFueraPista = 0f;

        GestorAudio.Instancia?.ReproducirEfecto(
            sonidoRecuperacion,
            volumenRecuperacion
        );
    }
}
