using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class MenuPause : MonoBehaviour
{
    public static MenuPause Instancia { get; private set; }
    public static bool EstaPausado { get; private set; } = false;

    [Header("Painéis de Interface")]
    [SerializeField] private GameObject painelPause;
    [SerializeField] private GameObject painelOpcoes;

    [Header("Controle de Áudio")]
    [SerializeField] private Slider barraVolume;

    private List<VideoPlayer> videosPausados = new List<VideoPlayer>();

    void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        RetornarJogo();

        // Sempre inicia o jogo no volume máximo (1f = 100%)
        float volumeInicial = 1f;
        AplicarVolume(volumeInicial);

        if (barraVolume != null)
        {
            barraVolume.value = volumeInicial;
            barraVolume.onValueChanged.AddListener(AplicarVolume);
        }
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += AoCarregarCena;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= AoCarregarCena;
    }

    private void AoCarregarCena(Scene cena, LoadSceneMode modo)
    {
        RetornarJogo();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (EstaPausado)
            {
                if (painelOpcoes.activeSelf)
                    FecharOpcoes();
                else
                    RetornarJogo();
            }
            else
            {
                PausarJogo();
            }
        }
    }

    public void PausarJogo()
    {
        EstaPausado = true;
        painelPause.SetActive(true);
        painelOpcoes.SetActive(false);
        Time.timeScale = 0f;

        AudioListener.pause = true;

        videosPausados.Clear();
        VideoPlayer[] todosVideos = FindObjectsOfType<VideoPlayer>();
        foreach (VideoPlayer video in todosVideos)
        {
            if (video.isPlaying)
            {
                video.Pause();
                videosPausados.Add(video);
            }
        }
    }

    public void RetornarJogo()
    {
        EstaPausado = false;
        painelPause.SetActive(false);
        painelOpcoes.SetActive(false);
        Time.timeScale = 1f;

        AudioListener.pause = false;

        foreach (VideoPlayer video in videosPausados)
        {
            if (video != null)
            {
                video.Play();
            }
        }
        videosPausados.Clear();
    }

    public void AbrirOpcoes()
    {
        painelPause.SetActive(false);
        painelOpcoes.SetActive(true);
    }

    public void FecharOpcoes()
    {
        painelOpcoes.SetActive(false);
        painelPause.SetActive(true);
    }

    public void AplicarVolume(float volume)
    {
        // Altera o volume apenas na sessão atual (não salva no disco)
        AudioListener.volume = volume;
    }

    public void SairDoJogo()
    {
        // Restaura o tempo e o áudio antes de fechar
        Time.timeScale = 1f;
        AudioListener.pause = false;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }
}