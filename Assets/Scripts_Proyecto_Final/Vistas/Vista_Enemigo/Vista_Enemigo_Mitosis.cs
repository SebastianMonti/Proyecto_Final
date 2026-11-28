using UnityEngine;

public class Vista_Enemigo_Mitosis : Vista_Enemigo
{
    [SerializeField, Min(0.1f)] private float intervaloMovimiento = 0.7f;
    private Presentador_Enemigo_Mitosis presentador;
    private float tiempoAcumulado;
    private float escala = 1f;

    public void Conectar_Presentador(Presentador_Enemigo_Mitosis presentador)
    {
        this.presentador = presentador
            ?? throw new System.ArgumentNullException(nameof(presentador));
    }

    // Los hijos son más chicos y se mueven más rápido
    public void Establecer_Escala(float escala)
    {
        this.escala = escala;
        intervaloMovimiento = Mathf.Max(0.3f, intervaloMovimiento * escala);
    }

    public override void Dibujar(int posX, int posZ)
    {
        transform.position = new Vector3(posX, 0f, posZ);

        if (modeloVisual == null)
        {
            GameObject prefab = Resources.Load<GameObject>("Enemigo_Mitosis");

            if (prefab != null)
            {
                modeloVisual = Instantiate(prefab, transform);
                modeloVisual.transform.localScale = Vector3.one * escala;
            }
            else
            {
                Debug.LogWarning("No se encontró 'Enemigo_Mitosis' en Resources. Usando cápsula magenta de respaldo.");
                modeloVisual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                modeloVisual.transform.SetParent(transform);
                modeloVisual.transform.localScale = new Vector3(0.7f, 0.7f, 0.7f) * escala;
                modeloVisual.GetComponent<Renderer>().material.color = Color.magenta;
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

        transform.position = new Vector3(posX, 0f, posZ);
    }

    private void Update()
    {
        if (presentador == null) return;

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