using System;
public abstract class Entidad
{   
    protected Celda celda;
    protected Presentador_Entidades entidade;

    public abstract void Dibujar(int Pos_X, int Pos_Z);

}