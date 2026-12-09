using UnityEngine;
using UnityEngine.EventSystems;

namespace TowerDefense
{
    // clique numa torre, se estiver quebrada conserta, senão faz upgrade
    public class DefenderPlacer : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private Camera cameraTD;
        [SerializeField] private Impact efeitoUpgrade;
        [SerializeField] private Vector3 deslocamentoEfeito = new Vector3(0f, 0.6f, 0f);

        public void DefinirCamera(Camera camera) => cameraTD = camera;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (TDManager.Instance.Terminou) return;

            // clicou na torre central: compra mais vida
            Tower torre = FindObjectOfType<Tower>();
            Vector2 posicao = TelaParaMundo(eventData.position);
            if (torre != null && Vector2.Distance(torre.transform.position, posicao) < 0.7f)
            {
                if (torre.PodeMelhorar && TDManager.Instance.Gastar(torre.CustoUpgrade))
                {
                    torre.Melhorar();
                    Instantiate(efeitoUpgrade, torre.transform.position + deslocamentoEfeito, Quaternion.identity, torre.transform.parent);
                }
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

            Defender proximo = slot.Torre.ProximoNivel;
            if (proximo != null && TDManager.Instance.Gastar(proximo.Custo))
            {
                slot.Construir(proximo);
                Instantiate(efeitoUpgrade, slot.transform.position + deslocamentoEfeito, Quaternion.identity, slot.transform);
            }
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