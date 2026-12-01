using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using TMPro;

public class UIResultadosCarrera : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private GestorCarrera gestorCarrera;
    [SerializeField] private MenuPausa menuPausa;

    [Header("Interfaz")]
    [SerializeField] private GameObject panelResultados;
    [SerializeField] private TMP_Text textoTitulo;
    [SerializeField] private TMP_Text textoDescripcion;
    [SerializeField] private TMP_Text textoVueltas;
    [SerializeField] private TMP_Text textoTiempo;

    [Header("Mensajes")]
    [SerializeField] private string mensajeVictoria;
    [SerializeField] private string mensajeDerrota;

    [Header("Colores")]
    [SerializeField] private Color colorVictoria = Color.green;
    [SerializeField] private Color colorDerrota = Color.red;

    [Header("Navegacion")]
    [SerializeField] private GameObject botonReintentar;
    [SerializeField]
    private string nombreEscenaMenu =
        "MenuPrincipal_Juego3";

    [Header("Audio de resultados")]
    [SerializeField] private AudioClip sonidoVictoria;
    [SerializeField] private AudioClip sonidoDerrota;

    private bool resultadoMostrado = false;

    private void Awake()
    {
        panelResultados.SetActive(false);
    }

    private void Update()
    {
        if (gestorCarrera.CarreraFinalizada &&
            !resultadoMostrado)
        {
            MostrarResultado();
        }
    }

    private void MostrarResultado()
    {
        resultadoMostrado = true;

        Time.timeScale = 0f;

        menuPausa.enabled = false;

        panelResultados.SetActive(true);

        if (gestorCarrera.CarreraCompletada)
        {
            textoTitulo.text = "VICTORIA";
            textoTitulo.color = colorVictoria;
            textoDescripcion.text = mensajeVictoria;

            GestorAudio.Instancia?.ReproducirEfecto(
                sonidoVictoria
            );
        }
        else
        {
            textoTitulo.text = "DERROTA";
            textoTitulo.color = colorDerrota;
            textoDescripcion.text = mensajeDerrota;

            GestorAudio.Instancia?.ReproducirEfecto(
                sonidoDerrota
            );
        }

        textoVueltas.text = "Vueltas completadas: " +
            gestorCarrera.VueltasCompletadas + " / " +
            gestorCarrera.VueltasTotales;

        int segundosTotales =
            Mathf.CeilToInt(gestorCarrera.TiempoRestante);

        int minutos = segundosTotales / 60;
        int segundos = segundosTotales % 60;

        textoTiempo.text =
            $"Tiempo restante: {minutos:00}:{segundos:00}";

        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);

            EventSystem.current.SetSelectedGameObject(
                botonReintentar
            );
        }
    }

    public void Reintentar()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void VolverMenuPrincipal()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(nombreEscenaMenu);
    }
}
