using UnityEngine;

public class GestorAudio : MonoBehaviour
{
    public static GestorAudio Instancia { get; private set; }

    [SerializeField] private AudioSource fuenteEfectos;

    private void Awake()
    {
        Instancia = this;
    }

    public void ReproducirEfecto(AudioClip sonido)
    {
        ReproducirEfecto(sonido, 1f);
    }

    public void ReproducirEfecto(AudioClip sonido, float volumen)
    {
        if (sonido != null && fuenteEfectos != null)
        {
            fuenteEfectos.PlayOneShot(sonido, volumen);
        }
    }
}