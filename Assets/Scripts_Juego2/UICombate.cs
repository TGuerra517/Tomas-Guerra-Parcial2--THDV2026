using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.EventSystems;

public class UICombate : MonoBehaviour
{
    [Header("Referencias del combate")]
    [SerializeField] private GestorCombate gestorCombate;
    [SerializeField] private Combatiente jugador;
    [SerializeField] private Combatiente enemigo;
    [SerializeField] private Sombra sombra;

    [Header("Interfaz del jugador")]
    [SerializeField] private TMP_Text textoVida;
    [SerializeField] private Slider barraVida;

    [Header("Interfaz de la sombra")]
    [SerializeField] private TMP_Text textoEstado;
    [SerializeField] private TMP_Text textoDialogo;
    [SerializeField] private TMP_Text textoDanio;

    [Header("Botones de palabras")]
    [SerializeField] private Button botonRecordar;
    [SerializeField] private Button botonCuestionar;
    [SerializeField] private Button botonAceptar;
    [SerializeField] private Button botonPerdonar;
    [SerializeField] private Button botonAfirmar;

    [Header("Textos de usos restantes")]
    [SerializeField] private TMP_Text textoBotonAceptar;
    [SerializeField] private TMP_Text textoBotonPerdonar;

    [Header("Boton de dialogo")]
    [SerializeField] private Button botonContinuar;

    [Header("Boton de reinicio")]
    [SerializeField] private Button botonReiniciar;

    [Header("Prologo")]
    [SerializeField] private GameObject panelPrologo;
    [SerializeField] private TMP_Text textoPrologo;
    [SerializeField] private Button botonContinuarPrologo;

    private int indicePrologo = 0;

    private string[] frasesPrologo =
    {
        "¿Donde estoy? Como llegue hasta aca? No me acuerdo de nada",
        "No puedo ver nada a mi alrededor. Siento que algo o alguien me observa",
        "¿Quien anda ahi?."
    };

    private bool prologoActivo = true;

    private int indiceEncuentro = 0;
    private bool encuentroActivo = false;

    private string[] personajesEncuentro =
    {
        "SOMBRA",
        "PROTAGONISTA",
        "SOMBRA",
        "PROTAGONISTA"
    };

    private string[] frasesEncuentro =
    {
        "Al fin te dignas a aparecer, querido amigo",
        "¿Quién sos vos? ¿Donde estamos?",
        "¿En serio no me reconoces? Yo te conozco desde siempre. Siempre estuve con vos",
        "¿De que hablas? En guardia, malnacido"
    };

    private string[] frasesAtaqueSombra =
    {
        "¿Eso es todo lo que tenes para dar?",
        "No te creas que te vas a librar de mí tan fácilmente.",
        "No te hagas el duro. Sé que todavía tenés miedo."
    };

    private int indiceFraseAtaque = 0;

    private bool finalActivo = false;
    private int indiceFinal = 0;
    private bool victoriaFinal = false;

    private string[] personajesVictoria =
    {
        "SOMBRA",
        "PROTAGONISTA",
        "SOMBRA",
        "PROTAGONISTA"
    };

    private string[] frasesVictoria =
    {
        "Es... Imposible. ¿Cómo pudiste ganarme?",
        "Porque ya no voy a creer todo lo que vos me digas.",
        "No podés deshacerte de mí. Soy parte de vos. Soy tus pensamientos.",
        "Lo sé. Pero eso no significa que tengas que controlarme."
    };

    private string[] personajesDerrota =
    {
        "PROTAGONISTA",
        "SOMBRA",
        "PROTAGONISTA",
        "SOMBRA"
    };

    private string[] frasesDerrota =
    {
        "No puedo... Por más que lo intente, no puedo ganarte.",
        "Te lo dije. No podés escapar de lo que sos.",
        "Talvez... talvez tengas razón.",
        "Siempre tengo razón."
    };

    [Header("Colores del dialogo")]
    [SerializeField] private Image fondoDialogo;

    [Header("Colores del texto")]
    [SerializeField] private Color textoColorSombra = Color.white;
    [SerializeField] private Color textoColorProtagonista = Color.cyan;

    [SerializeField]
    private Color colorSombra =
    new Color(0.17f, 0.12f, 0.24f, 0.9f);

    [SerializeField]
    private Color colorProtagonista =
    new Color(0.10f, 0.20f, 0.25f, 0.9f);

    [Header("Datos de las palabras")]
    [SerializeField] private DatosPalabra recordarDatos;
    [SerializeField] private DatosPalabra cuestionarDatos;
    [SerializeField] private DatosPalabra aceptarDatos;
    [SerializeField] private DatosPalabra perdonarDatos;
    [SerializeField] private DatosPalabra afirmarDatos;

    private int etapaDialogo;
    private TipoPalabra ultimaPalabra;
    private bool palabraFueEfectiva;
    private string respuestaSombra;
    private bool esperandoDialogo;

    [Header("Audio")]
    [SerializeField] private AudioClip sonidoAtaqueJugador;
    [SerializeField] private AudioClip sonidoAtaqueEnemigo;

    private void Start()
    {

        botonReiniciar.onClick.AddListener(ReiniciarCombate);
        botonReiniciar.gameObject.SetActive(false);

        barraVida.minValue = 0;
        barraVida.maxValue = jugador.VidaMaxima;

        botonRecordar.onClick.AddListener(() => SeleccionarPalabra(TipoPalabra.Recordar));
        botonCuestionar.onClick.AddListener(() => SeleccionarPalabra(TipoPalabra.Cuestionar));
        botonAceptar.onClick.AddListener(() => SeleccionarPalabra(TipoPalabra.Aceptar));
        botonPerdonar.onClick.AddListener(() => SeleccionarPalabra(TipoPalabra.Perdonar));
        botonAfirmar.onClick.AddListener(() => SeleccionarPalabra(TipoPalabra.Afirmar));
        botonContinuarPrologo.onClick.AddListener(ContinuarPrologo);

        botonContinuar.onClick.AddListener(ContinuarDialogo);

        botonContinuar.gameObject.SetActive(false);
        textoDanio.gameObject.SetActive(false);

        ActualizarDatos();

        panelPrologo.SetActive(false);
        ActivarBotonesPalabras(false);
    }

    public void IniciarPrologo()
    {
        indicePrologo = 0;
        prologoActivo = true;

        textoPrologo.text = frasesPrologo[0];
        panelPrologo.SetActive(true);

        ActivarBotonesPalabras(false);
        SeleccionarBoton(botonContinuarPrologo);
    }

    private void ContinuarPrologo()
    {
        if (MenuPausa.EstaPausado)
            return;

        indicePrologo++;

        if (indicePrologo < frasesPrologo.Length)
        {
            textoPrologo.text = frasesPrologo[indicePrologo];
        }
        else
        {
            panelPrologo.SetActive(false);
            prologoActivo = false;

            IniciarEncuentro();
        }
    }

    private void IniciarEncuentro()
    {
        encuentroActivo = true;
        indiceEncuentro = 0;

        ActivarBotonesPalabras(false);

        botonContinuar.gameObject.SetActive(true);

        MostrarDialogo(
            personajesEncuentro[indiceEncuentro],
            frasesEncuentro[indiceEncuentro]
        );

        SeleccionarBoton(botonContinuar);
    }

    private void ContinuarEncuentro()
    {
        indiceEncuentro++;

        if (indiceEncuentro < frasesEncuentro.Length)
        {
            MostrarDialogo(
            personajesEncuentro[indiceEncuentro],
            frasesEncuentro[indiceEncuentro]
            );
        }
        else
        {
            encuentroActivo = false;

            MostrarDialogo("SOMBRA", sombra.ObtenerDialogoActual());

            botonContinuar.gameObject.SetActive(false);
            ActivarBotonesPalabras(true);
        }
    }

    private void IniciarFinal()
    {
        finalActivo = true;
        indiceFinal = 0;

        victoriaFinal = enemigo.EstaDerrotado;

        esperandoDialogo = false;

        ActivarBotonesPalabras(false);
        botonReiniciar.gameObject.SetActive(false);
        botonContinuar.gameObject.SetActive(true);

        MostrarDialogo(
            victoriaFinal ? personajesVictoria[0] : personajesDerrota[0],
            victoriaFinal ? frasesVictoria[0] : frasesDerrota[0]
        );

        SeleccionarBoton(botonContinuar);
    }

    private void ContinuarFinal()
    {
        indiceFinal++;

        string[] personajes = victoriaFinal
            ? personajesVictoria
            : personajesDerrota;

        string[] frases = victoriaFinal
            ? frasesVictoria
            : frasesDerrota;

        if (indiceFinal < frases.Length)
        {
            MostrarDialogo(
                personajes[indiceFinal],
                frases[indiceFinal]
            );
        }
        else
        {
            finalActivo = false;

            botonContinuar.gameObject.SetActive(false);
            botonReiniciar.gameObject.SetActive(true);

            textoDialogo.color = Color.white;

            if (victoriaFinal)
            {
                textoDialogo.text =
                    "¡VICTORIA! Has logrado enfrentarte a tu Sombra.";
            }
            else
            {
                textoDialogo.text =
                    "DERROTA. Esta vez, la Sombra ha conseguido vencerte.";
            }

            SeleccionarBoton(botonReiniciar);
        }
    }

    private void SeleccionarPalabra(TipoPalabra tipo)
    {
        if (MenuPausa.EstaPausado)
            return;

        if (gestorCombate.CombateTerminado || esperandoDialogo || prologoActivo ||
        encuentroActivo)
            return;

        ultimaPalabra = tipo;

        DatosPalabra palabra = ObtenerDatosPalabra(tipo);

        if (palabra == null)
            return;

        DatosAfirmacion afirmacion = sombra.AfirmacionActual;

        palabraFueEfectiva = afirmacion != null &&
        tipo == afirmacion.palabraEfectiva;

        if (tipo == TipoPalabra.Afirmar)
        {
            palabraFueEfectiva =
            sombra.EstadoActual == EstadoSombra.Vulnerabilidad;
        }

        int vidaAnterior = enemigo.VidaActual;

        gestorCombate.UsarPalabra(tipo);

        int danioRealizado = vidaAnterior - enemigo.VidaActual;

        if (danioRealizado > 0)
        {
            if (GestorAudio.Instancia != null)
            {
                GestorAudio.Instancia.ReproducirEfecto(sonidoAtaqueJugador);
            }

            textoDanio.text = "Daño recibido sombra: " + danioRealizado;
            textoDanio.gameObject.SetActive(true);
        }
        else
        {
            textoDanio.gameObject.SetActive(false);
        }

        if (tipo == TipoPalabra.Recordar || tipo == TipoPalabra.Cuestionar)
        {
            if (palabraFueEfectiva)
                respuestaSombra = sombra.ObtenerDialogoActual();
            else
                respuestaSombra = afirmacion != null &&
     afirmacion.dialogoResistencia != null
     ? afirmacion.dialogoResistencia.texto
     : "";
        }
        else
        {
            respuestaSombra = sombra.ObtenerDialogoActual();
        }

        string frase = palabraFueEfectiva ?
        palabra.fraseEfectiva :
        palabra.fraseNormal;

        MostrarDialogo("PROTAGONISTA", frase);

        esperandoDialogo = true;
        etapaDialogo = 0;

        ActivarBotonesPalabras(false);
        botonContinuar.gameObject.SetActive(true);

        ActualizarDatos();

        SeleccionarBoton(botonContinuar);
    }

    private void SeleccionarBoton(Button boton)
    {
        if (MenuPausa.EstaPausado)
            return;

        if (EventSystem.current != null &&
            boton != null &&
            boton.isActiveAndEnabled &&
            boton.IsInteractable())
        {
            EventSystem.current.SetSelectedGameObject(
                boton.gameObject
            );
        }
    }

    private void ActualizarNavegacionPalabras()
    {
        Button[] botones =
        {
        botonRecordar,
        botonCuestionar,
        botonAceptar,
        botonPerdonar,
        botonAfirmar
    };

        for (int i = 0; i < botones.Length; i++)
        {
            Navigation nav = botones[i].navigation;
            nav.mode = Navigation.Mode.Explicit;

            Button anterior = null;
            Button siguiente = null;

            for (int j = i - 1; j >= 0; j--)
            {
                if (botones[j].IsInteractable())
                {
                    anterior = botones[j];
                    break;
                }
            }

            for (int j = i + 1; j < botones.Length; j++)
            {
                if (botones[j].IsInteractable())
                {
                    siguiente = botones[j];
                    break;
                }
            }

            nav.selectOnLeft = anterior;
            nav.selectOnUp = anterior;
            nav.selectOnRight = siguiente;
            nav.selectOnDown = siguiente;

            botones[i].navigation = nav;
        }
    }



    private void MostrarDialogo(string personaje, string mensaje)
    {
        textoDialogo.text = personaje + ": " + mensaje;

        if (personaje == "SOMBRA")
        {
            //fondoDialogo.color = colorSombra;
            textoDialogo.color = textoColorSombra;
        }
        else if (personaje == "PROTAGONISTA")
        {
            // fondoDialogo.color = colorProtagonista;
            textoDialogo.color = textoColorProtagonista;
        }
    }

    private void ContinuarDialogo()
    {
        if (MenuPausa.EstaPausado)
            return;

        if (finalActivo)
        {
            ContinuarFinal();
            return;
        }

        if (encuentroActivo)
        {
            ContinuarEncuentro();
            return;
        }

        if (!esperandoDialogo)
            return;

        etapaDialogo++;

        if (etapaDialogo == 1)
        {
            MostrarDialogo("SOMBRA", respuestaSombra);
        }
        else if (etapaDialogo == 2)
        {
            if (!gestorCombate.CombateTerminado)
            {
                gestorCombate.TurnoEnemigo();

                if (GestorAudio.Instancia != null)
                {
                    GestorAudio.Instancia.ReproducirEfecto(sonidoAtaqueEnemigo);
                }

                MostrarDialogo("SOMBRA", frasesAtaqueSombra[indiceFraseAtaque]);

                indiceFraseAtaque++;

                if (indiceFraseAtaque >= frasesAtaqueSombra.Length)
                {
                    indiceFraseAtaque = 0;
                }
            }

            ActualizarDatos();
        }
        else
        {
            esperandoDialogo = false;

            botonContinuar.gameObject.SetActive(false);

            if (gestorCombate.CombateTerminado)
            {
                IniciarFinal();
            }
            else
            {
                MostrarDialogo("SOMBRA", sombra.ObtenerDialogoActual());

                textoDanio.gameObject.SetActive(false);

                ActivarBotonesPalabras(true);
            }
        }
    }

    private void ActualizarDatos()
    {
        textoVida.text = jugador.VidaActual + " / " + jugador.VidaMaxima;
        barraVida.value = jugador.VidaActual;
        textoEstado.text = "Estado Sombra: " + sombra.EstadoActual.ToString();

        ActualizarUsos();
    }

    private void ActivarBotonesPalabras(bool activar)
    {
        botonRecordar.interactable = activar;
        botonCuestionar.interactable = activar;
        botonAfirmar.interactable = activar;

        botonAceptar.interactable =
            activar && gestorCombate.UsosAceptar > 0;

        botonPerdonar.interactable =
            activar && gestorCombate.UsosPerdonar > 0;

        if (activar)
        {
            ActualizarNavegacionPalabras();
            SeleccionarBoton(botonRecordar);
        }
    }

    private DatosPalabra ObtenerDatosPalabra(TipoPalabra tipo)
    {
        switch (tipo)
        {
            case TipoPalabra.Recordar:
                return recordarDatos;

            case TipoPalabra.Cuestionar:
                return cuestionarDatos;

            case TipoPalabra.Aceptar:
                return aceptarDatos;

            case TipoPalabra.Perdonar:
                return perdonarDatos;

            case TipoPalabra.Afirmar:
                return afirmarDatos;

            default:
                return null;
        }
    }

    private void ReiniciarCombate()
    {
        if (MenuPausa.EstaPausado)
            return;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void ActualizarUsos()
    {
        textoBotonAceptar.text =
        "ACEPTAR\nUsos: " + gestorCombate.UsosAceptar + "/3";

        textoBotonPerdonar.text =
        "PERDONAR\nUsos: " + gestorCombate.UsosPerdonar + "/3";
    }

}
