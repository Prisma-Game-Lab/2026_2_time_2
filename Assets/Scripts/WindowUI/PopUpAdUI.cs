using UnityEngine;
using UnityEngine.UI;

public class PopUpAdUI : MonoBehaviour
{
    [SerializeField] private Image adImage;
    [SerializeField] private Button closeButton;
    [SerializeField] private float larguraMaxima = 380f;
    [SerializeField] private float alturaMaxima = 1000f;
    [SerializeField] private float alturaBarra = 54f;   // barra de título

    private void AjustarTamanho(Sprite sprite)
    {
        float proporcao = sprite.rect.width / sprite.rect.height;
    
        float largura = larguraMaxima;
        float altura = largura / proporcao;
    
        if (altura > alturaMaxima)
        {
            altura = alturaMaxima;
            largura = altura * proporcao;
        }
    
        RectTransform rect = GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(largura + 4f, altura + alturaBarra);
    }
    
    public void Setup(Sprite sprite)
    {
        if (adImage != null && sprite != null)
        {
            adImage.sprite = sprite;
            AjustarTamanho(sprite);
        }

        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(CloseAd);
        }
    }

    public void CloseAd()
    {
        Destroy(gameObject);
    }
}