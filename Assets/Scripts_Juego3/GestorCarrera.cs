using UnityEngine;

public class GestorCarrera : MonoBehaviour
{
    [Header("Configuracion de carrera")]
    [SerializeField] private DatosCarrera datosCarrera;

    [SerializeField] private ControlVehiculo controlVehiculo;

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
        if (CarreraFinalizada || MenuPausa.EstaPausado)
            return;

        tiempoRestante -= Time.deltaTime;

        if (tiempoRestante <= 0f)
        {
            tiempoRestante = 0f;
            FinalizarCarrera(false);
        }
    }

    public bool RegistrarCheckpoint(int numero)
    {
        if (CarreraFinalizada || MenuPausa.EstaPausado)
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
            }
        }
        else
        {
            Debug.Log("Checkpoint alcanzado: " + numero);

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
