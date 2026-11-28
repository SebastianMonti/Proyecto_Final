using System.Collections.Generic;
using UnityEngine;

public class Vista_Tablero : MonoBehaviour
{
    [Header("Prefabs en Resources")]
    [SerializeField] private string rutaPrefabPar = "Baldosa_Par";
    [SerializeField] private string rutaPrefabImpar = "Baldosa_Impar";
    [SerializeField] private string rutaPrefabBorde = "Borde_Tablero";
    [SerializeField] private bool incluirBorde = false;

    private readonly List<GameObject> elementosInstanciados = new List<GameObject>();

    public void Dibujar(Tablero tablero)
    {
        if (tablero == null) return;

        LimpiarTablero();

        GameObject prefabPar = Resources.Load<GameObject>(rutaPrefabPar);
        GameObject prefabImpar = Resources.Load<GameObject>(rutaPrefabImpar);
        GameObject prefabBorde = incluirBorde ? Resources.Load<GameObject>(rutaPrefabBorde) : null;

        if (prefabPar == null)
        {
            Debug.LogError($"Vista_Tablero: no se encontró Resources/{rutaPrefabPar}");
            return;
        }
        if (prefabImpar == null) prefabImpar = prefabPar;

        List<Celda> celdas = tablero.Obtener_Todas_Las_Celdas();

        foreach (Celda celda in celdas)
        {
            int x = celda.Obtener_Posicion_X();
            int z = celda.Obtener_Posicion_Z();

            bool esPar = (x + z) % 2 == 0;
            GameObject prefab = esPar ? prefabPar : prefabImpar;

            GameObject baldosa = Instantiate(prefab, transform);
            baldosa.name = $"Baldosa_{x}_{z}";
            baldosa.transform.localPosition = new Vector3(x, 0f, z);
            baldosa.isStatic = true;

            elementosInstanciados.Add(baldosa);
        }

        if (prefabBorde != null)
        {
            int anchoX = tablero.Obtener_Ancho_X();
            int anchoZ = tablero.Obtener_Ancho_Z();

            for (int x = -1; x <= anchoX; x++)
            {
                InstanciarBorde(prefabBorde, x, -1);
                InstanciarBorde(prefabBorde, x, anchoZ);
            }
            for (int z = 0; z < anchoZ; z++)
            {
                InstanciarBorde(prefabBorde, -1, z);
                InstanciarBorde(prefabBorde, anchoX, z);
            }
        }
    }

    private void InstanciarBorde(GameObject prefab, int x, int z)
    {
        GameObject borde = Instantiate(prefab, transform);
        borde.name = $"Borde_{x}_{z}";
        borde.transform.localPosition = new Vector3(x, 0f, z);
        borde.isStatic = true;
        elementosInstanciados.Add(borde);
    }

    public void LimpiarTablero()
    {
        for (int i = 0; i < elementosInstanciados.Count; i++)
        {
            if (elementosInstanciados[i] != null)
            {
                Destroy(elementosInstanciados[i]);
            }
        }
        elementosInstanciados.Clear();
    }
}