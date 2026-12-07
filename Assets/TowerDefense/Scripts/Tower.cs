using UnityEngine;

namespace TowerDefense
{
    public class Tower : MonoBehaviour
    {
        [SerializeField] private int vida = 20;
        [SerializeField] private BarraVida barraVida;

        private int vidaMaxima;

        private void Start()
        {
            vidaMaxima = vida;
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
