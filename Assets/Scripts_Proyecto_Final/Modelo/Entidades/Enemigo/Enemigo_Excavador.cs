using System.Collections.Generic;
using UnityEngine;

public class Enemigo_Excavador : Enemigo
{
    protected Presentador_Enemigo_Excavador presentador;
    private int dirX = 0;
    private int dirZ = 0;

    public Enemigo_Excavador(
        Celda celdaInicial,
        Tablero tablero,
        Generador_Monedas generadorMonedas,
        Controlador_Entidades controladorEntidades)
    {
        Puntos_de_Vida = 40;
        celda_actual = celdaInicial;
        celda_actual.Establecer_Entidad(this);

        this.tablero = tablero;
        generador_monedas = generadorMonedas;
        controlador_entidades = controladorEntidades;

        presentador = new Presentador_Enemigo_Excavador(this);
        presentador.dibujar(celda_actual.Obtener_Posicion_X(), celda_actual.Obtener_Posicion_Z());

        Lista_Monedas = new List<Moneda>();
        for (int i = 0; i < 3; i++)
        {
            Lista_Monedas.Add(new Moneda_Cobre());
        }
    }

    public override void Decrementar_Vida(int Daño_Recibido)
    {
        base.Decrementar_Vida(Daño_Recibido);
        Debug.Log($"Enemigo_Excavador recibió {Daño_Recibido} de daño. Vida actual: {Puntos_de_Vida}");

        if (Puntos_de_Vida <= 0)
        {
            presentador.EliminarEntidad();
        }
    }

    public override void Dibujar(int Pos_X, int Pos_Z)
    {
        presentador.dibujar(Pos_X, Pos_Z);
    }

    public override Celda Mover()
    {
        if (celda_actual == null || tablero == null)
            return celda_actual;

        int actualX = celda_actual.Obtener_Posicion_X();
        int actualZ = celda_actual.Obtener_Posicion_Z();

        // Avanzar en linea recta, manteniendo la direccion actual
        if (dirX != 0 || dirZ != 0)
        {
            Celda siguiente = tablero.Obtener_Celda(actualX + dirX, actualZ + dirZ);
            if (siguiente != null && !EsCeldaBloqueada(siguiente))
            {
                AplicarMovimiento(siguiente);
                return celda_actual;
            }
        }

        // Si no puede seguir su direccion actual, que elija otra celda vecina
        List<Celda> vecinas = tablero.Obtener_Celdas_Vecinas(celda_actual);
        List<Celda> libres = new List<Celda>();

        foreach (Celda v in vecinas)
        {
            if (v != null && !EsCeldaBloqueada(v))
                libres.Add(v);
        }

        if (libres.Count > 0)
        {
            Celda elegida = libres[rnd.Next(libres.Count)];
            dirX = System.Math.Sign(elegida.Obtener_Posicion_X() - actualX);
            dirZ = System.Math.Sign(elegida.Obtener_Posicion_Z() - actualZ);
            AplicarMovimiento(elegida);
        }

        return celda_actual;
    }

    private bool EsCeldaBloqueada(Celda c)
    {
        return c.Hay_Enemigo() || c.Hay_Pozo();
    }

    private void AplicarMovimiento(Celda destino)
    {
        Celda celdaAnterior = celda_actual;

        celda_actual.Quitar_Entidad(this);
        destino.Establecer_Entidad(this);
        celda_actual = destino;

        if (celdaAnterior != null)
        {
            Pozo.Establecer_Pozo(celdaAnterior);
        }

        controlador_entidades.Chequear_Colision(this, celda_actual);
    }
}
