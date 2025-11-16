using UnityEngine;
using UnityEngine.SceneManagement;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Header("Fuentes de Audio")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Clips de Música y Ambiente")]
    public AudioClip menuMusic;
    public AudioClip gameSiren;
    public AudioClip powerSiren;

    [Header("Clips de Efectos de Sonido")]
    public AudioClip wakaSound;
    public AudioClip eatGhostSound;
    public AudioClip deathSound;
    public AudioClip quizCorrectSound;
    public AudioClip quizIncorrectSound;

    private bool powerSirenActive = false;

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
        powerSirenActive = false;
        if (scene.name == "Caratula")
        {
            PlayMusic(menuMusic);
        }
        else if (scene.name.StartsWith("Pacman_Level") || scene.name == "ModoSupervivencia")
        {
            PlayMusic(gameSiren);
        }
    }

    private void PlayMusic(AudioClip clip)
    {
        if (musicSource.clip == clip && musicSource.isPlaying) return;
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlayOneShot(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }

    // --- ¡NUEVA FUNCIÓN MEJORADA PARA EL WAKA! ---
    public void PlayWakaSound()
    {
        // Si la fuente de SFX no está sonando, reproduce el clip.
        if (!sfxSource.isPlaying)
        {
            sfxSource.clip = wakaSound;
            sfxSource.Play();
        }
        // Si ya está sonando, no hacemos nada, dejamos que el sonido actual termine.
        // Esto evita el solapamiento abrupto y crea un ritmo más natural.
    }

    public void StartPowerSiren(float duration)
    {
        if (powerSirenActive) CancelInvoke(nameof(StopPowerSiren));

        powerSirenActive = true;
        musicSource.clip = powerSiren;
        musicSource.Play();

        Invoke(nameof(StopPowerSiren), duration);
    }

    private void StopPowerSiren()
    {
        powerSirenActive = false;
        PlayMusic(gameSiren);
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}