using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Nueva Pregunta", menuName = "Quiz/Pregunta")]
public class QuizQuestion : ScriptableObject
{
    public string pregunta;
    public List<string> respuestas;
    public int indiceRespuestaCorrecta;
}