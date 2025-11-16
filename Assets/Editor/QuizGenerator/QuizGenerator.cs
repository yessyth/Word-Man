using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;

public class QuizGenerator
{
    private static string jsonFilePath = "Assets/Editor/QuizGenerator/banco_de_preguntas.json";
    private static string questionsOutputPath = "Assets/QuizData/Questions";
    private static string categoriesOutputPath = "Assets/QuizData";

    [MenuItem("Wordman/Generar Banco de Preguntas")]
    public static void GenerateQuizAssets()
    {
        // Leer el archivo JSON
        string jsonString = File.ReadAllText(jsonFilePath);
        BancoDePreguntasJSON bancoDePreguntas = JsonUtility.FromJson<BancoDePreguntasJSON>(jsonString);

        if (bancoDePreguntas == null || bancoDePreguntas.categorias == null)
        {
            Debug.LogError("No se pudo leer el archivo JSON o no tiene el formato correcto.");
            return;
        }

        // Crear las carpetas de salida si no existen
        if (!Directory.Exists(questionsOutputPath))
        {
            Directory.CreateDirectory(questionsOutputPath);
        }
        if (!Directory.Exists(categoriesOutputPath))
        {
            Directory.CreateDirectory(categoriesOutputPath);
        }

        // Limpiar assets antiguos para evitar duplicados
        ClearOldAssets();

        foreach (var categoriaData in bancoDePreguntas.categorias)
        {
            // Crear el asset de la categoría
            QuizCategory categoriaAsset = ScriptableObject.CreateInstance<QuizCategory>();
            categoriaAsset.nombreCategoria = categoriaData.nombreCategoria;
            categoriaAsset.preguntas = new List<QuizQuestion>();

            // Crear una subcarpeta para las preguntas de esta categoría
            string categoryQuestionPath = Path.Combine(questionsOutputPath, categoriaData.nombreCategoria);
            if (!Directory.Exists(categoryQuestionPath))
            {
                Directory.CreateDirectory(categoryQuestionPath);
            }

            int questionCounter = 1;
            foreach (var preguntaData in categoriaData.preguntas)
            {
                // Crear el asset de la pregunta
                QuizQuestion preguntaAsset = ScriptableObject.CreateInstance<QuizQuestion>();
                preguntaAsset.pregunta = preguntaData.pregunta;
                preguntaAsset.respuestas = new List<string>(preguntaData.respuestas);
                preguntaAsset.indiceRespuestaCorrecta = preguntaData.indiceRespuestaCorrecta;

                // Guardar el asset de la pregunta en el disco
                string preguntaAssetName = $"Pregunta_{questionCounter++}.asset";
                AssetDatabase.CreateAsset(preguntaAsset, Path.Combine(categoryQuestionPath, preguntaAssetName));

                // Añadir la pregunta recién creada a la lista de la categoría
                categoriaAsset.preguntas.Add(preguntaAsset);
            }

            // Guardar el asset de la categoría en el disco
            string categoriaAssetName = $"{categoriaData.nombreCategoria}.asset";
            AssetDatabase.CreateAsset(categoriaAsset, Path.Combine(categoriesOutputPath, categoriaAssetName));
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("¡Banco de preguntas generado exitosamente!");
    }

    private static void ClearOldAssets()
    {
        if (Directory.Exists(categoriesOutputPath))
        {
            var dirInfo = new DirectoryInfo(categoriesOutputPath);
            foreach (var file in dirInfo.GetFiles("*.asset"))
            {
                File.Delete(file.FullName);
            }
        }
        if (Directory.Exists(questionsOutputPath))
        {
            Directory.Delete(questionsOutputPath, true);
        }
        AssetDatabase.Refresh();
    }
}