using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPausa : MonoBehaviour
{
    [Header("Paneles")]
    public GameObject panelPausa;
    public GameObject panelOpciones;

    [Header("Interfaz de pensamientos")]
    public UIpensamiento interfazPensamientos;

    [Header("Menu principal")]
    public string nombreEscenaMenu;

    public static bool EstaPausado { get; private set; }

    void Awake()
    {
        EstaPausado = false;

        panelPausa.SetActive(false);
        panelOpciones.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (EstaPausado)
            {
                if (panelOpciones.activeSelf)
                {
                    VolverPausa();
                }
                else
                {
                    Reanudar();
                }
            }
            else
            {
                Pausar();
            }
        }
    }

    public void Pausar()
    {
        if (interfazPensamientos != null &&
            interfazPensamientos.EstaMostrandoMensaje())
        {
            return;
        }

        EstaPausado = true;
        Time.timeScale = 0f;

        panelPausa.SetActive(true);
        panelOpciones.SetActive(false);
    }

    public void Reanudar()
    {
        EstaPausado = false;
        Time.timeScale = 1f;

        panelPausa.SetActive(false);
        panelOpciones.SetActive(false);
    }

    public void AbrirOpciones()
    {
        panelPausa.SetActive(false);
        panelOpciones.SetActive(true);
    }

    public void VolverPausa()
    {
        panelOpciones.SetActive(false);
        panelPausa.SetActive(true);
    }

    public void VolverMenuPrincipal()
    {
        EstaPausado = false;
        Time.timeScale = 1f;

        SceneManager.LoadScene(nombreEscenaMenu);
    }

    public void Salir()
    {
        Application.Quit();
    }
}
