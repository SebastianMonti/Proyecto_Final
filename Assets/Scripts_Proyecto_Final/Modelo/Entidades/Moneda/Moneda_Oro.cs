public class Moneda_Oro  : Moneda
{
    private bool atrapada;

    public Moneda_Oro()
    {
        valor_moneda = 30;
        atrapada = false;
        entidade = new Presentador_Moneda_Oro();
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