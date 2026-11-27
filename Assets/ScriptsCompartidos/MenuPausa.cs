using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenuPausa : MonoBehaviour
{
    [Header("Paneles")]
    public GameObject panelPausa;
    public GameObject panelOpciones;

    [Header("Interfaz de pensamientos")]
    public UIpensamiento interfazPensamientos;

    [Header("Menu principal")]
    public string nombreEscenaMenu;

    [Header("Navegacion con joystick")]
    [SerializeField] private GameObject primerBotonPausa;
    [SerializeField] private GameObject primeraOpcion;

    public static bool EstaPausado { get; private set; }
    private GameObject seleccionAnterior;

    void Awake()
    {
        EstaPausado = false;

        panelPausa.SetActive(false);
        panelOpciones.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) ||
            Input.GetKeyDown(KeyCode.JoystickButton7) ||
            (EstaPausado && Input.GetKeyDown(KeyCode.JoystickButton1)))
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

        seleccionAnterior = EventSystem.current != null
            ? EventSystem.current.currentSelectedGameObject
            : null;

        EstaPausado = true;
        Time.timeScale = 0f;

        panelPausa.SetActive(true);
        panelOpciones.SetActive(false);

        SeleccionarElemento(primerBotonPausa);
    }

    public void Reanudar()
    {
        EstaPausado = false;
        Time.timeScale = 1f;

        panelPausa.SetActive(false);
        panelOpciones.SetActive(false);

        Selectable seleccion = seleccionAnterior != null
            ? seleccionAnterior.GetComponent<Selectable>()
            : null;

        if (seleccion != null &&
            seleccion.isActiveAndEnabled &&
            seleccion.IsInteractable())
        {
            SeleccionarElemento(seleccionAnterior);
        }
        else
        {
            SeleccionarElemento(null);
        }

        seleccionAnterior = null;
    }
    public void AbrirOpciones()
    {
        panelPausa.SetActive(false);
        panelOpciones.SetActive(true);

        SeleccionarElemento(primeraOpcion);
    }

    public void VolverPausa()
    {
        panelOpciones.SetActive(false);
        panelPausa.SetActive(true);

        SeleccionarElemento(primerBotonPausa);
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

    private void SeleccionarElemento(GameObject elemento)
    {
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(elemento);
        }
    }

}
