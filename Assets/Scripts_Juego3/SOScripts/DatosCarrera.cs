using UnityEngine;

[CreateAssetMenu(
    fileName = "NuevaCarrera",
    menuName = "Into the Dark/Carrera"
)]
public class DatosCarrera : ScriptableObject
{
    [Header("Configuracion de carrera")]
    public int vueltasTotales = 3;
    public int cantidadCheckpoints = 7;
    public float tiempoLimite = 120f;

    [Header("Dificultad progresiva")]
    [Range(0f, 1f)]
    public float incrementoVelocidadPorVuelta = 0.3f;

    [Range(0f, 1f)]
    public float incrementoGiroPorVuelta = 0.15f;

}