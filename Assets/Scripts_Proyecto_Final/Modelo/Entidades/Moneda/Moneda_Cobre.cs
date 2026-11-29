public class Moneda_Cobre : Moneda
{
    private bool atrapada;

    public Moneda_Cobre()
    {
        valor_moneda = 10;
        atrapada = false;
        entidade = new Presentador_Moneda_Cobre();    
    }

    public override void Dibujar( int Pos_X, int Pos_Z)
    {
        entidade.dibujar(Pos_X, Pos_Z);
    }

    public override void Atrapada()
    {
        if (atrapada)
        {
            return;
        }

        atrapada = true;
        if (celda != null)
        {
            celda.Quitar_Entidad(this);
            celda = null;
        }

        entidade.EliminarEntidad();
    }
}