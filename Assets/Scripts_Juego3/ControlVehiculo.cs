
using UnityEngine;

public class ControlVehiculo : MonoBehaviour
{
    [Header("Configuracion del vehiculo")]
    [SerializeField] private DatosVehiculo datosVehiculo;

    [Header("Estado de carrera")]
    [SerializeField] private GestorCarrera gestorCarrera;

    [Header("Audio del vehiculo")]
    [SerializeField] private AudioSource sonidoGiro;

    private float multiplicadorVelocidad = 1f;
    private float multiplicadorGiro = 1f;

    void Update()
    {
        if (gestorCarrera.CarreraFinalizada)
        {
            
            sonidoGiro.Stop();
            return;
        }

        if (MenuPausa.EstaPausado || Time.timeScale == 0f)
        {
            
            sonidoGiro.Stop();
            return;
        }

      

        transform.Translate(
            Vector3.forward *
            (datosVehiculo.velocidad * multiplicadorVelocidad) *
            Time.deltaTime
        );

        // Inputs del mouse.
        float izquierdaMouse = Input.GetMouseButton(0) ? 1f : 0f;
        float derechaMouse = Input.GetMouseButton(1) ? 1f : 0f;

        // Inputs del joystick.
        float izquierdaJoystick =
            Mathf.Clamp01(Input.GetAxisRaw("JoystickLT"));

        float derechaJoystick =
            Mathf.Clamp01(Input.GetAxisRaw("JoystickRT"));

        // Combinamos ambos dispositivos.
        float izquierda = Mathf.Max(
            izquierdaMouse, izquierdaJoystick
        );

        float derecha = Mathf.Max(
            derechaMouse, derechaJoystick
        );

        // Calculamos y aplicamos la rotacion.
        float direccionGiro = derecha - izquierda;

        transform.Rotate(
            0f,
            direccionGiro *
            (datosVehiculo.velocidadGiro * multiplicadorGiro) *
            Time.deltaTime,
            0f
        );

        ActualizarSonidoGiro(direccionGiro);
    }

    private void ActualizarSonidoGiro(float direccionGiro)
    {
        if (Mathf.Abs(direccionGiro) > 0.1f)
        {
            if (!sonidoGiro.isPlaying)
                sonidoGiro.Play();
        }
        else
        {
            if (sonidoGiro.isPlaying)
                sonidoGiro.Stop();
        }
    }

    public void ActualizarDificultad(
        int vueltaActual,
        float incrementoVelocidad,
        float incrementoGiro)
    {
        int vueltasCompletadas = Mathf.Max(0, vueltaActual - 1);

        multiplicadorVelocidad =
            1f + vueltasCompletadas * incrementoVelocidad;

        multiplicadorGiro =
            1f + vueltasCompletadas * incrementoGiro;

        
        sonidoGiro.pitch = 1f + vueltasCompletadas * 0.1f;
    }
}

