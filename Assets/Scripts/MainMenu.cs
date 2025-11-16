using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;

public class MainMenu : MonoBehaviour
{
    public TMP_Dropdown categoryDropdown;
    public List<QuizCategory> categoriasDisponibles;

    public static int categoriaSeleccionadaIndex;

    void Start()
    {
        categoryDropdown.ClearOptions();
        List<string> options = new List<string>();
        foreach (var categoria in categoriasDisponibles)
        {
            options.Add(categoria.nombreCategoria);
        }
        categoryDropdown.AddOptions(options);
    }

    public void PlayGame()
    {
        categoriaSeleccionadaIndex = categoryDropdown.value;
        SceneManager.LoadScene("Pacman_Level1");
    }
}