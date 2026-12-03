using UnityEngine;
using UnityEngine.InputSystem;

public class CuboRoupa : MonoBehaviour
{
    public AnimatorOverrideController conjuntoVisual;
    private bool jogadorPerto = false;
    private EquipamentoVisual visualDoJogador;

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            Debug.Log("Tecla E pressionada! Jogador perto: " + jogadorPerto);

            if (jogadorPerto)
            {
                if (visualDoJogador == null)
                    Debug.LogError("Falta o script EquipamentoVisual no Gato.");
                else if (conjuntoVisual == null)
                    Debug.LogError("O campo Conjunto Visual no Inspector do Square está vazio.");
                else
                {
                    visualDoJogador.EquiparConjunto(conjuntoVisual);
                    Debug.Log("Comando EquiparConjunto executado!");
                }
            }
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Encostou no Square: " + collision.name + " | Tag: " + collision.tag);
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