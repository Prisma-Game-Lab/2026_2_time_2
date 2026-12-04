using UnityEngine;

namespace TowerDefense
{
    // uma rota de inimigos: fica apagada e acende enquanto tiver inimigo vindo por ela
    public class Rota : MonoBehaviour
    {
        [SerializeField] private Transform pontoSpawn;
        [SerializeField] private Color corApagada = new Color(1f, 1f, 1f, 0.2f);
        [SerializeField] private Transform[] caminho; // curvas da rota
        [SerializeField] private Slot slot;           // slot ligado na rota pelo conector
        [SerializeField] private Transform conector;

        public Transform[] Caminho => caminho;
        public Transform PontoSpawn => pontoSpawn;
        public Slot Slot => slot;
        public Transform Conector => conector;

        private SpriteRenderer[] sprites; // a rota e o conector
        private int inimigosVindo;

        private void Awake()
        {
            sprites = GetComponentsInChildren<SpriteRenderer>();
            MudarCor(corApagada);
        }

        public void Acender()
        {
            inimigosVindo++;
            MudarCor(Color.white);
        }

        public void Apagar()
        {
            inimigosVindo--;

            if (inimigosVindo <= 0)
            {
                inimigosVindo = 0;
                MudarCor(corApagada);
            }
        }

        private void MudarCor(Color cor)
        {
            foreach (SpriteRenderer sprite in sprites)
                sprite.color = cor;
        }

        private void OnDrawGizmos()
        {
            if (pontoSpawn == null || caminho == null) return;

            Gizmos.color = Color.yellow;
            Vector3 anterior = pontoSpawn.position;

            foreach (Transform ponto in caminho)
            {
                if (ponto == null) continue;

                Gizmos.DrawLine(anterior, ponto.position);
                anterior = ponto.position;
            }
        }
    }
}