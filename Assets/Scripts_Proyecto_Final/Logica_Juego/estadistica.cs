using System;

public class Estadisticas
{
    public int radio;
    public int daño;
    public float tiempo_extra;
    public float velocidad; // Tiempo de enfriamiento (cooldown) entre explosiones
    public float Suerte;
    public int monedas_actuales;

    private int nivel_radio = 1;
    private int costo_radio = 20;

    private int nivel_daño = 1;
    private int costo_daño = 25;

    private int nivel_tiempo = 1;
    private int costo_tiempo = 30;

    private int nivel_velocidad = 1;
    private int costo_velocidad = 35;

    private int nivel_suerte = 1;
    private int costo_suerte = 40;

    public Estadisticas()
    {
        // Valores base iniciales para arrancar una partida nueva (Ronda 1)
        this.radio = 1;
        this.daño = 10;
        this.tiempo_extra = 0f;
        this.velocidad = 2.0f;
        this.Suerte = 0.05f;
        this.monedas_actuales = 0;
    }


public void Sumar_Monedas(int cantidad)
    {
        monedas_actuales += cantidad;
    }

 

    public int Obtener_Radio() => radio;
    public int Obtener_Daño() => daño;
    public float Obtener_Tiempo() => velocidad; // Cooldown usado por Controlador_Explosiones
    public float Obtener_Tiempo_Extra() => tiempo_extra;
    public float Obtener_Suerte() => Suerte;
    public int Obtener_Monedas() => monedas_actuales;

    public int Obtener_Costo_Radio() => costo_radio;
    public int Obtener_Costo_Daño() => costo_daño;
    public int Obtener_Costo_Tiempo() => costo_tiempo;
    public int Obtener_Costo_Velocidad() => costo_velocidad;
    public int Obtener_Costo_Suerte() => costo_suerte;
}

   