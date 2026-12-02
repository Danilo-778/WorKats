using UnityEngine;

public class CameraSeguir : MonoBehaviour
{
    public Transform alvo; // Aqui vai o objeto do gato
    public float suavizacao = 5f; // Velocidade com que a câmera acompanha
    private Vector3 offset = new Vector3(0f, 0f, -10f); // Mantém a câmera afastada no eixo Z

    void LateUpdate()
    {
        if (alvo != null)
        {
            // Calcula a posição desejada mantendo o Z em -10 para não sumir o cenário
            Vector3 posicaoDesejada = alvo.position + offset;
            // Move a câmera suavemente até o gato
            transform.position = Vector3.Lerp(transform.position, posicaoDesejada, suavizacao * Time.deltaTime);
        }
    }
}