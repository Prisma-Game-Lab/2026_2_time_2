using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CustomWebsiteUI : MonoBehaviour
{
    [Header("Referências do Sistema")]
    [SerializeField] private OSManager osManager;

    [Header("Estrutura da Página")]
    [SerializeField] private Image pageBackground;
    [SerializeField] private Image headerBannerImage;
    [SerializeField] private RectTransform blocksContainer; // O "Content" do Scroll View

    [Header("Prefabs de Bloco (Simples)")]
    [SerializeField] private GameObject headingBlockPrefab;  // Texto grande/negrito
    [SerializeField] private GameObject textBlockPrefab;     // Texto comum
    [SerializeField] private GameObject imageBlockPrefab;    // Image com LayoutElement
    [SerializeField] private GameObject quoteBlockPrefab;    // Painel com texto
    [SerializeField] private GameObject downloadBlockPrefab; // Botão de download

    void Awake()
    {
        if (osManager == null)
            osManager = FindObjectOfType<OSManager>();
    }

    public void LoadWebsite(VirtualWebsite site)
    {
        if (site == null) return;

        // Aplica as cores escolhidas pelo Game Designer
        if (pageBackground != null)
            pageBackground.color = site.backgroundColor;

        // Mostra ou esconde o banner do topo
        if (headerBannerImage != null)
        {
            bool hasBanner = site.headerBanner != null;
            headerBannerImage.gameObject.SetActive(hasBanner);
            if (hasBanner)
            {
                headerBannerImage.sprite = site.headerBanner;
                headerBannerImage.preserveAspect = true;
            }
        }

        // Limpa o conteúdo do site anterior
        foreach (Transform child in blocksContainer)
        {
            Destroy(child.gameObject);
        }

        // Instancia os blocos na ordem definida pelo Game Designer
        foreach (WebContentBlock block in site.blocks)
        {
            CreateBlock(block, site);
        }

        // Atualiza a barra de rolagem imediatamente
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(blocksContainer);
    }

    private void CreateBlock(WebContentBlock block, VirtualWebsite site)
    {
        switch (block.blockType)
        {
            case WebBlockType.Heading:
                if (headingBlockPrefab == null) break;
                GameObject headObj = Instantiate(headingBlockPrefab, blocksContainer);
                TextMeshProUGUI headTmp = headObj.GetComponentInChildren<TextMeshProUGUI>();
                if (headTmp != null)
                {
                    headTmp.text = block.textContent;
                    headTmp.color = site.headingColor;
                }
                break;

            case WebBlockType.Text:
                if (textBlockPrefab == null) break;
                GameObject txtObj = Instantiate(textBlockPrefab, blocksContainer);
                TextMeshProUGUI tmp = txtObj.GetComponentInChildren<TextMeshProUGUI>();
                if (tmp != null)
                {
                    tmp.text = block.textContent;
                    tmp.color = site.textColor;
                }
                break;

            case WebBlockType.Quote:
                if (quoteBlockPrefab == null) break;
                GameObject quoteObj = Instantiate(quoteBlockPrefab, blocksContainer);
                TextMeshProUGUI quoteTmp = quoteObj.GetComponentInChildren<TextMeshProUGUI>();
                if (quoteTmp != null)
                {
                    quoteTmp.text = $"\"{block.textContent}\"";
                    quoteTmp.color = site.textColor;
                }
                break;

            case WebBlockType.Image:
                if (imageBlockPrefab == null || block.imageContent == null) break;
                GameObject imgObj = Instantiate(imageBlockPrefab, blocksContainer);
                Image img = imgObj.GetComponentInChildren<Image>();
                LayoutElement layout = imgObj.GetComponent<LayoutElement>();

                if (img != null)
                {
                    img.sprite = block.imageContent;
                    img.preserveAspect = true;

                    // Ajusta a altura proporcionalmente para a foto não esticar
                    if (layout != null && block.imageContent.rect.width > 0)
                    {
                        float aspect = block.imageContent.rect.height / block.imageContent.rect.width;
                        float maxWidth = 550f;
                        layout.preferredHeight = Mathf.Min(maxWidth * aspect, 450f);
                    }
                }
                break;

            case WebBlockType.DownloadFile:
                if (downloadBlockPrefab == null || block.fileToDownload == null) break;
                GameObject dlObj = Instantiate(downloadBlockPrefab, blocksContainer);
                TextMeshProUGUI dlText = dlObj.GetComponentInChildren<TextMeshProUGUI>();
                Button dlBtn = dlObj.GetComponentInChildren<Button>();

                if (dlText != null)
                    dlText.text = $"Baixar: {block.fileToDownload.itemName}";

                if (dlBtn != null)
                {
                    VirtualItem itemToSave = block.fileToDownload;
                    dlBtn.onClick.AddListener(() =>
                    {
                        if (osManager != null)
                        {
                            osManager.AddItemToDesktop(itemToSave);
                            if (dlText != null) dlText.text = $"Salvo na Área de Trabalho ({itemToSave.itemName})";
                            dlBtn.interactable = false;
                        }
                    });
                }
                break;
        }
    }
}