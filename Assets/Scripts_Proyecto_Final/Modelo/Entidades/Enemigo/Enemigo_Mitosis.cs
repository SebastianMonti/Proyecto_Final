using System;
using System.Collections.Generic;
using UnityEngine;

public class Enemigo_Mitosis : Enemigo
{
    // Lo asigna Prueba.cs: avisa a la ronda que nació un enemigo nuevo
    public static Action<Enemigo> Registrador;

    const int GENERACION_MAXIMA = 2;
    static readonly int[] VIDA = { 30, 16, 8 };
    static readonly int[] MONEDAS = { 0, 0, 2 };
    static readonly float[] ESCALA = { 1f, 0.75f, 0.55f };

    protected Presentador_Enemigo_Mitosis presentador;
    private readonly int generacion;
    private bool dividido;

    public int Generacion => generacion;
    public float Escala => ESCALA[generacion];

    public Enemigo_Mitosis(
        Celda celdaInicial,
        Tablero tablero,
        Generador_Monedas generadorMonedas,
        Controlador_Entidades controladorEntidades)
        : this(celdaInicial, tablero, generadorMonedas, controladorEntidades, 0) { }

    private Enemigo_Mitosis(
        Celda celdaInicial,
        Tablero tablero,
        Generador_Monedas generadorMonedas,
        Controlador_Entidades controladorEntidades,
        int generacion)
    {
        this.generacion = generacion;
        Puntos_de_Vida = VIDA[generacion];

        celda_actual = celdaInicial;
        celda_actual.Establecer_Entidad(this);

        this.tablero = tablero;
        this.generador_monedas = generadorMonedas;
        this.controlador_entidades = controladorEntidades;

        presentador = new Presentador_Enemigo_Mitosis(this);
        presentador.dibujar(celda_actual.Obtener_Posicion_X(), celda_actual.Obtener_Posicion_Z());

        Lista_Monedas = new List<Moneda>();
        for (int i = 0; i < MONEDAS[generacion]; i++)
        {
            Lista_Monedas.Add(new Moneda_Cobre());
        }
    }

    public override void Decrementar_Vida(int Danio_Recibido)
    {
        // La limpieza de fin de ronda mata con int.MaxValue: ahí NO se divide
        bool esLimpieza = Danio_Recibido == int.MaxValue;
        bool morira = Puntos_de_Vida - Danio_Recibido <= 0;

        // Los hijos se crean ANTES de morir, para que la ronda nunca vea "sin enemigos"
        if (morira && !esLimpieza && !dividido && generacion < GENERACION_MAXIMA)
        {
            dividido = true;
            Dividirse();
        }

        base.Decrementar_Vida(Danio_Recibido);
        Debug.Log($"Enemigo_Mitosis (gen {generacion}) recibió {Danio_Recibido} de daño. Vida actual: {Puntos_de_Vida}");

        if (Puntos_de_Vida <= 0)
        {
            presentador.EliminarEntidad();
        }
    }

    private void Dividirse()
    {
        List<Celda> vecinas = tablero.Obtener_Celdas_Vecinas(celda_actual);
        if (vecinas == null) return;

        int creados = 0;
        foreach (Celda celda in vecinas)
        {
            if (creados >= 2) break;
            if (celda.Hay_Enemigo() || celda.Hay_Pozo()) continue;

            Enemigo_Mitosis hijo = new Enemigo_Mitosis(
                celda, tablero, generador_monedas, controlador_entidades, generacion + 1);

            Registrador?.Invoke(hijo);
            creados++;
        }
    }

    public override void Dibujar(int Pos_X, int Pos_Z)
    {
        presentador.dibujar(Pos_X, Pos_Z);
    }
}