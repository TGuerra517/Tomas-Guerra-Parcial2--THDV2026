
using UnityEngine;

public class AudioCarrera : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private GestorCarrera gestorCarrera;
    [SerializeField] private AudioSource fuenteMusica;

    [Header("Musica")]
    [SerializeField] private AudioClip musicaNormal;
    [SerializeField] private AudioClip musicaUltimaVuelta;

    private bool musicaFinalActivada = false;
    private bool carreraIniciada = false;

    private void Start()
    {
        fuenteMusica.clip = musicaNormal;
    }

    private void Update()
    {
        if (gestorCarrera.CarreraFinalizada)
        {
            fuenteMusica.Stop();
            return;
        }

        if (!carreraIniciada)
        {
            if (Time.timeScale == 0f ||
                MenuPausa.EstaPausado)
                return;

            carreraIniciada = true;
        }

        if (gestorCarrera.VueltasTotales > 1 &&
            gestorCarrera.VueltaActual ==
            gestorCarrera.VueltasTotales &&
            !musicaFinalActivada &&
            musicaUltimaVuelta != null)
        {
            musicaFinalActivada = true;

            fuenteMusica.Stop();
            fuenteMusica.clip = musicaUltimaVuelta;
            fuenteMusica.Play();
        }

        if (!fuenteMusica.isPlaying)
        {
            fuenteMusica.Play();
        }
    }
}

