using System.Collections.Generic;
using UnityEngine;

public enum WebBlockType
{
    Heading,      // Título ou subtítulo de seção
    Text,         // Parágrafo de texto comum
    Image,        // Imagem com proporção automática
    Quote,        // Caixa de destaque / citação
    DownloadFile  // Botão para baixar um VirtualItem para o Desktop
}

[System.Serializable]
public class WebContentBlock
{
    public WebBlockType blockType = WebBlockType.Text;

    [TextArea(2, 10)]
    public string textContent;         // Usado em Heading, Text e Quote
    public Sprite imageContent;        // Usado em Image
    public VirtualItem fileToDownload; // Usado em DownloadFile
}

[CreateAssetMenu(menuName = "OS/Website")]
public class VirtualWebsite : ScriptableObject
{
    [Header("Aparência do Site")]
    public Sprite headerBanner;
    public Color backgroundColor = new Color(0.95f, 0.95f, 0.95f);
    public Color headingColor = new Color(0.1f, 0.1f, 0.1f);
    public Color textColor = new Color(0.2f, 0.2f, 0.2f);

    [Header("Conteúdo da Página (Adicione na ordem desejada)")]
    public List<WebContentBlock> blocks = new List<WebContentBlock>();
}