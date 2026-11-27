using UnityEngine;

public class CameraLook : MonoBehaviour
{
    [SerializeField] private float sensitivity = 3f;
    [SerializeField] private float minAngle = -30f;
    [SerializeField] private float maxAngle = 60f;

    [SerializeField] private float joystickLookSpeed = 90f;

    public UIpensamiento interfaz;

    private float verticalRotation;

    void Start()
    {
        verticalRotation = transform.localEulerAngles.x;

        if (verticalRotation > 180f)
        {
            verticalRotation -= 360f;
        }
    }

    void Update()
    {
        if (interfaz.EstaMostrandoMensaje() ||
     MenuPausa.EstaPausado)
        {
            return;
        }

        float mouseY = Input.GetAxisRaw("Mouse Y");

        verticalRotation -= mouseY * sensitivity;

        float joystickY = Input.GetAxisRaw("JoystickLook");
        verticalRotation -= joystickY * joystickLookSpeed * (sensitivity / 3f) * Time.deltaTime;

        verticalRotation = Mathf.Clamp(
            verticalRotation,
            minAngle,
            maxAngle
        );

        transform.localRotation = Quaternion.Euler(
            verticalRotation, 0f, 0f
        );
    }

    public void CambiarSensibilidad(float multiplicador)
    {
        sensitivity = 3f * multiplicador;
    }
}


