using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TowerDefense
{
    public class Defender : MonoBehaviour
    {
        [SerializeField] private Bullet prefabBala;
        [SerializeField] private float alcance = 3f;
        [SerializeField] private float intervaloTiro = 1f;
        [SerializeField] private int dano = 1;
        [SerializeField] private Defender proximoNivel;
        public Defender ProximoNivel => proximoNivel;

        [SerializeField] private int vida = 5;
        [SerializeField] private Color corQuebrada = new Color(0.35f, 0.35f, 0.35f, 1f);
        [SerializeField] private Color corAlerta = new Color(0.55f, 0.15f, 0.15f, 1f);
        [SerializeField] private int custo = 50;
        [SerializeField] private GameObject iconeUpgrade; // seta ao lado da torre quando dá pra melhorar

        [Header("Painel de upgrade")]
        [SerializeField] private string nome = "Torre"; // aparece no título do painel
        [SerializeField] private int nivel = 1;
        [TextArea]
        [SerializeField] private string descricaoPassiva; // o que esse nível ganha, aparece no painel antes de comprar

        public int Custo => custo;
        public int CustoConserto => custo / 2;
        public int Dano => dano;
        public float Alcance => alcance;
        public float IntervaloTiro => intervaloTiro;
        public string DescricaoPassiva => descricaoPassiva;
        public string Nome => nome;
        public int Nivel => nivel;

        // vida cheia da torre (no prefab ainda não teve Awake, então usa a vida do Inspector)
        public int VidaTotal
        {
            get
            {
                if (vidaMaxima > 0)
                    return vidaMaxima;
                return vida;
            }
        }
        private int vidaMaxima;
        private float tempo;
        private BarraVida barraVida;
        private SpriteRenderer sprite;
        private Animator animator;

        public bool Quebrada => vida <= 0;

        private void Awake()
        {
            vidaMaxima = vida;
            barraVida = GetComponentInChildren<BarraVida>(true);
            sprite = GetComponent<SpriteRenderer>();
            animator = GetComponent<Animator>();
        }

        private void Start()
        {
            barraVida.Atualizar(vida, vidaMaxima);
        }

        private void Update()
        {
            if (TDManager.Instance.Terminou) return;

            // mostra a seta só quando tem próximo nível, a torre funciona e tem dinheiro
            if (iconeUpgrade != null)
            {
                bool podeMelhorar = proximoNivel != null && !Quebrada && TDManager.Instance.PodePagar(proximoNivel.Custo);
                iconeUpgrade.SetActive(podeMelhorar);
            }

            // pisca entre cinza e vermelho até alguém consertar
            if (Quebrada)
            {
                sprite.color = Color.Lerp(corQuebrada, corAlerta, Mathf.PingPong(Time.time * 2f, 1f));
                return;
            }

            tempo += Time.deltaTime;

            Enemy alvo = InimigoMaisProximo();
            if (alvo == null) return;

            // o sprite aponta pra cima então up vira a direção do alvo
            // transform.up = alvo.transform.position - transform.position;

            if (tempo >= intervaloTiro)
            {
                tempo = 0;
                Bullet bala = Instantiate(prefabBala, transform.position, transform.rotation, transform.parent);
                bala.Iniciar(alvo, dano);
            }
        }

        public void TomarDano(int quantidade)
        {
            if (Quebrada) return;

            vida -= quantidade;
            barraVida.Atualizar(vida, vidaMaxima);

            if (Quebrada)
            {
                animator.enabled = false;
                sprite.color = corQuebrada;
            }
        }

        public void Consertar()
        {
            vida = vidaMaxima;
            barraVida.Atualizar(vida, vidaMaxima);

            animator.enabled = true;
            sprite.color = Color.white;
        }

        [ContextMenu("Quebrar")]
        private void DebugQuebrar() => TomarDano(vida);

        [ContextMenu("Consertar")]
        private void DebugConsertar() => Consertar();

        private Enemy InimigoMaisProximo()
        {
            Enemy maisProximo = null;
            float menorDistancia = alcance;

            foreach (Enemy inimigo in FindObjectsOfType<Enemy>())
            {
                float distancia = Vector3.Distance(transform.position, inimigo.transform.position);

                if (distancia <= menorDistancia)
                {
                    menorDistancia = distancia;
                    maisProximo = inimigo;
                }
            }

            return maisProximo;
        }

        // desenha o alcance
        private void OnDrawGizmosSelected()
        {
            Gizmos.DrawWireSphere(transform.position, alcance);
        }
    }
}