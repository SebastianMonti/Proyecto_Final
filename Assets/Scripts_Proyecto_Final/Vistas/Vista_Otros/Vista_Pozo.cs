using UnityEngine;

public class Vista_Pozo : Vista_Entidades
{
    private GameObject referenciaVisual;
    private Presentador_Pozo presentador;
    private float duracionVisual = 5f;
    private float tiempoTranscurrido;
    private bool activo;
    private bool yaNotificoVencimiento;

    public void Conectar_Presentador(Presentador_Pozo presentador)
    {
        this.presentador = presentador;
    }

    public void Configurar_Duracion(float duracion)
    {
        duracionVisual = Mathf.Max(0.1f, duracion);
    }

    private void Awake()
    {
        GameObject prefab = Resources.Load<GameObject>("Pozo");

        if (prefab != null)
        {
            referenciaVisual = Instantiate(prefab, transform);
        }
        else
        {
            referenciaVisual = GameObject.CreatePrimitive(PrimitiveType.Cube);
            referenciaVisual.transform.SetParent(transform);
            referenciaVisual.transform.localScale = new Vector3(0.9f, 0.35f, 0.9f);
            Destroy(referenciaVisual.GetComponent<Collider>());
            referenciaVisual.GetComponent<Renderer>().material.color = new Color(1f, 0.55f, 0.1f);
        }

        referenciaVisual.transform.localPosition = Vector3.zero;
    }

    public void Dibujar(int posX, int posZ)
    {
        transform.position = new Vector3(posX, 0f, posZ);
        tiempoTranscurrido = 0f;
        yaNotificoVencimiento = false;
        activo = true;
    }

    private void Update()
    {
        if (!activo || yaNotificoVencimiento) return;

        tiempoTranscurrido += Time.deltaTime;
        if (tiempoTranscurrido >= duracionVisual)
        {
            yaNotificoVencimiento = true;
            activo = false;

            if (presentador != null)
            {
                presentador.Notificar_Tiempo_Agotado();
            }
        }
    }

    public override void Mover(int posX, int posZ)
    {
        // El pozo no se mueve
    }

    public override void Eliminar()
    {
        activo = false;
        if (this != null && gameObject != null)
        {
            Destroy(gameObject);
        }
    }
}
