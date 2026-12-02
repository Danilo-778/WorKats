using UnityEngine;

public class CuboRoupa : MonoBehaviour
{
    public AnimatorOverrideController conjuntoVisual;
    private bool jogadorPerto = false;
    private EquipamentoVisual visualDoJogador;

    void Update()
    {
        if (jogadorPerto && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("1. Apertou E perto do Square!");

            if (visualDoJogador == null)
            {
                Debug.LogError("ERRO: O script EquipamentoVisual não foi encontrado no Gato!");
                return;
            }

            if (conjuntoVisual == null)
            {
                Debug.LogError("ERRO: O campo Conjunto Visual está vazio no Inspector do Square!");
                return;
            }

            visualDoJogador.EquiparConjunto(conjuntoVisual);
            Debug.Log("2. Roupa equipada com sucesso!");
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Algo encostou no Square: " + collision.name + " | Tag: " + collision.tag);

        if (collision.CompareTag("Player"))
        {
            jogadorPerto = true;
            visualDoJogador = collision.GetComponent<EquipamentoVisual>();
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            jogadorPerto = false;
            visualDoJogador = null;
        }
    }
}