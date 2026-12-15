using UnityEngine;
using UnityEngine.UI;

namespace TowerDefense
{
    // seta em cima da hotbar: clica pra esconder, clica de novo pra mostrar
    public class OcultarHotbar : MonoBehaviour
    {
        [SerializeField] private GameObject[] partes;  // o que some junto (fundo e quadrados das torres)
        [SerializeField] private Image icone;
        [SerializeField] private Sprite setaBaixo;     // hotbar aberta: seta pra baixo esconde
        [SerializeField] private Sprite setaCima;      // hotbar escondida: seta pra cima mostra

        [Header("Altura da seta, em fração do mapa (0 = embaixo)")]
        [SerializeField] private float alturaAberta = 0.15f;
        [SerializeField] private float alturaFechada = 0.005f;

        private bool aberta = true;

        private void Awake()
        {
            GetComponent<Button>().onClick.AddListener(Trocar);
            Atualizar();
        }

        public void Trocar()
        {
            aberta = !aberta;
            Atualizar();
        }

        private void Atualizar()
        {
            for (int i = 0; i < partes.Length; i++)
                partes[i].SetActive(aberta);

            if (aberta)
                icone.sprite = setaBaixo;
            else
                icone.sprite = setaCima;

            // sobe ou desce a seta, mantendo o tamanho
            RectTransform caixa = (RectTransform)transform;
            float tamanho = caixa.anchorMax.y - caixa.anchorMin.y;

            float y;
            if (aberta)
                y = alturaAberta;
            else
                y = alturaFechada;

            caixa.anchorMin = new Vector2(caixa.anchorMin.x, y);
            caixa.anchorMax = new Vector2(caixa.anchorMax.x, y + tamanho);
        }
    }
}
