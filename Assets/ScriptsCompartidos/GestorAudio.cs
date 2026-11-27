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
        if (sonido != null && fuenteEfectos != null)
        {
            fuenteEfectos.PlayOneShot(sonido);
        }
    }
}