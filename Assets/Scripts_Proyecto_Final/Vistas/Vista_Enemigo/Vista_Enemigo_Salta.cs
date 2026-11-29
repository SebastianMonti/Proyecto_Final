using UnityEngine;

public class Vista_Enemigo_Salta : Vista_Enemigo
{
    [SerializeField, Min(0.1f)] private float intervaloMovimiento = 1.6f;  
    [SerializeField] private float alturaSalto = 0.8f;
    [SerializeField, Min(0.05f)] private float duracionSalto = 0.4f;

    private Presentador_Enemigo_Salta presentador;
    private float tiempoAcumulado;
    private Vector3 origen;
    private Vector3 destino;
    private float progresoSalto = 1f;   

    public void Conectar_Presentador(Presentador_Enemigo_Salta presentador)
    {
        this.presentador = presentador;
    }

    public override void Dibujar(int posX, int posZ)
    {
        transform.position = new Vector3(posX, 0f, posZ);

        if (modeloVisual == null)
        {
            GameObject prefab = Resources.Load<GameObject>("Enemigo_Caballo");

            if (prefab != null)
            {
                modeloVisual = Instantiate(prefab, transform);
            }
            else
            {
                Debug.LogWarning("No se encontró 'Enemigo_Salto' en Resources. Usando circulo amarillo de respaldo.");
                modeloVisual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                modeloVisual.transform.SetParent(transform);
                modeloVisual.transform.localScale = new Vector3(0.7f, 0.7f, 0.7f);
                modeloVisual.GetComponent<Renderer>().material.color = Color.yellow;
            }

            modeloVisual.transform.localPosition = Vector3.zero;
        }
    }

    public override void Mover(int posX, int posZ)
    {
        if (modeloVisual == null)
        {
            Dibujar(posX, posZ);
            return;
        }

        origen = transform.position;
        destino = new Vector3(posX, 0f, posZ);
        progresoSalto = 0f;
    }

    private void Update()
    {
        if (presentador == null) return;

        if (progresoSalto < 1f)
        {
            progresoSalto += Time.deltaTime / duracionSalto;
            float t = Mathf.Clamp01(progresoSalto);
            Vector3 pos = Vector3.Lerp(origen, destino, t);
            pos.y = Mathf.Sin(t * Mathf.PI) * alturaSalto;
            transform.position = pos;
        }

        tiempoAcumulado += Time.deltaTime;
        if (tiempoAcumulado >= intervaloMovimiento)
        {
            tiempoAcumulado = 0f;
            presentador.Mover();
        }
    }

    public override void Eliminar()
    {
        Destroy(gameObject);
    }
}