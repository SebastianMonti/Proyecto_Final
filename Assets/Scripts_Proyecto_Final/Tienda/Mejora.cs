using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public abstract class Mejora
{
    public abstract string Nombre { get; }
    protected abstract int Precio_Base { get; }

    public int Nivel { get; private set; }

    public int Precio => (int)Math.Round(Precio_Base * Math.Pow(1.5, Nivel));

    public void Subir_Nivel(Estadisticas stats)
    {
        Nivel++;
        Aplicar_Efecto(stats);
    }

    public void Restaurar(int nivel, Estadisticas stats)
    {
        for (int i = 0; i < nivel; i++) Subir_Nivel(stats);
    }

    protected abstract void Aplicar_Efecto(Estadisticas stats);
}