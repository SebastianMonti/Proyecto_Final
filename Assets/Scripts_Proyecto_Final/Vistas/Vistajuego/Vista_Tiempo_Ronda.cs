using TMPro;
using UnityEngine;

public class Vista_Tiempo_Ronda : MonoBehaviour
{
    [SerializeField] private GameObject panelHud;
    [SerializeField] private TMP_Text textoPlata;
    [SerializeField] private TMP_Text textoRonda;
    [SerializeField] private TMP_Text textoTiempo;

    public void Mostrar(bool visible)
    {
        if (panelHud != null)
        {
            panelHud.SetActive(visible);
        }
        else
        {
            gameObject.SetActive(visible);
        }
    }

    public void ActualizarPlata(int monedas)
    {
        if (textoPlata != null)
        {
            textoPlata.text = $"${monedas}";
        }
    }

    public void ActualizarRonda(int numeroRonda)
    {
        if (textoRonda != null)
        {
            string etiqueta = Servicio_Localizacion.Instancia != null
                ? Servicio_Localizacion.Instancia.Obtener("hud_ronda", numeroRonda)
                : $"RONDA:{numeroRonda}";
            textoRonda.text = etiqueta;
        }
    }

    public void ActualizarTiempo(int segundosRestantes)
    {
        if (textoTiempo != null)
        {
            int seg = Mathf.Max(0, segundosRestantes);
            string etiqueta = Servicio_Localizacion.Instancia != null
                ? Servicio_Localizacion.Instancia.Obtener("hud_tiempo", seg)
                : $"T:{seg}";
            textoTiempo.text = etiqueta;
        }
    }
}