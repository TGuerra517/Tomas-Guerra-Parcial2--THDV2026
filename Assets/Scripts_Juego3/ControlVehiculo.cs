using UnityEngine;

public class ControlVehiculo : MonoBehaviour
{
    [Header("Configuracion del movimiento")]
    [SerializeField] private float velocidad = 8f;
    [SerializeField] private float velocidadGiro = 100f;

    void Update()
    {
        if (MenuPausa.EstaPausado || Time.timeScale == 0f)
            return;

        // Movimiento automatico hacia adelante.
        transform.Translate(
            Vector3.forward * velocidad * Time.deltaTime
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
            direccionGiro * velocidadGiro * Time.deltaTime,
            0f
        );
    }
}
