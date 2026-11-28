using UnityEngine;

public class Vista_Enemigo_Regenerador : Vista_Enemigo
{
    [SerializeField, Min(0.1f)] private float intervaloMovimiento = 0.7f;   // igual que el básico
    [SerializeField, Min(0.1f)] private float intervaloRegeneracion = 5f;   // cada cuántos segundos se cura

    private Presentador_Enemigo_Regenerador presentador;
    private float tiempoMovimiento;
    private float tiempoRegeneracion;

    public void Conectar_Presentador(Presentador_Enemigo_Regenerador presentador)
    {
        this.presentador = presentador
            ?? throw new System.ArgumentNullException(nameof(presentador));
    }

    public override void Dibujar(int posX, int posZ)
    {
        transform.position = new Vector3(posX, 0f, posZ);

        if (modeloVisual == null)
        {
            GameObject prefab = Resources.Load<GameObject>("Enemigo_Regenerador");

            if (prefab != null)
            {
                modeloVisual = Instantiate(prefab, transform);
            }
            else
            {
                Debug.LogWarning("No se encontró 'Enemigo_Regenerador' en Resources. Usando cápsula verde de respaldo.");
                modeloVisual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                modeloVisual.transform.SetParent(transform);
                modeloVisual.transform.localScale = new Vector3(0.7f, 0.7f, 0.7f);
                modeloVisual.GetComponent<Renderer>().material.color = Color.green;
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

        tiempoMovimiento += Time.deltaTime;
        if (tiempoMovimiento >= intervaloMovimiento)
        {
            tiempoMovimiento = 0f;
            presentador.Mover();
        }

        tiempoRegeneracion += Time.deltaTime;
        if (tiempoRegeneracion >= intervaloRegeneracion)
        {
            tiempoRegeneracion = 0f;
            presentador.Regenerar();
        }
    }

    public override void Eliminar()
    {
        Destroy(gameObject);
    }
}