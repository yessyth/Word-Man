using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

[DefaultExecutionOrder(-100)]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public Ghost[] ghosts;
    public Pacman pacman;
    public Transform pellets;
    public GameObject gameOverPanel;
    public GameObject quizPanelPrefab;
    public List<QuizCategory> quizCategories;

    public int score { get; private set; }
    public int lives { get; private set; }

    private int ghostMultiplier = 1;
    private int currentLevel = 1;
    private List<QuizQuestion> preguntasDisponibles;
    private int categoriaActualIndex = -1;

    private QuizPanel activeQuizPanel;
    private Ghost ghostQueAtrapo;

    private enum QuizContext { None, PowerPellet, GhostCollision }
    private QuizContext currentQuizContext;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name.StartsWith("Pacman_Level") || scene.name == "ModoSupervivencia")
        {
            InitializeSceneReferences();
            if (currentLevel == 1)
            {
                NewGame();
            }
            else
            {
                NewRound();
            }
        }
        else if (scene.name == "Caratula")
        {
            currentLevel = 1;
            categoriaActualIndex = -1;
            if (preguntasDisponibles != null)
            {
                preguntasDisponibles.Clear();
            }
            if (gameOverPanel != null) gameOverPanel.SetActive(false);
            if (activeQuizPanel != null) Destroy(activeQuizPanel.gameObject);
        }
    }

    private void Update()
    {
        if (this.lives <= 0 && Input.anyKeyDown)
        {
            SceneManager.LoadScene("Caratula");
        }
    }

    private void InitializeSceneReferences()
    {
        pacman = FindObjectOfType<Pacman>();
        ghosts = FindObjectsOfType<Ghost>();
        pellets = GameObject.Find("Pellets").transform;

        var canvas = FindObjectOfType<Canvas>();
        if (canvas != null)
        {
            gameOverPanel = canvas.transform.Find("GameOverPanel").gameObject;
            var quizPanelObject = Instantiate(quizPanelPrefab, canvas.transform);
            activeQuizPanel = quizPanelObject.GetComponent<QuizPanel>();
            quizPanelObject.SetActive(false);
        }
    }

    private void NewGame()
    {
        SetScore(0);
        SetLives(3);
        NewRound();
    }

    private void NewRound()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        foreach (Transform pellet in this.pellets)
        {
            pellet.gameObject.SetActive(true);
        }

        ResetState();
    }

    private void ResetState()
    {
        ResetGhostMultiplier();

        for (int i = 0; i < this.ghosts.Length; i++)
        {
            this.ghosts[i].ResetState();
        }

        if (pacman != null)
        {
            this.pacman.ResetState();
        }
    }

    private void GameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        for (int i = 0; i < this.ghosts.Length; i++)
        {
            this.ghosts[i].gameObject.SetActive(false);
        }

        if (pacman != null)
        {
            this.pacman.gameObject.SetActive(false);
        }
    }

    private void SetScore(int newScore)
    {
        this.score = newScore;
    }

    private void SetLives(int newLives)
    {
        this.lives = newLives;
    }

    public void PacmanEaten(Ghost ghost)
    {
        this.ghostQueAtrapo = ghost;
        currentQuizContext = QuizContext.GhostCollision;
        StartQuiz();
    }

    public void PelletEaten(Pellet pellet)
    {
        pellet.gameObject.SetActive(false);
        SetScore(this.score + pellet.points);

        if (!HasRemainingPellets())
        {
            if (pacman != null)
            {
                pacman.gameObject.SetActive(false);
            }
            Invoke(nameof(LoadNextLevel), 3.0f);
        }
    }

    public void PowerPelletEaten(PowerPellet pellet)
    {
        PelletEaten(pellet);
        currentQuizContext = QuizContext.PowerPellet;
        StartQuiz();
    }

    private void StartQuiz()
    {
        if (quizCategories.Count == 0 || activeQuizPanel == null) return;

        if (categoriaActualIndex != MainMenu.categoriaSeleccionadaIndex || preguntasDisponibles == null || preguntasDisponibles.Count == 0)
        {
            categoriaActualIndex = MainMenu.categoriaSeleccionadaIndex;
            QuizCategory category = quizCategories[categoriaActualIndex];
            preguntasDisponibles = new List<QuizQuestion>(category.preguntas);
        }

        int randomIndex = Random.Range(0, preguntasDisponibles.Count);
        QuizQuestion question = preguntasDisponibles[randomIndex];
        preguntasDisponibles.RemoveAt(randomIndex);

        activeQuizPanel.MostrarPregunta(question, OnQuizResult);
    }

    private void OnQuizResult(bool esCorrecta)
    {
        if (currentQuizContext == QuizContext.PowerPellet)
        {
            if (esCorrecta)
            {
                if (SoundManager.Instance != null)
                {
                    SoundManager.Instance.StartPowerSiren(8f);
                }
                for (int i = 0; i < this.ghosts.Length; i++)
                {
                    this.ghosts[i].frightened.Enable(8f);
                }
                CancelInvoke(nameof(ResetGhostMultiplier));
                Invoke(nameof(ResetGhostMultiplier), 8f);
            }
        }
        else if (currentQuizContext == QuizContext.GhostCollision)
        {
            if (esCorrecta)
            {
                pacman.ResetState();
                ghostQueAtrapo.ResetState();
            }
            else
            {
                pacman.DeathSequence();
                SetLives(this.lives - 1);

                if (this.lives > 0)
                {
                    Invoke(nameof(ResetState), 3.0f);
                }
                else
                {
                    GameOver();
                }
            }
        }
        currentQuizContext = QuizContext.None;
    }

    public void GhostEaten(Ghost ghost)
    {
        if (SoundManager.Instance != null && SoundManager.Instance.eatGhostSound != null)
        {
            SoundManager.Instance.PlayOneShot(SoundManager.Instance.eatGhostSound);
        }
        int points = ghost.points * this.ghostMultiplier;
        SetScore(this.score + points);
        this.ghostMultiplier++;
    }

    private void LoadNextLevel()
    {
        currentLevel++;
        string sceneToLoad = "ModoSupervivencia";
        if (currentLevel == 2)
        {
            sceneToLoad = "Pacman_Level2";
        }
        SceneManager.LoadScene(sceneToLoad);
    }

    private bool HasRemainingPellets()
    {
        foreach (Transform pellet in this.pellets)
        {
            if (pellet.gameObject.activeSelf)
            {
                return true;
            }
        }
        return false;
    }

    private void ResetGhostMultiplier()
    {
        this.ghostMultiplier = 1;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}