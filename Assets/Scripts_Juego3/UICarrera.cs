using UnityEngine;
using TMPro;

public class UICarrera : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private GestorCarrera gestorCarrera;

    [Header("Textos del HUD")]
    [SerializeField] private TMP_Text textoVueltas;
    [SerializeField] private TMP_Text textoTiempo;
    [SerializeField] private TMP_Text textoCheckpoints;

    [Header("Feedback visual")]
    [SerializeField] private Color colorNormal = Color.white;
    [SerializeField] private Color colorAdvertencia = Color.red;
    [SerializeField] private float tiempoAdvertencia = 15f;

    private void Update()
    {
        ActualizarVueltas();
        ActualizarTiempo();
        ActualizarCheckpoints();
    }

    private void ActualizarVueltas()
    {
        textoVueltas.text =
            gestorCarrera.VueltaActual + " / " +
            gestorCarrera.VueltasTotales;
    }

    private void ActualizarTiempo()
    {
        int segundosTotales = Mathf.CeilToInt(
            gestorCarrera.TiempoRestante
        );

        int minutos = segundosTotales / 60;
        int segundos = segundosTotales % 60;

        textoTiempo.text = $"{minutos:00}:{segundos:00}";

        if (gestorCarrera.TiempoRestante <= tiempoAdvertencia)
        {
            textoTiempo.color = colorAdvertencia;
        }
        else
        {
            textoTiempo.color = colorNormal;
        }
    }

    private void ActualizarCheckpoints()
    {
        textoCheckpoints.text =
            gestorCarrera.CheckpointsAlcanzados + " / " +
            gestorCarrera.CheckpointsTotales;
    }
}