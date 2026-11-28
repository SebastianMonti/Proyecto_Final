using UnityEngine;

public class Presentador_Enemigo_Mitosis : Presentador_Enemigo
{
    public Presentador_Enemigo_Mitosis(Enemigo ene) : base(ene)
    {
        Enemigo_Mitosis mitosis = ene as Enemigo_Mitosis;

        GameObject go = new GameObject("Enemigo_Mitosis_Obj");
        Vista_Enemigo_Mitosis vista = go.AddComponent<Vista_Enemigo_Mitosis>();
        vista.Conectar_Presentador(this);
        vista.Establecer_Escala(mitosis != null ? mitosis.Escala : 1f);
        this.vista_enemigo = vista;
    }

    public override void Mover()
    {
        Celda nuevaCelda = enemigo.Mover();

        if (nuevaCelda != null && vista_enemigo != null)
        {
            vista_enemigo.Mover(nuevaCelda.Obtener_Posicion_X(), nuevaCelda.Obtener_Posicion_Z());
        }
    }

    public override void dibujar(int PosX, int PosZ)
    {
        Celda celdaActual = enemigo.Obtener_Celda_Actual();

        if (celdaActual != null && vista_enemigo != null)
        {
            vista_enemigo.Dibujar(celdaActual.Obtener_Posicion_X(), celdaActual.Obtener_Posicion_Z());
        }
    }

    public override void EliminarEntidad()
    {
        if (vista_enemigo != null)
        {
            vista_enemigo.Eliminar();
        }
    }
}