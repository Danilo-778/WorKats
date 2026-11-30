using UnityEngine;

public class cameraseguir : MonoBehaviour
{
    public Transform alvo; // Aqui vai o seu quadrado
    public float suavidade = 5f;

    void LateUpdate()
    {
        if (alvo == null) return;

        // Mantém a posição Z da câmera em -10 para não sumir com os objetos 2D
        Vector3 posicaoDesejada = new Vector3(alvo.position.x, alvo.position.y, -10f);

        // Move a câmera suavemente até o quadrado
        transform.position = Vector3.Lerp(transform.position, posicaoDesejada, suavidade * Time.deltaTime);
    }
}