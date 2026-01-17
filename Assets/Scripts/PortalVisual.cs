using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PortalVisual : MonoBehaviour
{
    [Header("Referencias UI")]
    [SerializeField] private TextMeshProUGUI txtNombre;
    [SerializeField] private TextMeshProUGUI txtProbabilidades;

    [Header("Configuración de Filtro")]
    [SerializeField] private LayerMask capaPlayer;

    private string escenaDestino;
    private bool playerEnRango = false;
    private Sb_InputSystem steamBorgActions;
    private Animator animator;

    private void Awake()
    {
        steamBorgActions = new Sb_InputSystem();
        animator = GetComponent<Animator>();
    }

    public void ConfigurarPortal(DatosBoss datos)
    {
        txtNombre.text = datos.nombreBoss;

        string hexColor1 = ColorUtility.ToHtmlStringRGB(datos.colorProbabilidadUno);
        string hexColor2 = ColorUtility.ToHtmlStringRGB(datos.colorProbabilidadDos);

        if (string.IsNullOrEmpty(datos.textoProbabilidadDos))
        {
            txtProbabilidades.text = $"<color=#{hexColor1}>{datos.textoProbabilidadUno}</color>";
        }
        else
        {
            txtProbabilidades.text = $"<color=#{hexColor1}>{datos.textoProbabilidadUno}</color>/" +
                                     $"<color=#{hexColor2}>{datos.textoProbabilidadDos}</color>";
        }

        escenaDestino = datos.nombreEscena;
    }
    private void OnEnable()
    {
        steamBorgActions.Gameplay.Enable();
        steamBorgActions.Gameplay.Portals.performed += IntentarViajar;
    }

    private void OnDisable()
    {
        steamBorgActions.Gameplay.Portals.performed -= IntentarViajar;
        steamBorgActions.Gameplay.Disable();
    }

    private void IntentarViajar(InputAction.CallbackContext context)
    {
        if (playerEnRango)
        {
            SceneManager.LoadScene(escenaDestino);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & capaPlayer) != 0)
        {
            playerEnRango = true;
            animator.SetTrigger("Activar");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & capaPlayer) != 0)
        {
            playerEnRango = false;
            animator.SetTrigger("Desactivar");
        }
    }
}