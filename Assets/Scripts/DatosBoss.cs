using UnityEngine;

[CreateAssetMenu(fileName = "NuevoBoss", menuName = "SteamBorg/Datos de Boss")]
public class DatosBoss : ScriptableObject
{
    public string nombreBoss;
    public string textoProbabilidadUno;
    public string textoProbabilidadDos;
    public Color colorProbabilidadUno;
    public Color colorProbabilidadDos;
    public string nombreEscena; 
}