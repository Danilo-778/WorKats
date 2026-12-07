using UnityEngine;

public class GatilhoSquare : MonoBehaviour
{
    public QuizManager quizManager;
    private bool jaAtivou = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!jaAtivou)
        {
            jaAtivou = true;
            quizManager.AbrirQuiz();
        }
    }
}