public enum Estado_Trivia { Inactiva, Decidiendo, Cargando, Respondiendo, Resultado }

public class Controlador_Trivia
{
    readonly IProveedor_Preguntas proveedor;
    int dificultad;

    public Estado_Trivia Estado = Estado_Trivia.Inactiva;
    public int Ganancias;         
    public int GananciasFinales;   
    public bool Participo;
    public bool Acerto;
    public Pregunta Pregunta_Actual;

    public int Ajuste (){
        return GananciasFinales - Ganancias;
    }
    public Controlador_Trivia(IProveedor_Preguntas proveedor)
    {
        this.proveedor = proveedor;
    }

    public void Iniciar(int ganancias, int ronda)
    {
        Ganancias = ganancias;
        dificultad = ronda;                 
        Participo = false;
        Acerto = false;
        Pregunta_Actual = null;
        Estado = Estado_Trivia.Decidiendo; 
    }

    public void No_Participar()
    {
        Participo = false;
        GananciasFinales = Ganancias;
        Estado = Estado_Trivia.Resultado;
    }

    public void Participar()
    {
        if (Estado != Estado_Trivia.Decidiendo) return;
        Participo = true;
        Estado = Estado_Trivia.Cargando;
        proveedor.Obtener(dificultad, pregunta =>
        {
            if (pregunta == null)
            {
                Participo = false;
                GananciasFinales = Ganancias;
                Estado = Estado_Trivia.Resultado;
                return;
            }
            Pregunta_Actual = pregunta;
            Estado = Estado_Trivia.Respondiendo;
        });
    }

    public void Responder(int indice)
    {
        if (Estado != Estado_Trivia.Respondiendo) 
            return;
        Acerto = indice == Pregunta_Actual.correcta;
        GananciasFinales = Acerto ? Ganancias * 2 : Ganancias / 2;
        Estado = Estado_Trivia.Resultado;
    }

    public void Cerrar()
    {
        Estado = Estado_Trivia.Inactiva;
    }
}