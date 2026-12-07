using System.Collections;
using UnityEngine;

namespace TowerDefense
{
    // solta as waves montadas no Inspector; quando a última é eliminada, o jogador vence
    public class EnemySpawner : MonoBehaviour
    {
        [System.Serializable]
        public class GrupoInimigos
        {
            public Enemy prefab;
            public int quantidade = 5;
        }

        [System.Serializable]
        public class Wave
        {
            public GrupoInimigos[] grupos;
            public float intervalo = 1.5f; // segundos entre um inimigo e o próximo
        }

        [SerializeField] private Wave[] waves;
        [SerializeField] private float pausaEntreWaves = 5f;
        [SerializeField] private Rota[] rotas;
        [SerializeField] private float tempoAviso = 2f; // tempo da rota acesa antes do inimigo nascer

        private IEnumerator Start()
        {
            int numeroWave = 0;

            foreach (Wave wave in waves)
            {
                numeroWave++;
                yield return new WaitForSeconds(pausaEntreWaves);

                // contagem antes da wave: 3... 2... 1...
                for (int segundos = 3; segundos > 0; segundos--)
                {
                    TDManager.Instance.MostrarContagem("Wave " + numeroWave + " vai começar em\n" + segundos + "...");
                    yield return new WaitForSeconds(1f);
                }
                TDManager.Instance.EsconderContagem();

                foreach (GrupoInimigos grupo in wave.grupos)
                {
                    for (int i = 0; i < grupo.quantidade; i++)
                    {
                        if (TDManager.Instance.Terminou) yield break;

                        Rota rota = rotas[Random.Range(0, rotas.Length)];
                        StartCoroutine(SpawnarPelaRota(grupo.prefab, rota));
                        yield return new WaitForSeconds(wave.intervalo);
                    }
                }

                yield return new WaitForSeconds(tempoAviso);
                // os inimigos são filhos do spawner: espera todos morrerem
                while (transform.childCount > 0)
                    yield return null;
            }

            TDManager.Instance.Vencer();
        }

        private IEnumerator SpawnarPelaRota(Enemy prefab, Rota rota)
        {
            rota.Acender();
            yield return new WaitForSeconds(tempoAviso);

            if (TDManager.Instance.Terminou) yield break;

            Enemy inimigo = Instantiate(prefab, rota.PontoSpawn.position, Quaternion.identity, transform);
            inimigo.DefinirRota(rota);
        }
    }
}