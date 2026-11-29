
using UnityEngine;

public class Vista_Enemigo_Basico : Vista_Enemigo
{
    [SerializeField, Min(0.1f)] private float intervaloMovimiento = 0.7f;
    private Presentador_Enemigo_Basico presentador;
    private float tiempoAcumulado;

    public void Conectar_Presentador(Presentador_Enemigo_Basico presentador)
    {
        this.presentador = presentador
            ?? throw new System.ArgumentNullException(nameof(presentador));
    }

    public override void Dibujar(int posX, int posZ)
    {
        transform.position = new Vector3(posX, 0f, posZ);

             GameObject prefab = Resources.Load<GameObject>("Enemigo_Basico");
           

        if (prefab != null)
        {
            modeloVisual = Instantiate(prefab, transform);
        }
       
            modeloVisual.transform.localPosition = Vector3.zero;
        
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
