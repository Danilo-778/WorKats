using UnityEngine;
using UnityEngine.InputSystem;

public class andar : MonoBehaviour
{
    public float velocidade = 5f;

    void Update()
    {
        // Garante que existe um teclado conectado
        if (Keyboard.current == null) return;

        float moverX = 0f;
        float moverY = 0f;

        // Lê esquerda e direita (A/D ou Setas)
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) moverX -= 1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) moverX += 1f;

        // Lê cima e baixo (W/S ou Setas)
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) moverY -= 1f;
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) moverY += 1f;

        // Calcula a direção e move o quadrado
        Vector2 direcao = new Vector2(moverX, moverY).normalized;
        transform.Translate(direcao * velocidade * Time.deltaTime);
    }
}