using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PCombatCombo : MonoBehaviour
{
    private const string STRING_ANIMACION_ATAQUE = "Ataque";

    [Header("Referencias")]
    [SerializeField] private Animator animator;

    [SerializeField] private Ataque[] ataquesJugador;

    [Header("Ataque")]
    [SerializeField] private float tiempoEntreAtaques;
    [SerializeField] private float tiempoUltimoAtaque;
    [SerializeField] private float tiempoEntreDisparos = 3f;
    private float tiempoUltimoDisparo;

    [Header("Rango")]
    [SerializeField] private GameObject prefabProyectil;
    [SerializeField] private Transform puntoDisparo;

    [Header("Combo")]
    [SerializeField] private float ventanaDeCombo;
    [SerializeField] private float tiempoEntreCombos;
    [SerializeField] private float tiempoBufferEntrada = 0.25f;
    [SerializeField] private int indiceCombo = 0;

    private Queue<float> bufferEntradas = new();

    private Sb_InputSystem steamBorgActions;

    private void Awake()
    {
        steamBorgActions = new Sb_InputSystem();
        tiempoUltimoDisparo = Time.time - tiempoEntreDisparos;
    }

    private void OnEnable()
    {
        steamBorgActions.Gameplay.Enable();
        steamBorgActions.Gameplay.Attack.performed += AlPresionarAtaque;
        steamBorgActions.Gameplay.RangeAttack.performed += AlPresionarAtaqueRango;
    }

    private void OnDisable()
    {
        steamBorgActions.Gameplay.Attack.performed -= AlPresionarAtaque;
        steamBorgActions.Gameplay.RangeAttack.performed -= AlPresionarAtaqueRango;
        steamBorgActions.Gameplay.Disable();
    }

    private void AlPresionarAtaque(InputAction.CallbackContext context)
    {
        bufferEntradas.Enqueue(Time.time);
    }

    private void AlPresionarAtaqueRango(InputAction.CallbackContext context)
    {
        if (Time.time >= tiempoUltimoDisparo + tiempoEntreDisparos)
        {
            animator.SetTrigger("AtaqueRango");

            Instantiate(prefabProyectil, puntoDisparo.position, puntoDisparo.rotation);
            tiempoUltimoDisparo = Time.time;
        }
        else
        {
            float tiempoRestante = (tiempoUltimoDisparo + tiempoEntreDisparos) - Time.time;
            Debug.Log("Disparo en enfriamiento. Espera: " + tiempoRestante.ToString("F1") + "s");
        }
    }

    void Update()
    {
        while (bufferEntradas.Count > 0 && Time.time > bufferEntradas.Peek() + tiempoBufferEntrada){
            bufferEntradas.Dequeue();
        }

        if (bufferEntradas.Count > 0)
        {
            IntentarAtacar();
        }

        if (indiceCombo > 0 && Time.time > tiempoUltimoAtaque + ventanaDeCombo)
        {
            ResetearCombo();
        }
    }

    private void ResetearCombo()
    {
        indiceCombo = 0;
    }

    private void IntentarAtacar()
    {
        if (Time.time < tiempoUltimoAtaque + tiempoEntreAtaques){ return; }

        if (bufferEntradas.Count > 0)
        {
            bufferEntradas.Dequeue();
            Atacar();
        }
    }

    private void Atacar()
    {
        if (ataquesJugador == null || ataquesJugador.Length == 0) return;
        Ataque ataqueActual = ataquesJugador[indiceCombo];

        animator.SetTrigger(ataqueActual.stringAnimacion);

        tiempoUltimoAtaque = Time.time;

        Collider2D[] objetosTocados = ObtenerObjetosTocados(ataqueActual);

        foreach (Collider2D objeto in objetosTocados)
        {
            if (objeto.TryGetComponent(out Evida vidaEnemigo))
            {
                vidaEnemigo.TomarDaño(ataqueActual.candidadDaño);
            }
        }

        indiceCombo++;

        if (indiceCombo >= ataquesJugador.Length)
        {
            tiempoUltimoAtaque += tiempoEntreCombos;
            ResetearCombo();
        }
    }

    private static Collider2D[] ObtenerObjetosTocados(Ataque ataqueActual)
    {
        if (ataqueActual.controladorAtaque == null) return new Collider2D[0];
        Collider2D[] objetosTocados = ataqueActual.tipoDeAtaque switch
        {
            TipoDeAtaque.Caja => Physics2D.OverlapBoxAll(ataqueActual.controladorAtaque.position, ataqueActual.dimensionesCaja, 0f),
            TipoDeAtaque.Circulo => Physics2D.OverlapCircleAll(ataqueActual.controladorAtaque.position, ataqueActual.radioAtaque),
            _ => Physics2D.OverlapCircleAll(ataqueActual.controladorAtaque.position, ataqueActual.radioAtaque),
        };
        return objetosTocados;
    }

    private void OnDrawGizmos()
    {
        
        foreach (Ataque ataque in ataquesJugador)
        {
            switch (ataque.tipoDeAtaque)
            {
                case TipoDeAtaque.Caja:
                    Gizmos.color = Color.yellow;
                    Gizmos.DrawWireCube(ataque.controladorAtaque.position, ataque.dimensionesCaja);
                    break;
                case TipoDeAtaque.Circulo:
                    Gizmos.color = Color.green;
                    Gizmos.DrawWireSphere(ataque.controladorAtaque.position, ataque.radioAtaque);
                    break;
            }
        }

    }
    public float ObtenerProgresoDisparo()
    {
        return Mathf.Clamp01((Time.time - tiempoUltimoDisparo) / tiempoEntreDisparos);
    }
}
