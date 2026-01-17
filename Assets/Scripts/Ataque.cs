using UnityEngine;
using System;

[Serializable]
public class Ataque
{
    public TipoDeAtaque tipoDeAtaque;
    public string nombreAtaque;
    public int candidadDaño;
    public Transform controladorAtaque;
    public string stringAnimacion;
    public float radioAtaque;
    public Vector2 dimensionesCaja;
}
