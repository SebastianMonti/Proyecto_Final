using System;

public interface IProveedor_Preguntas
{

    void Obtener(int dificultad, Action<Pregunta> alTerminar);
}