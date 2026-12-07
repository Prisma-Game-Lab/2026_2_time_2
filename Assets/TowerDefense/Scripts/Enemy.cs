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

        [Header("Tipo")]
        [SerializeField] private bool ignoraTorres;              // tanque: vai direto pra torre central
        [SerializeField] private bool kamikaze;                  // explode na torre mais próxima
        [SerializeField] private float alcanceKamikaze = 2.5f;   // distância em que ele enxerga uma torre
        [SerializeField] private Impact efeitoExplosao;

        [Header("Cores dos efeitos")]
        [SerializeField] private Color corChoque = new Color(1f, 0.95f, 0.4f, 1f);
        [SerializeField] private Color corLento = new Color(0.55f, 0.8f, 1f, 1f);

        private Tower torre;
        private int vidaMaxima;
        private Rota rota;
        private int pontoAtual;
        private float tempoAtaque;
        private Slot slotAlvo;        // slot da rota que tem torre: ataca ela
        private bool passouConector;  // já decidiu se entra no slot ou segue
        private SpriteRenderer sprite;

        // choque: perde vida a cada segundo enquanto durar
        private float tempoChoque;
        private int danoChoque;
        private float contadorChoque;

        // lentidão: anda mais devagar enquanto durar
        private float tempoLento;
        private float fatorLento = 1f;

        private void Start()
        {
            torre = FindObjectOfType<Tower>();
            sprite = GetComponent<SpriteRenderer>();
            vidaMaxima = vida;
            barraVida.Atualizar(vida, vidaMaxima);
        }

        private void Update()
        {
            if (TDManager.Instance.Terminou) return;

            AtualizarEfeitos();

            // kamikaze: se tiver uma torre funcionando perto, corre até ela e explode
            if (kamikaze)
            {
                Defender perto = DefenderMaisPerto();

                if (perto != null)
                {
                    Andar(perto.transform.position);

                    if (Distancia(perto.transform.position) <= distanciaAtaque)
                    {
                        perto.TomarDano(dano);
                        Explodir();
                    }
                    return;
                }
            }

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
                // (o tanque e o kamikaze não param aqui)
                if (!passouConector && rota.Conector != null && Distancia(rota.Conector.position) < 0.35f)
                {
                    passouConector = true;

                    if (!ignoraTorres && !kamikaze && rota.Slot != null && rota.Slot.Torre != null && !rota.Slot.Torre.Quebrada)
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

            if (kamikaze)
            {
                torre.TomarDano(dano);
                Explodir();
                return;
            }

            if (PodeAtacar())
                torre.TomarDano(dano);
        }

        // a torre funcionando mais perto, dentro do alcance do kamikaze
        private Defender DefenderMaisPerto()
        {
            Defender maisPerto = null;
            float menorDistancia = alcanceKamikaze;

            foreach (Defender defender in FindObjectsOfType<Defender>())
            {
                if (defender.Quebrada) continue;

                float distancia = Distancia(defender.transform.position);

                if (distancia <= menorDistancia)
                {
                    menorDistancia = distancia;
                    maisPerto = defender;
                }
            }

            return maisPerto;
        }

        // explodiu: some sem dar dinheiro
        private void Explodir()
        {
            if (efeitoExplosao != null)
                Instantiate(efeitoExplosao, transform.position, Quaternion.identity, transform.parent);

            Destroy(gameObject);
        }

        private void Andar(Vector3 destino)
        {
            float velocidadeAtual = velocidade;
            if (tempoLento > 0f)
                velocidadeAtual = velocidade * fatorLento;

            transform.position = Vector3.MoveTowards(transform.position, destino, velocidadeAtual * Time.deltaTime);
        }

        // conta o tempo do choque e da lentidão e pinta o vírus
        private void AtualizarEfeitos()
        {
            Color cor = Color.white;

            if (tempoLento > 0f)
            {
                tempoLento -= Time.deltaTime;
                cor = corLento;
            }

            if (tempoChoque > 0f)
            {
                tempoChoque -= Time.deltaTime;
                cor = corChoque;

                contadorChoque += Time.deltaTime;
                if (contadorChoque >= 1f)
                {
                    contadorChoque = 0f;
                    TomarDano(danoChoque);
                }
            }

            sprite.color = cor;
        }

        // torre de energia: dano contínuo por alguns segundos
        public void AplicarChoque(int dano, float duracao)
        {
            danoChoque = dano;
            tempoChoque = duracao;
        }

        // ventoinha: deixa mais devagar (0.5 = metade da velocidade)
        public void AplicarLentidao(float fator, float duracao)
        {
            fatorLento = fator;
            tempoLento = duracao;
        }

        // ventoinha: empurra o vírus pra trás
        public void Recuar(float distancia)
        {
            // ainda na rota: volta em direção ao ponto anterior
            if (slotAlvo == null && rota != null && pontoAtual < rota.Caminho.Length)
            {
                Vector3 anterior = rota.PontoSpawn.position;
                if (pontoAtual > 0)
                    anterior = rota.Caminho[pontoAtual - 1].position;

                transform.position = Vector3.MoveTowards(transform.position, anterior, distancia);
                return;
            }

            // fora da rota: vai pra longe de quem ele está atacando
            Vector3 alvo = torre.transform.position;
            if (slotAlvo != null && slotAlvo.Torre != null)
                alvo = slotAlvo.Torre.transform.position;

            Vector3 direcao = (transform.position - alvo).normalized;
            transform.position = transform.position + direcao * distancia;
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