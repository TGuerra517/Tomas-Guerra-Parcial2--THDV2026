using UnityEngine;

public class CamaraCarrera : MonoBehaviour
{
    [SerializeField] private Transform jugador;
    [SerializeField] private float altura = 25f;

    void LateUpdate()
    {
        if (jugador == null)
            return;

        transform.position = new Vector3(
            jugador.position.x,
            jugador.position.y + altura,
            jugador.position.z
        );
    }
}
