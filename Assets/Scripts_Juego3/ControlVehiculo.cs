using UnityEngine;

public class ControlVehiculo : MonoBehaviour
{
    [Header("Configuracion del vehiculo")]
    [SerializeField] private DatosVehiculo datosVehiculo;

    [Header("Estado de carrera")]
    [SerializeField] private GestorCarrera gestorCarrera;

    void Update()
    {
        if (gestorCarrera.CarreraFinalizada)
            return;

        if (MenuPausa.EstaPausado || Time.timeScale == 0f)
            return;

        transform.Translate(
     Vector3.forward * datosVehiculo.velocidad * Time.deltaTime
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
            direccionGiro * datosVehiculo.velocidadGiro * Time.deltaTime,
            0f
        );
    }
}
