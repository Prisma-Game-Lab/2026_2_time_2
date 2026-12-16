using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EmailItemUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI senderText;
    [SerializeField] private TextMeshProUGUI subjectText;
    [SerializeField] private TextMeshProUGUI dateText;
    [SerializeField] private GameObject unreadIndicator; // Opcional: bolinha azul de não lido
    [SerializeField] private Button button;

    private VirtualEmail emailData;
    private EmailClientUI clientUI;

    public void Setup(VirtualEmail email, bool isUnread, EmailClientUI client)
    {
        emailData = email;
        clientUI = client;

        if (senderText != null) senderText.text = email.senderName;
        if (subjectText != null) subjectText.text = email.subject;
        if (dateText != null) dateText.text = email.dateText;

        SetUnreadVisual(isUnread);

        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(OnClickEmail);
        }
    }

    public void SetUnreadVisual(bool isUnread)
    {
        if (unreadIndicator != null)
            unreadIndicator.SetActive(isUnread);

        FontStyles style = isUnread ? FontStyles.Bold : FontStyles.Normal;
        if (senderText != null) senderText.fontStyle = style;
        if (subjectText != null) subjectText.fontStyle = style;
    }

    private void OnClickEmail()
    {
        SetUnreadVisual(false);
        clientUI.SelectEmail(emailData);
    }
}