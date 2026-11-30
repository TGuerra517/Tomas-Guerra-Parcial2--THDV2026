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
}