using UnityEngine;

[CreateAssetMenu(menuName = "OS/Email")]
public class VirtualEmail : ScriptableObject
{
    [Header("Cabeçalho")]
    public string senderName = "Suporte TI";
    public string senderAddress = "suporte@empresa.com";
    public string subject = "Bem-vindo ao sistema";
    public string dateText = "Hoje, 09:15";
    public bool startsUnread = true;

    [Header("Corpo da Mensagem")]
    [TextArea(8, 20)]
    public string bodyText;
}