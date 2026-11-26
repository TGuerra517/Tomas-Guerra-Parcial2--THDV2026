using UnityEngine;

public enum TipoAfirmacion
{
    Absoluta,
    Desvalorizacion
}

[System.Serializable]
public class DatosAfirmacion
{
    [Header("Tipo de afirmacion")]
    public TipoAfirmacion tipoAfirmacion;

    [Header("Dialogos de la sombra")]
    public DatosDialogo dialogoConviccion;
    public DatosDialogo dialogoDuda;
    public DatosDialogo dialogoVulnerabilidad;

    [Header("Respuesta ante una palabra ineficaz")]
    public DatosDialogo dialogoResistencia;

    [Header("Palabra mas efectiva")]
    public TipoPalabra palabraEfectiva;
}
