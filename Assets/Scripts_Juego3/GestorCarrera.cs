
using UnityEngine;

public class GestorCarrera : MonoBehaviour
{
    [Header("Configuracion de carrera")]
    [SerializeField] private DatosCarrera datosCarrera;

    [SerializeField] private ControlVehiculo controlVehiculo;

    [Header("Efectos de sonido")]
    [SerializeField] private AudioClip sonidoCheckpoint;
    [SerializeField] private AudioClip sonidoNuevaVuelta;
    [SerializeField] private AudioClip sonidoUltimaVuelta;
    [SerializeField] private AudioClip sonidoAdvertencia;

    [Header("Volumen de efectos")]

    [Range(0f, 3f)]
    [SerializeField] private float volumenCheckpoint = 1f;

    [Range(0f, 3f)]
    [SerializeField] private float volumenNuevaVuelta = 1f;

    [Range(0f, 3f)]
    [SerializeField] private float volumenUltimaVuelta = 1f;

    [Range(0f, 3f)]
    [SerializeField] private float volumenAdvertencia = 1f;

    [Header("Advertencia de tiempo")]
    [SerializeField] private float tiempoAdvertencia = 10f;

    private bool advertenciaReproducida = false;

    private int vueltasCompletadas = 0;
    private int siguienteCheckpoint = 1;
    private float tiempoRestante;

    public int VueltasCompletadas => vueltasCompletadas;
    public int VueltasTotales => datosCarrera.vueltasTotales;
    public float TiempoRestante => tiempoRestante;

    public bool CarreraCompletada { get; private set; }
    public bool CarreraFinalizada { get; private set; }

    public int CheckpointsTotales =>
        datosCarrera.cantidadCheckpoints;

    public int CheckpointsAlcanzados =>
        siguienteCheckpoint == 0
            ? datosCarrera.cantidadCheckpoints
            : siguienteCheckpoint - 1;

    public int VueltaActual =>
        Mathf.Min(vueltasCompletadas + 1, VueltasTotales);

    private void Start()
    {
        tiempoRestante = datosCarrera.tiempoLimite;
    }

    private void Update()
    {
        if (CarreraFinalizada || MenuPausa.EstaPausado ||
            Time.timeScale == 0f)
            return;

        tiempoRestante -= Time.deltaTime;

        if (tiempoRestante <= 0f)
        {
            tiempoRestante = 0f;
            FinalizarCarrera(false);
            return;
        }

        if (tiempoRestante <= tiempoAdvertencia &&
            !advertenciaReproducida)
        {
            advertenciaReproducida = true;

            GestorAudio.Instancia?.ReproducirEfecto(
     sonidoAdvertencia, volumenAdvertencia
 );
        }
    }

    public bool RegistrarCheckpoint(int numero)
    {
        if (CarreraFinalizada || MenuPausa.EstaPausado ||
            Time.timeScale == 0f)
            return false;

        if (numero != siguienteCheckpoint)
            return false;

        if (numero == 0)
        {
            vueltasCompletadas++;

            Debug.Log("Vueltas completadas: " +
                vueltasCompletadas);

            siguienteCheckpoint = 1;

            if (vueltasCompletadas >= datosCarrera.vueltasTotales)
            {
                FinalizarCarrera(true);
            }
            else
            {
                controlVehiculo.ActualizarDificultad(
                    VueltaActual,
                    datosCarrera.incrementoVelocidadPorVuelta,
                    datosCarrera.incrementoGiroPorVuelta
                );

                if (VueltaActual == VueltasTotales &&
                    sonidoUltimaVuelta != null)
                {
                    GestorAudio.Instancia?.ReproducirEfecto(
      sonidoUltimaVuelta, volumenUltimaVuelta
  ); ;
                }
                else
                {
                    GestorAudio.Instancia?.ReproducirEfecto(
     sonidoNuevaVuelta, volumenNuevaVuelta
 );
                }
            }
        }
        else
        {
            Debug.Log("Checkpoint alcanzado: " + numero);

            GestorAudio.Instancia?.ReproducirEfecto(
      sonidoCheckpoint, volumenCheckpoint
  );

            if (numero == datosCarrera.cantidadCheckpoints)
            {
                siguienteCheckpoint = 0;
            }
            else
            {
                siguienteCheckpoint++;
            }
        }

        return true;
    }

    private void FinalizarCarrera(bool victoria)
    {
        CarreraFinalizada = true;
        CarreraCompletada = victoria;

        if (victoria)
        {
            Debug.Log("VICTORIA: Carrera completada!");
        }
        else
        {
            Debug.Log("DERROTA: Tiempo agotado!");
        }
    }
}
