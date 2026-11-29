
using UnityEngine;

public class Vista_Explosion : Vista_Entidades
{
    private GameObject referenciaVisual;
    private float duracionVisual = 0.25f;

    private void Awake()
    {
        GameObject prefab = Resources.Load<GameObject>("Explosion");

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
        Destroy(gameObject, duracionVisual);
    }

    public override void Mover(int posX, int posZ)
    {
       
    }

    public override void Eliminar()
    {
        if (this != null && gameObject != null)
        {
            Destroy(gameObject);
        }
    }
}
