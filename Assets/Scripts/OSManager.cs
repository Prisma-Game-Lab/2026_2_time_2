using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OSManager : MonoBehaviour
{
    [Header("Dados Iniciais")]
    [SerializeField] private VirtualFolder desktopFolder;

    [Header("Área de Trabalho e Janelas")]
    [SerializeField] private Transform desktopIconsContainer;
    [SerializeField] private Transform windowsContainer;
    [SerializeField] private GameObject itemIconPrefab;

    [Header("Prefabs de Janela")]
    [SerializeField] private GameObject notepadWindowPrefab;
    [SerializeField] private GameObject folderWindowPrefab;
    [SerializeField] private GameObject imageViewerWindowPrefab;
    [SerializeField] private GameObject audioPlayerWindowPrefab;
    [Tooltip("Caixa de senha das pastas bloqueadas (precisa ter o PasswordPromptUI).")]
    [SerializeField] private GameObject passwordPromptPrefab;
    [SerializeField] private GameObject videoPlayerWindowPrefab;

    [Header("Novos arquivos de texto")]
    [Tooltip("Ícone dos arquivos criados pelo jogador (ex.: txtPlaceHolder).")]
    [SerializeField] private Sprite newTextFileIcon;
    [SerializeField] private string newTextFileName = "Novo documento";

    [Header("Pastas com senha que soltam popups / TD")]
    [SerializeField] private AdPopupManager adPopupManager;
    [Tooltip("App do Tower Defense (TD.asset).")]
    [SerializeField] private VirtualAppFile appTowerDefense;
    [Tooltip("Tempo entre um popup e outro, em segundos.")]
    [SerializeField] private float intervaloPopups = 0.12f;
    [Tooltip("Tempo depois do último popup até abrir a pasta ou o TD, em segundos.")]
    [SerializeField] private float esperaDepoisDosPopups = 0.6f;

    // Cópia da árvore de arquivos usada durante o jogo. Os assets originais nunca são alterados.
    private VirtualFolder runtimeDesktop;
    private readonly Dictionary<VirtualItem, VirtualItem> runtimeCopies = new Dictionary<VirtualItem, VirtualItem>();
    // janela aberta de cada app (só uma por app)
    private readonly Dictionary<GameObject, GameObject> openApps = new Dictionary<GameObject, GameObject>();
    private readonly List<VirtualItem> createdAtRuntime = new List<VirtualItem>();

    void Start()
    {
        if (desktopFolder != null)
            runtimeDesktop = (VirtualFolder)GetRuntimeCopy(desktopFolder);

        LoadDesktop();
    }

    /// <summary>
    /// Devolve a cópia de um item (criando-a na primeira vez). Pastas copiam o conteúdo
    /// recursivamente. O dicionário garante que um arquivo que aparece em duas pastas
    /// continue sendo um único arquivo (editar em um lugar reflete no outro).
    /// </summary>
    private VirtualItem GetRuntimeCopy(VirtualItem original)
    {
        if (original == null) return null;
        if (runtimeCopies.TryGetValue(original, out VirtualItem existing)) return existing;

        VirtualItem copy = Instantiate(original);
        copy.name = original.name;            // tira o "(Clone)" do nome
        runtimeCopies[original] = copy;
        createdAtRuntime.Add(copy);

        if (copy is VirtualFolder folderCopy)
        {
            // A lista foi copiada com referências aos assets originais; troca pelas cópias.
            var originalContents = new List<VirtualItem>(folderCopy.contents);
            folderCopy.contents = new List<VirtualItem>();
            foreach (VirtualItem child in originalContents)
            {
                VirtualItem childCopy = GetRuntimeCopy(child);
                if (childCopy != null) folderCopy.contents.Add(childCopy);
            }
        }

        return copy;
    }

    public void LoadDesktop()
    {
        foreach (Transform child in desktopIconsContainer)
        {
            Destroy(child.gameObject);
        }

        if (runtimeDesktop != null)
        {
            foreach (VirtualItem item in runtimeDesktop.contents)
            {
                if (item == null) continue;
                GameObject iconObj = Instantiate(itemIconPrefab, desktopIconsContainer);
                iconObj.GetComponent<DesktopItemUI>().Setup(item, this);
            }
        }
    }

    /// <summary>Recarrega os ícones (ex.: depois que um arquivo foi renomeado).</summary>
    public void RefreshDesktop()
    {
        LoadDesktop();
    }

    /// <summary>Coloca um item novo na Área de Trabalho e mostra o ícone dele.</summary>
    public void AddToDesktop(VirtualItem item)
    {
        if (runtimeDesktop == null || item == null) return;
        if (!runtimeDesktop.contents.Contains(item))
            runtimeDesktop.contents.Add(item);
        LoadDesktop();
    }

    /// <summary>
    /// Abre o bloco de notas com um documento em branco. Ligue no OnClick() do ícone/botão
    /// "Bloco de Notas". O arquivo só aparece na Área de Trabalho quando o jogador salva.
    /// </summary>
    public void CreateNewTextFile()
    {
        VirtualTextFile file = ScriptableObject.CreateInstance<VirtualTextFile>();
        file.name = newTextFileName;
        file.itemName = newTextFileName;
        file.icon = newTextFileIcon;
        file.textContent = "";
        file.editable = true;
        createdAtRuntime.Add(file);

        OpenTextFile(file, isNew: true);
    }

    public void OpenItem(VirtualItem item)
    {
        if (item is VirtualTextFile textFile)
        {
            OpenTextFile(textFile);
        }
        else if (item is VirtualFolder folder)
        {
            RequestFolderAccess(folder, () => OpenFolder(folder));
        }
        else if (item is VirtualImageFile imageFile)
        {
            OpenImageFile(imageFile);
        }
        else if (item is VirtualAudioFile audioFile)
        {
            OpenAudioFile(audioFile);
        }
        else if (item is VirtualAppFile appFile)
        {
            OpenApp(appFile);
        }
        else if (item is VirtualVideoFile videoFile)
        {
            OpenVideoFile(videoFile);
        }
    }

    /// <summary>
    /// Se a pasta estiver bloqueada, mostra a caixa de senha e só chama onGranted
    /// quando o jogador acertar. Se não estiver, chama onGranted na hora.
    /// </summary>
    public void RequestFolderAccess(VirtualFolder folder, System.Action onGranted)
    {
        if (folder == null) return;

        if (!folder.RequiresPassword)
        {
            onGranted?.Invoke();
            return;
        }

        if (passwordPromptPrefab == null)
        {
            Debug.LogWarning($"A pasta \"{folder.itemName}\" está bloqueada, mas o OSManager não tem um Password Prompt Prefab.");
            return;
        }

        GameObject promptObj = Instantiate(passwordPromptPrefab, windowsContainer);
        promptObj.transform.SetAsLastSibling();
        promptObj.GetComponent<PasswordPromptUI>().Setup(folder, () =>
        {
            RefreshDesktop();          // troca o ícone de cadeado pelo normal

            StartCoroutine(AcertouSenha(folder, onGranted));
        });
    }

    // Faz o que a pasta pede no Inspector: popups e/ou TD. Sem TD, abre a pasta no final.
    private IEnumerator AcertouSenha(VirtualFolder folder, System.Action abrirPasta)
    {
        if (folder.mostrarPopups && adPopupManager != null)
        {
            for (int i = 0; i < folder.quantidadePopups; i++)
            {
                adPopupManager.SpawnAd();
                yield return new WaitForSeconds(intervaloPopups);
            }
            yield return new WaitForSeconds(esperaDepoisDosPopups);
        }

        if (folder.abrirTowerDefense && appTowerDefense != null)
        {
            OpenApp(appTowerDefense);
        }
        else if (abrirPasta != null)
        {
            abrirPasta();
        }
    }

    private void OpenTextFile(VirtualTextFile file, bool isNew = false)
    {
        GameObject windowObj = Instantiate(notepadWindowPrefab, windowsContainer);
        windowObj.transform.SetAsLastSibling();
        windowObj.GetComponent<NotepadWindowUI>().Setup(file, this, isNew);
    }

    private void OpenFolder(VirtualFolder folder)
    {
        GameObject windowObj = Instantiate(folderWindowPrefab, windowsContainer);
        windowObj.transform.SetAsLastSibling();
        windowObj.GetComponent<FolderWindowUI>().Setup(folder, this, itemIconPrefab);
    }

    private void OpenImageFile(VirtualImageFile file)
    {
        GameObject windowObj = Instantiate(imageViewerWindowPrefab, windowsContainer);
        windowObj.transform.SetAsLastSibling();
        windowObj.GetComponent<ImageViewerWindowUI>().Setup(file);
    }

    private void OpenAudioFile(VirtualAudioFile file)
    {
        GameObject windowObj = Instantiate(audioPlayerWindowPrefab, windowsContainer);
        windowObj.transform.SetAsLastSibling();
        windowObj.GetComponent<AudioPlayerWindowUI>().Setup(file);
    }

    private void OpenVideoFile(VirtualVideoFile file)
    {
        GameObject windowObj = Instantiate(videoPlayerWindowPrefab, windowsContainer);
        windowObj.transform.SetAsLastSibling();
        windowObj.GetComponent<VideoPlayerWindowUI>().Setup(file);
    }

    private void OpenApp(VirtualAppFile app)
    {
        // já está aberto: só traz pra frente
        if (openApps.TryGetValue(app.windowPrefab, out GameObject aberta) && aberta != null)
        {
            aberta.transform.SetAsLastSibling();
            return;
        }

        GameObject win = Instantiate(app.windowPrefab, windowsContainer);
        win.transform.SetAsLastSibling();
        openApps[app.windowPrefab] = win;
    }

    public void AddItemToDesktop(VirtualItem newItem)
    {
        if (desktopFolder != null && newItem != null && !desktopFolder.contents.Contains(newItem))
        {
            desktopFolder.contents.Add(newItem);
            LoadDesktop(); // Atualiza os ícones na tela imediatamente
        }
    }

    private void OnDestroy()
    {
        // Libera as cópias criadas em tempo de execução.
        foreach (VirtualItem item in createdAtRuntime)
            if (item != null) Destroy(item);
        createdAtRuntime.Clear();
        runtimeCopies.Clear();
    }
}
