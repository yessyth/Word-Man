using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Nueva Categoria", menuName = "Quiz/Categoria")]
public class QuizCategory : ScriptableObject
{
    public string nombreCategoria;
    public List<QuizQuestion> preguntas;
}