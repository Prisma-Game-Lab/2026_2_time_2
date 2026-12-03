using UnityEngine;

namespace TowerDefense
{
    // uma rota de inimigos: fica apagada e acende enquanto tiver inimigo vindo por ela
    public class Rota : MonoBehaviour
    {
        [SerializeField] private Transform pontoSpawn;
        [SerializeField] private Color corApagada = new Color(1f, 1f, 1f, 0.2f);
        [SerializeField] private Transform[] caminho; // curvas da rota

        public Transform[] Caminho => caminho;
        public Transform PontoSpawn => pontoSpawn;

        private SpriteRenderer sprite;
        private int inimigosVindo;

        private void Awake()
        {
            sprite = GetComponent<SpriteRenderer>();
            sprite.color = corApagada;
        }

        public void Acender()
        {
            inimigosVindo++;
            sprite.color = Color.white;
        }

        public void Apagar()
        {
            inimigosVindo--;

            if (inimigosVindo <= 0)
            {
                inimigosVindo = 0;
                sprite.color = corApagada;
            }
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