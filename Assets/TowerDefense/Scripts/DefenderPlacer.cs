using UnityEngine;
using UnityEngine.EventSystems;

namespace TowerDefense
{
    // clique numa torre: se estiver quebrada conserta, senão abre o painel de upgrade
    public class DefenderPlacer : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private Camera cameraTD;
        [SerializeField] private Impact efeitoUpgrade;
        [SerializeField] private Vector3 deslocamentoEfeito = new Vector3(0f, 0.6f, 0f);
        [SerializeField] private PainelUpgrade painel;

        public Camera CameraTD => cameraTD;

        public void DefinirCamera(Camera camera) => cameraTD = camera;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (TDManager.Instance.Terminou) return;

            // qualquer clique no mapa fecha o painel; se for numa torre, ele abre de novo abaixo
            // (clique em cima do painel não chega aqui, o próprio painel segura)
            painel.Fechar();

            // clicou na torre central: mostra o upgrade de vida
            Tower torre = FindObjectOfType<Tower>();
            Vector2 posicao = TelaParaMundo(eventData.position);
            if (torre != null && Vector2.Distance(torre.transform.position, posicao) < 0.7f)
            {
                if (torre.PodeMelhorar)
                    painel.AbrirCentral(torre);
                return;
            }

            Slot slot = SlotEm(eventData.position);
            if (slot == null || slot.Torre == null) return;

            if (slot.Torre.Quebrada)
            {
                if (TDManager.Instance.Gastar(slot.Torre.CustoConserto))
                    slot.Torre.Consertar();
                return;
            }

            // ainda tem nível pra comprar: mostra o painel
            if (slot.Torre.ProximoNivel != null)
                painel.AbrirTorre(slot);
        }

        // o botão UPGRADE do painel chama isso pra torre central; devolve true se conseguiu pagar
        public bool MelhorarCentral(Tower torre)
        {
            if (!torre.PodeMelhorar) return false;
            if (!TDManager.Instance.Gastar(torre.CustoUpgrade)) return false;

            torre.Melhorar();
            Instantiate(efeitoUpgrade, torre.transform.position + deslocamentoEfeito, Quaternion.identity, torre.transform.parent);
            return true;
        }

        // o botão UPGRADE do painel chama isso; devolve true se conseguiu pagar
        public bool MelhorarTorre(Slot slot)
        {
            Defender proximo = slot.Torre.ProximoNivel;
            if (proximo == null) return false;
            if (!TDManager.Instance.Gastar(proximo.Custo)) return false;

            slot.Construir(proximo);
            Instantiate(efeitoUpgrade, slot.transform.position + deslocamentoEfeito, Quaternion.identity, slot.transform);
            return true;
        }

        // slot que está debaixo de um ponto da tela (ou null)
        public Slot SlotEm(Vector2 posicaoTela)
        {
            Vector2 posicao = TelaParaMundo(posicaoTela);

            foreach (Slot slot in FindObjectsOfType<Slot>())
            {
                if (Vector2.Distance(slot.transform.position, posicao) < 0.5f)
                    return slot;
            }
            return null;
        }

        // tela > ponto dentro da TD_View > 0 a 1 > mundo do TD
        private Vector3 TelaParaMundo(Vector2 posicaoTela)
        {
            RectTransform area = (RectTransform)transform;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(area, posicaoTela, null, out Vector2 pontoLocal);
            Vector2 proporcao = Rect.PointToNormalized(area.rect, pontoLocal);

            return cameraTD.ViewportToWorldPoint(proporcao);
        }
    }
}