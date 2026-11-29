using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using TMPro;

[RequireComponent(typeof(VideoPlayer))]
[RequireComponent(typeof(AudioSource))]
public class VideoPlayerWindowUI : MonoBehaviour
{
    [Header("Tela do Vídeo")]
    [SerializeField] private RawImage videoDisplay;
    [SerializeField] private AspectRatioFitter aspectRatioFitter;

    [Header("Controles de Interface")]
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private Button playPauseButton;
    [SerializeField] private TextMeshProUGUI playPauseButtonText;
    [SerializeField] private Slider progressSlider;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Button closeButton;

    private VideoPlayer videoPlayer;
    private AudioSource audioSource;
    private RenderTexture runtimeRenderTexture;

    void Awake()
    {
        videoPlayer = GetComponent<VideoPlayer>();
        audioSource = GetComponent<AudioSource>();

        // Configura o áudio do vídeo para passar pelo AudioSource (permite controlar volume)
        videoPlayer.playOnAwake = false;
        videoPlayer.renderMode = VideoRenderMode.RenderTexture;
        videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;
        videoPlayer.EnableAudioTrack(0, true);
        videoPlayer.SetTargetAudioSource(0, audioSource);
    }

    public void Setup(VirtualVideoFile file)
    {
        if (titleText != null)
            titleText.text = file.itemName;

        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(CloseWindow);
        }

        if (playPauseButton != null)
        {
            playPauseButton.onClick.RemoveAllListeners();
            playPauseButton.onClick.AddListener(TogglePlayPause);
        }

        if (volumeSlider != null)
        {
            volumeSlider.minValue = 0f;
            volumeSlider.maxValue = 1f;
            volumeSlider.value = audioSource.volume;
            volumeSlider.onValueChanged.RemoveAllListeners();
            volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
        }

        if (file.videoContent != null)
        {
            videoPlayer.clip = file.videoContent;
            videoPlayer.prepareCompleted += OnVideoPrepared;
            videoPlayer.loopPointReached += OnVideoFinished;
            videoPlayer.Prepare();
        }
    }

    private void OnVideoPrepared(VideoPlayer vp)
    {
        // Cria uma RenderTexture exclusiva para esta janela na resolução real do vídeo
        int width = vp.width > 0 ? (int)vp.width : 1280;
        int height = vp.height > 0 ? (int)vp.height : 720;

        runtimeRenderTexture = new RenderTexture(width, height, 0);
        vp.targetTexture = runtimeRenderTexture;

        if (videoDisplay != null)
        {
            videoDisplay.texture = runtimeRenderTexture;
            videoDisplay.color = Color.white;
        }

        // Ajusta a proporção para o vídeo não esticar quando o jogador redimensionar a janela
        if (aspectRatioFitter != null)
        {
            aspectRatioFitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            aspectRatioFitter.aspectRatio = (float)width / height;
        }

        if (progressSlider != null)
        {
            progressSlider.minValue = 0f;
            progressSlider.maxValue = (float)vp.length;
            progressSlider.value = 0f;
            progressSlider.onValueChanged.RemoveAllListeners();
            progressSlider.onValueChanged.AddListener(OnSliderValueChanged);
        }

        PlayVideo();
    }

    void Update()
    {
        if (!videoPlayer.isPrepared || videoPlayer.clip == null) return;

        if (videoPlayer.isPlaying && progressSlider != null)
        {
            progressSlider.SetValueWithoutNotify((float)videoPlayer.time);
        }

        UpdateTimeDisplay();
    }

    public void TogglePlayPause()
    {
        if (!videoPlayer.isPrepared) return;

        if (videoPlayer.isPlaying)
        {
            PauseVideo();
        }
        else
        {
            if (videoPlayer.time >= videoPlayer.length - 0.1)
            {
                videoPlayer.time = 0;
            }
            PlayVideo();
        }
    }

    private void PlayVideo()
    {
        videoPlayer.Play();
        if (playPauseButtonText != null) playPauseButtonText.text = "Pause";
    }

    private void PauseVideo()
    {
        videoPlayer.Pause();
        if (playPauseButtonText != null) playPauseButtonText.text = "Play";
    }

    private void OnVideoFinished(VideoPlayer vp)
    {
        if (playPauseButtonText != null) playPauseButtonText.text = "Play";
    }

    public void OnSliderValueChanged(float value)
    {
        if (videoPlayer.isPrepared)
        {
            videoPlayer.time = Mathf.Clamp(value, 0f, (float)videoPlayer.length - 0.05f);
        }
    }

    public void OnVolumeChanged(float value)
    {
        if (audioSource != null)
        {
            audioSource.volume = value;
        }
    }

    private void UpdateTimeDisplay()
    {
        if (timeText == null) return;

        float current = (float)videoPlayer.time;
        float total = (float)videoPlayer.length;

        timeText.text = $"{FormatTime(current)} / {FormatTime(total)}";
    }

    private string FormatTime(float timeInSeconds)
    {
        int minutes = Mathf.FloorToInt(timeInSeconds / 60f);
        int seconds = Mathf.FloorToInt(timeInSeconds % 60f);
        return $"{minutes:00}:{seconds:00}";
    }

    public void CloseWindow()
    {
        if (videoPlayer != null && videoPlayer.isPlaying)
        {
            videoPlayer.Stop();
        }
        Destroy(gameObject);
    }

    void OnDestroy()
    {
        // Libera a RenderTexture da memória de vídeo ao fechar a janela
        if (runtimeRenderTexture != null)
        {
            runtimeRenderTexture.Release();
            Destroy(runtimeRenderTexture);
        }
    }
}