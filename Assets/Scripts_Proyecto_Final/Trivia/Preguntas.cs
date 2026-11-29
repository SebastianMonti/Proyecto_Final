using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;



[Serializable]
public class Pregunta
{
    public string texto;
    public string[] opciones;
    public int correcta;      
    public int dificultad;    
}

[Serializable]
public class Lista_Preguntas
{
    public Pregunta[] preguntas;
}

