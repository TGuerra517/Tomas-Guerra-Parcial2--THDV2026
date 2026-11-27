using UnityEngine;

public class PickupPensamiento : MonoBehaviour
{
    public DatosPensamiento pensamiento;
    public UIpensamiento interfaz;

    [SerializeField] private AudioClip sonidoPensamiento;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (GestorAudio.Instancia != null)
            {
                GestorAudio.Instancia.ReproducirEfecto(sonidoPensamiento);
            }

            interfaz.MostrarPensamiento(pensamiento);

            Destroy(gameObject);
        }
    }
}