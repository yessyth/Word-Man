using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using System;
using System.Collections;

public class QuizPanel : MonoBehaviour
{
    public TextMeshProUGUI preguntaText;
    public List<Button> botonesRespuesta;
    public Color colorCorrecto = Color.green;
    public Color colorIncorrecto = Color.red;
    public float delayAntesDeCerrar = 1.5f;

    private Action<bool> onRespuestaSeleccionada;
    private int indiceCorrecto;
    private List<ColorBlock> originalButtonColors = new List<ColorBlock>();

    private void Awake()
    {
        foreach (var boton in botonesRespuesta)
        {
            originalButtonColors.Add(boton.colors);
        }
    }

    public void MostrarPregunta(QuizQuestion pregunta, Action<bool> callback)
    {
        gameObject.SetActive(true);
        Time.timeScale = 0f;

        this.onRespuestaSeleccionada = callback;
        this.indiceCorrecto = pregunta.indiceRespuestaCorrecta;
        preguntaText.text = pregunta.pregunta;

        for (int i = 0; i < botonesRespuesta.Count; i++)
        {
            botonesRespuesta[i].interactable = true;
            botonesRespuesta[i].colors = originalButtonColors[i];

            botonesRespuesta[i].GetComponentInChildren<TextMeshProUGUI>().text = pregunta.respuestas[i];
            int buttonIndex = i;
            botonesRespuesta[i].onClick.RemoveAllListeners();
            botonesRespuesta[i].onClick.AddListener(() => SeleccionarRespuesta(buttonIndex));
        }
    }

    private void SeleccionarRespuesta(int indexSeleccionado)
    {
        foreach (var boton in botonesRespuesta)
        {
            boton.interactable = false;
        }

        bool esCorrecta = (indexSeleccionado == indiceCorrecto);

        ColorBlock newColors = botonesRespuesta[indexSeleccionado].colors;
        newColors.disabledColor = esCorrecta ? colorCorrecto : colorIncorrecto;
        botonesRespuesta[indexSeleccionado].colors = newColors;

        if (esCorrecta)
        {
            if (SoundManager.Instance != null && SoundManager.Instance.quizCorrectSound != null)
            {
                SoundManager.Instance.PlayOneShot(SoundManager.Instance.quizCorrectSound);
            }
        }
        else
        {
            if (SoundManager.Instance != null && SoundManager.Instance.quizIncorrectSound != null)
            {
                SoundManager.Instance.PlayOneShot(SoundManager.Instance.quizIncorrectSound);
            }
            ColorBlock correctButtonColors = botonesRespuesta[indiceCorrecto].colors;
            correctButtonColors.disabledColor = colorCorrecto;
            botonesRespuesta[indiceCorrecto].colors = correctButtonColors;
        }

        StartCoroutine(CerrarPanelDespuesDeDelay(esCorrecta));
    }

    private IEnumerator CerrarPanelDespuesDeDelay(bool esCorrecta)
    {
        yield return new WaitForSecondsRealtime(delayAntesDeCerrar);

        Time.timeScale = 1f;
        gameObject.SetActive(false);
        onRespuestaSeleccionada?.Invoke(esCorrecta);
    }
}