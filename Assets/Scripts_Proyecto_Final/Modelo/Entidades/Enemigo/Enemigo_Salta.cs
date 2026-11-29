using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class Enemigo_Salta : Enemigo
{
    const int VIDA = 25;
    const int PROBABILIDAD_AZAR = 30;   

    protected Presentador_Enemigo_Salta presentador;
    private readonly Personaje jugador;

    public Enemigo_Salta(
        Celda celdaInicial,
        Tablero tablero,
        Generador_Monedas generadorMonedas,
        Controlador_Entidades controladorEntidades,
        Personaje jugador)
    {
        Puntos_de_Vida = VIDA;
        celda_actual = celdaInicial;
        celda_actual.Establecer_Entidad(this);

        this.tablero = tablero;
        this.generador_monedas = generadorMonedas;
        this.controlador_entidades = controladorEntidades;
        this.jugador = jugador;

        presentador = new Presentador_Enemigo_Salta(this);
        presentador.dibujar(celda_actual.Obtener_Posicion_X(), celda_actual.Obtener_Posicion_Z());

        Lista_Monedas = new List<Moneda>();
        for (int i = 0; i < 4; i++)
        {
            Lista_Monedas.Add(new Moneda_Cobre());
            Lista_Monedas.Add(new Moneda_Plata());
            Lista_Monedas.Add(new Moneda_Oro());
        }
    }

    public override Celda Mover()
    {
        List<Celda> destinos = Obtener_Saltos_Validos();
        if (destinos.Count == 0) return celda_actual;

        Celda destino = Elegir_Destino(destinos);

        celda_actual.Quitar_Entidad(this);
        destino.Establecer_Entidad(this);
        celda_actual = destino;

        controlador_entidades.Chequear_Colision(this, celda_actual);
        return celda_actual;
    }

    private List<Celda> Obtener_Saltos_Validos()
    {
        int x0 = celda_actual.Obtener_Posicion_X();
        int z0 = celda_actual.Obtener_Posicion_Z();
        Celda celdaJugador = jugador?.Obtener_Celda_Actual();

        var alcanzadas = new HashSet<Celda> { celda_actual };
        var frontera = new List<Celda> { celda_actual };

        
        for (int paso = 0; paso < 3; paso++)
        {
            var siguiente = new List<Celda>();
            foreach (Celda c in frontera)
            {
                List<Celda> vecinas = tablero.Obtener_Celdas_Vecinas(c);
                if (vecinas == null) continue;

                foreach (Celda v in vecinas)
                {
                    if (alcanzadas.Add(v)) siguiente.Add(v);
                }
            }
            frontera = siguiente;
        }

        var resultado = new List<Celda>();
        foreach (Celda c in alcanzadas)
        {
            int dx = Math.Abs(c.Obtener_Posicion_X() - x0);
            int dz = Math.Abs(c.Obtener_Posicion_Z() - z0);
            bool esL = (dx == 1 && dz == 2) || (dx == 2 && dz == 1);

            if (esL && !c.Hay_Enemigo() && !c.Hay_Pozo() && c != celdaJugador)
            {
                resultado.Add(c);
            }
        }
        return resultado;
    }

    private Celda Elegir_Destino(List<Celda> destinos)
    {
        Celda celdaJugador = jugador?.Obtener_Celda_Actual();

        if (celdaJugador == null || rnd.Next(100) < PROBABILIDAD_AZAR)
        {
            return destinos[rnd.Next(destinos.Count)];
        }

        int jx = celdaJugador.Obtener_Posicion_X();
        int jz = celdaJugador.Obtener_Posicion_Z();
        int minDistancia = int.MaxValue;
        var mejores = new List<Celda>();

        foreach (Celda c in destinos)
        {
            int d = Math.Abs(c.Obtener_Posicion_X() - jx) + Math.Abs(c.Obtener_Posicion_Z() - jz);
            if (d < minDistancia) { minDistancia = d; mejores.Clear(); mejores.Add(c); }
            else if (d == minDistancia) { mejores.Add(c); }
        }
        return mejores[rnd.Next(mejores.Count)];
    }

    public override void Decrementar_Vida(int Danio_Recibido)
    {
        base.Decrementar_Vida(Danio_Recibido);
        Debug.Log($"Enemigo_Caballo recibi� {Danio_Recibido} de da�o. Vida actual: {Puntos_de_Vida}");

        if (Puntos_de_Vida <= 0)
        {
            presentador.EliminarEntidad();
        }
    }

    public override void Dibujar(int Pos_X, int Pos_Z)
    {
        presentador.dibujar(Pos_X, Pos_Z);
    }
}