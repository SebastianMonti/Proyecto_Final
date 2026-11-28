using System.Collections.Generic;
using UnityEngine;

public class Vista_Tablero : MonoBehaviour
{
    [Header("Prefabs en Resources")]
    [SerializeField] private string rutaPrefabPar = "Baldosa_Par";
    [SerializeField] private string rutaPrefabImpar = "Baldosa_Impar";
    [SerializeField] private string rutaPrefabBorde = "Borde_Tablero";
    [SerializeField] private bool incluirBorde = true;
    [SerializeField] private string rutaPrefabCalaveraCentral = "Calavera_Central";
    [SerializeField] private string rutaPrefabCalaveraCostado = "Calavera_Costado";
    [SerializeField] private string rutaPrefabEtiqueta = "Slot_Etiqueta";
    [SerializeField] private string rutaPrefabSeparador = "Separador";

    private readonly List<GameObject> elementosInstanciados = new List<GameObject>();

    public void Dibujar(Tablero tablero)
    {
        if (tablero == null) return;

        LimpiarTablero();

        GameObject prefabPar = Resources.Load<GameObject>(rutaPrefabPar);
        GameObject prefabImpar = Resources.Load<GameObject>(rutaPrefabImpar);
        GameObject prefabBorde = incluirBorde ? Resources.Load<GameObject>(rutaPrefabBorde) : null;

        GameObject Calavera_Central = Resources.Load<GameObject>(rutaPrefabCalaveraCentral);
        GameObject Calavera_Izquierda = Resources.Load<GameObject>(rutaPrefabCalaveraCostado);
        GameObject Calavera_Derecha = Resources.Load<GameObject>(rutaPrefabCalaveraCostado);

        GameObject Slot_Ronda = Resources.Load<GameObject>(rutaPrefabEtiqueta);
        GameObject Slot_Dinero = Resources.Load<GameObject>(rutaPrefabEtiqueta);
        GameObject Slot_Tiempo = Resources.Load<GameObject>(rutaPrefabEtiqueta);

        GameObject Separador = Resources.Load<GameObject>(rutaPrefabSeparador);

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

        //Logica de las etiquetas
        GameObject Etiqueta_Ronda = Instantiate(Slot_Ronda,transform) ;
        Etiqueta_Ronda.transform.localPosition = new Vector3(9.65f,0,20.3f) ;
        Etiqueta_Ronda.isStatic = true ;
        elementosInstanciados.Add(Etiqueta_Ronda) ;

        GameObject Etiqueta_Tiempo = Instantiate(Slot_Tiempo,transform) ;
        Etiqueta_Tiempo.transform.localPosition = new Vector3(16.65f,0,20.3f) ;
        Etiqueta_Tiempo.isStatic = true ;
        elementosInstanciados.Add(Etiqueta_Tiempo) ;

        GameObject Etiqueta_Dinero = Instantiate(Slot_Dinero,transform) ;
        Etiqueta_Dinero.transform.localPosition = new Vector3(2.65f,0,20.3f) ;
        Etiqueta_Dinero.isStatic = true ;
        elementosInstanciados.Add(Etiqueta_Dinero) ;

        GameObject Separador_1 = Instantiate(Separador,transform) ;
        Separador_1.transform.localPosition = new Vector3(6f,0,20.9f) ;
        Separador_1.isStatic = true ;
        elementosInstanciados.Add(Separador_1) ;

        GameObject Separador_2 = Instantiate(Separador,transform) ;
        Separador_2.transform.localPosition = new Vector3(13f,0,20.9f) ;
        Separador_2.isStatic = true ;
        elementosInstanciados.Add(Separador_2) ;

        GameObject Separador_3 = Instantiate(Separador,transform) ;
        Separador_3.transform.localPosition = new Vector3(20f,0,20.9f) ;
        Separador_3.isStatic = true ;
        elementosInstanciados.Add(Separador_3) ;

        GameObject Separador_4 = Instantiate(Separador,transform) ;
        Separador_4.transform.localPosition = new Vector3(-1f,0,20.9f) ;
        Separador_4.isStatic = true ;
        elementosInstanciados.Add(Separador_4) ;

        //

        GameObject calavera_izquierda = Instantiate(Calavera_Izquierda,transform) ;
        calavera_izquierda.transform.localPosition = new Vector3(18.5f,0,22.7f) ;
        calavera_izquierda.isStatic = true ;
        elementosInstanciados.Add(calavera_izquierda) ;

        GameObject calavera_derecha = Instantiate(Calavera_Derecha,transform) ;
        calavera_derecha.transform.localPosition = new Vector3(0.5f,0,22.7f) ;
        calavera_derecha.isStatic = true ;
        elementosInstanciados.Add(calavera_derecha) ;

        GameObject calavera_central = Instantiate(Calavera_Central,transform) ;
        calavera_central.transform.localPosition = new Vector3(9.5f,0,22.65f) ;
        calavera_central.isStatic = true ;
        elementosInstanciados.Add(calavera_central) ;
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