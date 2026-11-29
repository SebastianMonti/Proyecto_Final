using System;
using System.Collections.Generic;

public class Generador_Monedas
{
    private Tablero tablero;
    private Random suerte;
    private Estadisticas estadisticas;


    private readonly List<Moneda> monedasActivas = new List<Moneda>();//para poder limpiar las q quedan activas

    public Generador_Monedas(
        Tablero tablero,
        Random suerte,
        Estadisticas estadisticas
       )
    {
        this.tablero = tablero;
        this.suerte = suerte;
        this.estadisticas = estadisticas;

    }

    public void Generar_Monedas(Celda Celda_Enemigo_Asesinado, Enemigo Enemigo_Asesinado)
    {
        if (Celda_Enemigo_Asesinado == null || Enemigo_Asesinado == null)
        {
            return;
        }

        List<Moneda> lista_monedas = Enemigo_Asesinado.Obtener_Lista_Monedas();

        Aplicar_Suerte(lista_monedas);

        foreach (Moneda m in lista_monedas)
        {
            Celda celda_libre = tablero.Obtener_Celda_Libre(Celda_Enemigo_Asesinado);

            if (celda_libre != null)
            {
                m.Ubicar_En_Celda(celda_libre);
                m.Dibujar(celda_libre.Obtener_Posicion_X(), celda_libre.Obtener_Posicion_Z());
                monedasActivas.Add(m);
            }
        }
    }

    private void Aplicar_Suerte(List<Moneda> monedas)
    {
        if (estadisticas == null || monedas == null || monedas.Count == 0)
        {
            return;
        }

        if (suerte.NextDouble() < estadisticas.Obtener_Suerte())
        {
            monedas.Add(new Moneda_Cobre());
        }
    }

    public void Limpiar_Monedas_Activas()
    {
        foreach (Moneda m in monedasActivas)
        {
            if (m == null) continue;
            m.Atrapada();
        }
        monedasActivas.Clear();
    }
}