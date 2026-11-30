using UnityEngine;
using UnityEngine.InputSystem;

public class animação : MonoBehaviour
{
    public float velocidade = 5f;
    private Animator anim;
    private SpriteRenderer sprite;

    void Start()
    {
        anim = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        float x = 0f;
        float y = 0f;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) x -= 1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) x += 1f;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) y -= 1f;
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) y += 1f;

        // Move o gato
        Vector3 direcao = new Vector3(x, y, 0f).normalized;
        transform.position += direcao * velocidade * Time.deltaTime;

        // Vira o gato para esquerda ou direita
        if (x < 0) sprite.flipX = true;
        if (x > 0) sprite.flipX = false;

        // Ativa ou desativa o parâmetro "correndo" no Animator
        bool estaCorrendo = (x != 0f || y != 0f);
        anim.SetBool("correndo", estaCorrendo);
    }
}