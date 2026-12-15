using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BrowserWindowUI : MonoBehaviour
{
    [System.Serializable]
    public class BookmarkEntry
    {
        public string siteName;
        public string fakeUrl;
        public Button bookmarkButton;
        public GameObject pagePanel;
    }

    [Header("Janela Base")]
    [SerializeField] private TextMeshProUGUI windowTitleText;
    [SerializeField] private TextMeshProUGUI urlBarText;
    [SerializeField] private Button closeButton;

    [Header("Sites Favoritos")]
    [SerializeField] private List<BookmarkEntry> bookmarks = new List<BookmarkEntry>();

    void Start()
    {
        if (windowTitleText != null)
            windowTitleText.text = "Navegador Web";

        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(CloseWindow);
        }

        // Configura o clique de cada botão de favorito
        for (int i = 0; i < bookmarks.Count; i++)
        {
            int index = i; // Cópia local para a closure do botão
            if (bookmarks[index].bookmarkButton != null)
            {
                bookmarks[index].bookmarkButton.onClick.RemoveAllListeners();
                bookmarks[index].bookmarkButton.onClick.AddListener(() => OpenBookmark(index));
            }
        }

        // Abre o primeiro site da lista por padrão
        if (bookmarks.Count > 0)
        {
            OpenBookmark(0);
        }
    }

    public void OpenBookmark(int index)
    {
        if (index < 0 || index >= bookmarks.Count) return;

        for (int i = 0; i < bookmarks.Count; i++)
        {
            bool isSelected = (i == index);
            if (bookmarks[i].pagePanel != null)
            {
                bookmarks[i].pagePanel.SetActive(isSelected);
            }
        }

        if (urlBarText != null)
        {
            urlBarText.text = bookmarks[index].fakeUrl;
        }
    }

    public void CloseWindow()
    {
        Destroy(gameObject);
    }
}