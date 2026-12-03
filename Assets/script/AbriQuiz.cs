using UnityEngine;

public class AbrirQuiz : MonoBehaviour
{
    public GameObject painelQuiz;

    private void OnTriggerEnter2D(Collider2D other)
    {
        painelQuiz.SetActive(true);
    }
}