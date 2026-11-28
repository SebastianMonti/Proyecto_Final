using System.Collections.Generic;
using UnityEngine;

public class Pozo : Entidad
{
    private static readonly Queue<Pozo> pozosActivos = new Queue<Pozo>();

    private float Duracion_Pozo;
    private Celda celdaOcupada;
    private bool estaEliminado;

    public Pozo()
    {
        Duracion_Pozo = 5f;
        this.entidade = new Presentador_Pozo(this);
    }

    public static void Establecer_Pozo(Celda celda)
    {
        if (celda == null || !celda.Esta_Libre())
            return;

        Pozo nuevoPozo = new Pozo();
        nuevoPozo.celdaOcupada = celda;
        celda.Establecer_Entidad(nuevoPozo);
        pozosActivos.Enqueue(nuevoPozo);

        nuevoPozo.Dibujar(celda.Obtener_Posicion_X(), celda.Obtener_Posicion_Z());
    }

    public static void Eliminar_Pozo_Mas_Antiguo()
    {
        while (pozosActivos.Count > 0)
        {
            Pozo masAntiguo = pozosActivos.Dequeue();
            if (masAntiguo != null && !masAntiguo.estaEliminado)
            {
                masAntiguo.Eliminar_Instancia();
                break;
            }
        }
    }

    private void Eliminar_Instancia()
    {
        if (estaEliminado) return;
        estaEliminado = true;

        if (celdaOcupada != null)
        {
            celdaOcupada.Quitar_Entidad(this);
            celdaOcupada = null;
        }

        if (entidade != null)
        {
            entidade.EliminarEntidad();
        }
    }

    public float Obtener_Duracion()
    {
        return Duracion_Pozo;
    }

    public bool Verificar_Tipo_Entidad(Celda c)
    {
        return c != null && c.Hay_Pozo();
    }

    public override void Dibujar(int Pos_X, int Pos_Z)
    {
        if (entidade != null)
        {
            entidade.dibujar(Pos_X, Pos_Z);
        }
    }
}