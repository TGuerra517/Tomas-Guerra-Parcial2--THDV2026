using UnityEngine;

[CreateAssetMenu(
    fileName = "NuevoVehiculo",
    menuName = "Into the Dark/Vehiculo"
)]
public class DatosVehiculo : ScriptableObject
{
    [Header("Movimiento")]
    public float velocidad = 10f;
    public float velocidadGiro = 150f;

    [Header("Recuperacion")]
    public float toleranciaFueraPista = 0.3f;
}
