using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TowerDefense
{
    public class Bullet : MonoBehaviour
    {
        [SerializeField] private float velocidade = 8f;
        [SerializeField] private Impact prefabImpacto;
        [SerializeField] private float alcanceNovoAlvo = 3f;   // o alvo morreu antes: procura outro até essa distância

        [Header("Energia")]
        [SerializeField] private int danoChoque;               // maior que 0: dano por segundo depois do tiro
        [SerializeField] private float duracaoChoque = 3f;
        [SerializeField] private int ricochetes;               // quantos inimigos a mais o tiro acerta
        [SerializeField] private float alcanceRicochete = 2f;

        [Header("Ventoinha")]
        [SerializeField] private float fatorLentidao = 1f;     // menor que 1: deixa devagar (0.5 = metade)
        [SerializeField] private float duracaoLentidao = 2f;
        [SerializeField] private float recuo;                  // maior que 0: empurra o inimigo pra trás

        private Enemy alvo;
        private int dano;
        private List<Enemy> atingidos = new List<Enemy>();

        public void Iniciar(Enemy novoAlvo, int novoDano)
        {
            alvo = novoAlvo;
            dano = novoDano;
        }

        private void Update()
        {
            // o alvo morreu antes da bala chegar (outra torre matou): procura outro inimigo perto
            if (alvo == null)
            {
                alvo = ProximoAlvo(alcanceNovoAlvo);

                if (alvo == null)
                {
                    Destroy(gameObject);
                    return;
                }
            }

            Vector3 destino = alvo.transform.position;
            transform.up = destino - transform.position;
            transform.position = Vector3.MoveTowards(transform.position, destino, velocidade * Time.deltaTime);

            if (Vector3.Distance(transform.position, destino) < 0.2f)
            {
                Acertar(alvo);

                // o efeito gruda no vírus e anda junto com ele;
                // se o tiro matou, fica solto no mapa pra não sumir junto
                if (alvo.Morto)
                    Instantiate(prefabImpacto, alvo.transform.position, Quaternion.identity, transform.parent);
                else
                    Instantiate(prefabImpacto, alvo.transform.position, Quaternion.identity, alvo.transform);

                // ricochete: pula pro próximo inimigo perto
                if (atingidos.Count <= ricochetes)
                {
                    Enemy proximo = ProximoAlvo(alcanceRicochete);
                    if (proximo != null)
                    {
                        alvo = proximo;
                        return;
                    }
                }

                Destroy(gameObject);
            }
        }

        private void Acertar(Enemy inimigo)
        {
            atingidos.Add(inimigo);
            inimigo.TomarDano(dano);

            if (danoChoque > 0)
                inimigo.AplicarChoque(danoChoque, duracaoChoque);

            if (fatorLentidao < 1f)
                inimigo.AplicarLentidao(fatorLentidao, duracaoLentidao);

            if (recuo > 0f)
                inimigo.Recuar(recuo);
        }

        // o inimigo mais perto que ainda não levou esse tiro
        private Enemy ProximoAlvo(float alcance)
        {
            Enemy maisPerto = null;
            float menorDistancia = alcance;

            foreach (Enemy inimigo in FindObjectsOfType<Enemy>())
            {
                if (atingidos.Contains(inimigo)) continue;

                float distancia = Vector3.Distance(transform.position, inimigo.transform.position);

                if (distancia <= menorDistancia)
                {
                    menorDistancia = distancia;
                    maisPerto = inimigo;
                }
            }

            return maisPerto;
        }
    }
}
