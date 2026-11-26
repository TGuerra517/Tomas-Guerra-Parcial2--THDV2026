using UnityEngine;
using UnityEngine.UI;

public class MenuOpciones : MonoBehaviour
{
    [Header("Elementos de la interfaz")]
    [SerializeField] private Slider sliderVolumen;
    [SerializeField] private Toggle togglePantallaCompleta;

    [Header("Sensibilidad")]
    [SerializeField] private CameraLook cameraLook;
    [SerializeField] private WheelChairRotation wheelChairRotation;
    private void Start()
    {
        sliderVolumen.SetValueWithoutNotify(AudioListener.volume);
        togglePantallaCompleta.SetIsOnWithoutNotify(Screen.fullScreen);
    }

    public void CambiarVolumen(float volumen)
    {
        AudioListener.volume = volumen;
    }

    public void CambiarPantallaCompleta(bool pantallaCompleta)
    {
        Screen.fullScreen = pantallaCompleta;
    }

    public void CambiarSensibilidad(float multiplicador)
    {
        if (cameraLook != null)
        {
            cameraLook.CambiarSensibilidad(multiplicador);
        }

        if (wheelChairRotation != null)
        {
            wheelChairRotation.CambiarSensibilidad(multiplicador);
        }
    }
}