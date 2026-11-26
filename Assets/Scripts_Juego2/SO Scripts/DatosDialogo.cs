using UnityEngine;

[CreateAssetMenu(fileName = "NuevoDialogo",
    menuName = "Duelo Interior/Dialogo")]
public class DatosDialogo : ScriptableObject
{
    [TextArea(2, 4)]
    public string texto;
}
