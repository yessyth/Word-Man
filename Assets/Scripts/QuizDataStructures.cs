// Este archivo solo define la estructura, no se adjunta a ningún GameObject.
// Sirve para que Unity sepa cómo leer el archivo JSON.

[System.Serializable]
public class PreguntaJSON
{
    public string pregunta;
    public string[] respuestas; // Usamos un array para las 4 respuestas
    public int indiceRespuestaCorrecta;
}

[System.Serializable]
public class CategoriaJSON
{
    public string nombreCategoria;
    public PreguntaJSON[] preguntas;
}

[System.Serializable]
public class BancoDePreguntasJSON
{
    public CategoriaJSON[] categorias;
}