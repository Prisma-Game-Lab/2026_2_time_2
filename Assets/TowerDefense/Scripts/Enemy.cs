using UnityEngine;

namespace TowerDefense
{
    // vírus: segue a rota, para nas torres que estão no caminho e fica causando dano até morrer
    public class Enemy : MonoBehaviour
    {
        [SerializeField] private int vida = 3;
        [SerializeField] private float velocidade = 1f;
        [SerializeField] private int dano = 1;
        [SerializeField] private float intervaloAtaque = 1f;
        [SerializeField] private float distanciaAtaque = 0.8f;
        [SerializeField] private BarraVida barraVida;
        [SerializeField] private int recompensa = 5;

        private Tower torre;
        private int vidaMaxima;
        private Rota rota;
        private int pontoAtual;
        private float tempoAtaque;

        private void Start()
        {
            torre = FindObjectOfType<Tower>();
            vidaMaxima = vida;
            barraVida.Atualizar(vida, vidaMaxima);
        }

        private void Update()
        {
            if (TDManager.Instance.Terminou) return;

            // tem uma torre funcionando perto: para e ataca ela
            Defender defender = DefenderMaisProximo();
            if (defender != null && Distancia(defender.transform.position) <= distanciaAtaque)
            {
                if (PodeAtacar())
                    defender.TomarDano(dano);
                return;
            }

            // ainda na rota: vai de ponto em ponto
            if (rota != null && pontoAtual < rota.Caminho.Length)
            {
                Andar(rota.Caminho[pontoAtual].position);

                if (Distancia(rota.Caminho[pontoAtual].position) < 0.05f)
                    pontoAtual++;
                return;
            }

            // fim da rota: vai até a torre principal e ataca
            if (Distancia(torre.transform.position) > distanciaAtaque)
            {
                Andar(torre.transform.position);
                return;
            }

            if (PodeAtacar())
                torre.TomarDano(dano);
        }

        private void Andar(Vector3 destino)
        {
            transform.position = Vector3.MoveTowards(transform.position, destino, velocidade * Time.deltaTime);
        }

        // conta o tempo entre um ataque e outro
        private bool PodeAtacar()
        {
            tempoAtaque += Time.deltaTime;

            if (tempoAtaque < intervaloAtaque)
                return false;

            tempoAtaque = 0f;
            return true;
        }

        private Defender DefenderMaisProximo()
        {
            Defender maisProximo = null;
            float menorDistancia = Mathf.Infinity;

            foreach (Defender defender in FindObjectsOfType<Defender>())
            {
                if (defender.Quebrada) continue;

                float distancia = Distancia(defender.transform.position);
                if (distancia < menorDistancia)
                {
                    menorDistancia = distancia;
                    maisProximo = defender;
                }
            }

            return maisProximo;
        }

        // distância só em x e y
        private float Distancia(Vector3 posicao)
        {
            return Vector2.Distance(transform.position, posicao);
        }

        public void TomarDano(int quantidade)
        {
            if (vida <= 0) return;

            vida -= quantidade;
            barraVida.Atualizar(vida, vidaMaxima);

            if (vida <= 0)
            {
                TDManager.Instance.Ganhar(recompensa);
                Destroy(gameObject);
            }
        }

        public void DefinirRota(Rota novaRota)
        {
            rota = novaRota;
        }

        // morreu: avisa a rota
        private void OnDestroy()
        {
            if (rota != null)
                rota.Apagar();
        }

        [ContextMenu("Tomar 1 de dano")]
        private void DebugTomarDano() => TomarDano(1);
    }
}