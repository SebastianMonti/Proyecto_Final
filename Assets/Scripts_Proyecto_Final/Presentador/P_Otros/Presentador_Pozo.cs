using UnityEngine;

public class Presentador_Pozo : Presentador_Entidades
{
    private readonly Pozo modelo;
    private readonly Vista_Pozo vista;

    public Presentador_Pozo(Pozo modelo)
    {
        this.modelo = modelo;

        GameObject go = new GameObject("Pozo_Obj");
        this.vista = go.AddComponent<Vista_Pozo>();
        this.vista.Conectar_Presentador(this);

        if (modelo != null)
        {
            this.vista.Configurar_Duracion(modelo.Obtener_Duracion());
        }
    }

    public override void dibujar(int posX, int posZ)
    {
        if (vista != null)
        {
            vista.Dibujar(posX, posZ);
        }
    }

    public void Notificar_Tiempo_Agotado()
    {
        Pozo.Eliminar_Pozo_Mas_Antiguo();
    }

    public override void EliminarEntidad()
    {
        if (vista != null)
        {
            vista.Eliminar();
        }
    }
}
