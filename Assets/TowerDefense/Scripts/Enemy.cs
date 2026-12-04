using UnityEngine;

namespace TowerDefense
{
    // vírus: segue a rota; se o slot ligado nela tiver torre, ataca a torre, senão vai pra torre central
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
        private Slot slotAlvo;        // slot da rota que tem torre: ataca ela
        private bool passouConector;  // já decidiu se entra no slot ou segue

        private void Start()
        {
            torre = FindObjectOfType<Tower>();
            vidaMaxima = vida;
            barraVida.Atualizar(vida, vidaMaxima);
        }

        private void Update()
        {
            if (TDManager.Instance.Terminou) return;

            // atacando a torre do slot ligado na rota
            if (slotAlvo != null)
            {
                Defender defender = slotAlvo.Torre;

                if (defender != null && !defender.Quebrada)
                {
                    if (Distancia(defender.transform.position) > distanciaAtaque)
                        Andar(defender.transform.position);
                    else if (PodeAtacar())
                        defender.TomarDano(dano);
                    return;
                }

                // a torre quebrou: volta pra rota e segue pro centro
                slotAlvo = null;
            }

            // ainda na rota: vai de ponto em ponto
            if (rota != null && pontoAtual < rota.Caminho.Length)
            {
                Andar(rota.Caminho[pontoAtual].position);

                if (Distancia(rota.Caminho[pontoAtual].position) < 0.05f)
                    pontoAtual++;

                // chegou no conector: se o slot tiver torre funcionando, vai atacar ela
                if (!passouConector && rota.Conector != null && Distancia(rota.Conector.position) < 0.35f)
                {
                    passouConector = true;

                    if (rota.Slot != null && rota.Slot.Torre != null && !rota.Slot.Torre.Quebrada)
                        slotAlvo = rota.Slot;
                }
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