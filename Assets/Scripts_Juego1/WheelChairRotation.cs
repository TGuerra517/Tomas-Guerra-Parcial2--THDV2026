using UnityEngine;

public class WheelChairRotation : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 100f;

    void Update()
    {
        if (MenuPausa.EstaPausado || Time.timeScale == 0f)
            return;

        float izquierda = Mathf.Clamp01(Input.GetAxisRaw("JoystickLT"));
        float derecha = Mathf.Clamp01(Input.GetAxisRaw("JoystickRT"));
        transform.Rotate(0f, (derecha - izquierda) * rotationSpeed * Time.deltaTime, 0f);

        if (Input.GetMouseButton(0))
        {
            transform.Rotate(0f, -rotationSpeed * Time.deltaTime, 0f);
        }

        if (Input.GetMouseButton(1))
        {
            transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
        }
    }

    public void CambiarSensibilidad(float multiplicador)
    {
        rotationSpeed = 100f * multiplicador;
    }
}

