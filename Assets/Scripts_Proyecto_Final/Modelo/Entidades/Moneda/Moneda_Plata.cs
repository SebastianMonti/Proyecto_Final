public class Moneda_Plata : Moneda
{
    private bool atrapada;

    public Moneda_Plata()
    {
        valor_moneda = 20;
        atrapada = false;
        entidade = new Presentador_Moneda_Plata();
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