using UnityEngine;

public class CheckpointCarrera : MonoBehaviour
{
    [SerializeField] private int numeroCheckpoint;
    [SerializeField] private GestorCarrera gestorCarrera;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        bool checkpointValido =
            gestorCarrera.RegistrarCheckpoint(numeroCheckpoint);

        if (checkpointValido)
        {
            RecuperacionVehiculo recuperacion =
                other.GetComponent<RecuperacionVehiculo>();

            if (recuperacion != null)
            {
                recuperacion.ActualizarPuntoRecuperacion(
                    transform
                );
            }
        }
    }
}