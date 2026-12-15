using UnityEngine;

namespace TowerDefense
{
    public class Tower : MonoBehaviour
    {
        [SerializeField] private int vida = 20;
        [SerializeField] private BarraVida barraVida;

        [Header("Upgrades de vida")]
        [SerializeField] private int[] custosUpgrade = { 150, 250 }; // um custo por upgrade
        [SerializeField] private int vidaPorUpgrade = 30;
        [SerializeField] private GameObject iconeUpgrade;           // seta ao lado da torre quando dá pra melhorar

        private int vidaMaxima;
        private int upgradesFeitos;

        public bool PodeMelhorar => upgradesFeitos < custosUpgrade.Length;
        public int CustoUpgrade => custosUpgrade[upgradesFeitos];
        public int VidaMaxima => vidaMaxima;
        public int VidaPorUpgrade => vidaPorUpgrade;
        public int Nivel => upgradesFeitos + 1;

        private void Start()
        {
            vidaMaxima = vida;
            barraVida.Atualizar(vida, vidaMaxima);
        }

        private void Update()
        {
            if (TDManager.Instance.Terminou) return;

            // mostra a seta só quando ainda tem upgrade e tem dinheiro
            if (iconeUpgrade != null)
            {
                bool mostrar = PodeMelhorar && TDManager.Instance.PodePagar(CustoUpgrade);
                iconeUpgrade.SetActive(mostrar);
            }
        }

        // aumenta a vida máxima e cura tudo
        public void Melhorar()
        {
            upgradesFeitos++;
            vidaMaxima += vidaPorUpgrade;
            vida = vidaMaxima;
            barraVida.Atualizar(vida, vidaMaxima);
        }

        public void TomarDano(int quantidade)
        {
            if (vida <= 0) return;

            vida -= quantidade;
            barraVida.Atualizar(vida, vidaMaxima);

            // a vida acabou: perdeu na hora
            if (vida <= 0)
                TDManager.Instance.Perder();
        }

        [ContextMenu("Tomar 5 de dano")]
        private void DebugTomarDano() => TomarDano(5);
    }
}
