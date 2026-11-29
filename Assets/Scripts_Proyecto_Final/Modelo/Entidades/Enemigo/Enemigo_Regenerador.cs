using System;
using System.Collections.Generic;
using UnityEngine;

public class Enemigo_Regenerador : Enemigo
{
    const int VIDA_INICIAL = 30;
    const int CURACION = 1;          // vida que recupera cada vez

    protected Presentador_Enemigo_Regenerador presentador;
    private readonly int vidaMaxima;

    public Enemigo_Regenerador(
        Celda celdaInicial,
        Tablero tablero,
        Generador_Monedas generadorMonedas,
        Controlador_Entidades controladorEntidades)
    {
        Puntos_de_Vida = VIDA_INICIAL;
        vidaMaxima = VIDA_INICIAL;

        celda_actual = celdaInicial;
        celda_actual.Establecer_Entidad(this);

        this.tablero = tablero;
        this.generador_monedas = generadorMonedas;
        this.controlador_entidades = controladorEntidades;

        presentador = new Presentador_Enemigo_Regenerador(this);
        presentador.dibujar(celda_actual.Obtener_Posicion_X(), celda_actual.Obtener_Posicion_Z());

        Lista_Monedas = new List<Moneda>();
        for (int i = 0; i < 5; i++)
        {
            Lista_Monedas.Add(new Moneda_Cobre());
            Lista_Monedas.Add(new Moneda_Plata());
            Lista_Monedas.Add(new Moneda_Oro());
        }
    }
    public void Regenerar()
    {
        if (Puntos_de_Vida <= 0 || Puntos_de_Vida >= vidaMaxima) return;
        Puntos_de_Vida = Math.Min(Puntos_de_Vida + CURACION, vidaMaxima);
    }

    public override void Decrementar_Vida(int Danio_Recibido)
    {
        base.Decrementar_Vida(Danio_Recibido);
        Debug.Log($"Enemigo_Regenerador recibi� {Danio_Recibido} de da�o. Vida actual: {Puntos_de_Vida}");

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