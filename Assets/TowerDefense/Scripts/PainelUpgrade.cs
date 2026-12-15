using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TowerDefense
{
    // caixinha que abre ao clicar numa torre: mostra o que melhora, a passiva nova e o botão UPGRADE
    public class PainelUpgrade : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private DefenderPlacer placer;
        [SerializeField] private TMP_Text titulo;
        [SerializeField] private TMP_Text[] linhas;  // uma linha por status (dano, alcance...)
        [SerializeField] private TMP_Text passiva;
        [SerializeField] private ContadorNumero preco;
        [SerializeField] private Button botao;

        [Header("Tamanho e posição, em fração do mapa (1 = mapa inteiro)")]
        [SerializeField] private float largura = 0.5f;
        [SerializeField] private float altura = 0.5f;
        [SerializeField] private float distanciaTorre = 0.06f;

        private Slot slot;      // torre normal que está aberta (ou null)
        private Tower central;  // torre central que está aberta (ou null)
        private int custo;
        private int linhaAtual;

        private void Awake()
        {
            botao.onClick.AddListener(ClicouUpgrade);
        }

        private void Update()
        {
            if (TDManager.Instance.Terminou)
            {
                Fechar();
                return;
            }

            // a torre sumiu, quebrou ou já está no máximo: fecha
            if (slot != null)
            {
                if (slot.Torre == null || slot.Torre.Quebrada || slot.Torre.ProximoNivel == null)
                {
                    Fechar();
                    return;
                }
            }

            // botão fica apagado quando não tem dinheiro
            botao.interactable = TDManager.Instance.PodePagar(custo);
        }

        public void AbrirTorre(Slot novoSlot)
        {
            slot = novoSlot;
            central = null;

            Defender atual = slot.Torre;
            Defender proximo = atual.ProximoNivel;

            titulo.text = proximo.Nome + "  Nv " + atual.Nivel + " > " + proximo.Nivel;

            EsconderLinhas();
            MostrarLinha("Dano", atual.Dano, proximo.Dano);
            MostrarLinha("Alcance", atual.Alcance, proximo.Alcance);
            MostrarLinha("Recarga", atual.IntervaloTiro, proximo.IntervaloTiro);
            MostrarLinha("Vida", atual.VidaTotal, proximo.VidaTotal);

            passiva.text = proximo.DescricaoPassiva;
            custo = proximo.Custo;
            Mostrar(slot.transform.position);
        }

        public void AbrirCentral(Tower torre)
        {
            slot = null;
            central = torre;

            titulo.text = "Torre Central  Nv " + torre.Nivel + " > " + (torre.Nivel + 1);

            EsconderLinhas();
            MostrarLinha("Vida", torre.VidaMaxima, torre.VidaMaxima + torre.VidaPorUpgrade);

            passiva.text = "Recupera toda a vida da torre na hora.";
            custo = torre.CustoUpgrade;
            Mostrar(torre.transform.position);
        }

        public void Fechar()
        {
            slot = null;
            central = null;
            gameObject.SetActive(false);
        }

        // clique em cima da caixa: não faz nada, só não deixa o clique chegar no mapa
        public void OnPointerClick(PointerEventData eventData)
        {
        }

        private void ClicouUpgrade()
        {
            if (slot != null)
            {
                if (placer.MelhorarTorre(slot))
                {
                    // ainda tem outro nível: mostra o próximo, senão fecha
                    if (slot.Torre.ProximoNivel != null)
                        AbrirTorre(slot);
                    else
                        Fechar();
                }
            }
            else if (central != null)
            {
                if (placer.MelhorarCentral(central))
                {
                    if (central.PodeMelhorar)
                        AbrirCentral(central);
                    else
                        Fechar();
                }
            }
        }

        private void EsconderLinhas()
        {
            linhaAtual = 0;
            for (int i = 0; i < linhas.Length; i++)
                linhas[i].gameObject.SetActive(false);
        }

        // escreve "Dano: 3 > 4"
        private void MostrarLinha(string nome, float antes, float depois)
        {
            if (linhaAtual >= linhas.Length) return;

            TMP_Text linha = linhas[linhaAtual];
            linhaAtual++;

            linha.gameObject.SetActive(true);
            linha.text = nome + ": " + antes + " > " + depois;
        }

        // abre a caixa do lado da torre, sem sair do mapa
        private void Mostrar(Vector3 posicaoMundo)
        {
            gameObject.SetActive(true);
            preco.Mostrar(custo);
            botao.interactable = TDManager.Instance.PodePagar(custo);

            // posição da torre de 0 a 1 dentro da imagem do jogo
            Vector3 ponto = placer.CameraTD.WorldToViewportPoint(posicaoMundo);

            // torre na esquerda: caixa vai pra direita, e vice-versa
            float x;
            if (ponto.x < 0.5f)
                x = ponto.x + distanciaTorre;
            else
                x = ponto.x - distanciaTorre - largura;

            float y = ponto.y - altura / 2f;

            x = Mathf.Clamp(x, 0.02f, 0.98f - largura);
            y = Mathf.Clamp(y, 0.02f, 0.98f - altura);

            RectTransform caixa = (RectTransform)transform;
            caixa.anchorMin = new Vector2(x, y);
            caixa.anchorMax = new Vector2(x + largura, y + altura);
            caixa.offsetMin = Vector2.zero;
            caixa.offsetMax = Vector2.zero;
        }
    }
}
