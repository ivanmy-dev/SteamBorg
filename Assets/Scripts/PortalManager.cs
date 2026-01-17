using System.Collections.Generic;
using UnityEngine;

public class PortalManager : MonoBehaviour
{
    [SerializeField] private List<DatosBoss> poolDeJefes;
    [SerializeField] private PortalVisual[] portalesFisicos;

    void Start()
    {
        SortearPortales();
    }

    public void SortearPortales()
    {
        List<DatosBoss> copiaPool = new List<DatosBoss>(poolDeJefes);

        for (int i = 0; i < portalesFisicos.Length; i++)
        {
            if (copiaPool.Count == 0) break;

            int randomIndex = Random.Range(0, copiaPool.Count);
            DatosBoss elegido = copiaPool[randomIndex];

            portalesFisicos[i].ConfigurarPortal(elegido);
            copiaPool.RemoveAt(randomIndex);
        }
    }
}