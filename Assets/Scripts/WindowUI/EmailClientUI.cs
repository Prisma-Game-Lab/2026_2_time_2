using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class EmailClientUI : MonoBehaviour
{
    [Header("E-mails Iniciais")]
    [SerializeField] private List<VirtualEmail> emails = new List<VirtualEmail>();

    [Header("Lista Lateral (Caixa de Entrada)")]
    [SerializeField] private Transform inboxContainer;
    [SerializeField] private GameObject emailItemPrefab;

    [Header("Painel de Leitura")]
    [SerializeField] private GameObject readingPane;
    [SerializeField] private GameObject emptySelectionPlaceholder;
    [SerializeField] private TextMeshProUGUI readSubjectText;
    [SerializeField] private TextMeshProUGUI readSenderText;
    [SerializeField] private TextMeshProUGUI readDateText;
    [SerializeField] private TextMeshProUGUI readBodyText;

    // Guarda em memória quais e-mails já foram lidos nesta sessão (não altera o asset original)
    private HashSet<VirtualEmail> readEmails = new HashSet<VirtualEmail>();

    void Start()
    {
        // Inicializa o estado de leitura baseado no ScriptableObject
        foreach (VirtualEmail mail in emails)
        {
            if (mail != null && !mail.startsUnread)
            {
                readEmails.Add(mail);
            }
        }

        RefreshInbox();

        if (readingPane != null) readingPane.SetActive(false);
        if (emptySelectionPlaceholder != null) emptySelectionPlaceholder.SetActive(true);
    }

    public void RefreshInbox()
    {
        foreach (Transform child in inboxContainer)
        {
            Destroy(child.gameObject);
        }

        foreach (VirtualEmail mail in emails)
        {
            if (mail == null) continue;

            GameObject itemObj = Instantiate(emailItemPrefab, inboxContainer);
            bool isUnread = !readEmails.Contains(mail);
            itemObj.GetComponent<EmailItemUI>().Setup(mail, isUnread, this);
        }
    }

    public void SelectEmail(VirtualEmail mail)
    {
        if (mail == null) return;

        readEmails.Add(mail);

        if (emptySelectionPlaceholder != null) emptySelectionPlaceholder.SetActive(false);
        if (readingPane != null) readingPane.SetActive(true);

        if (readSubjectText != null) readSubjectText.text = mail.subject;
        if (readSenderText != null) readSenderText.text = $"{mail.senderName} <{mail.senderAddress}>";
        if (readDateText != null) readDateText.text = mail.dateText;
        if (readBodyText != null) readBodyText.text = mail.bodyText;
    }
}