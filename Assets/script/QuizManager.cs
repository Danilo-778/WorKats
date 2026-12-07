using UnityEngine;
using TMPro;

public class QuizManager : MonoBehaviour
{
    public GameObject painelQuiz;
    public TextMeshProUGUI textoFeedback;
    public GameObject botaoContinuar;

    // 0 = Capacete | 1 = Extintor | 2 = Óculos | 3 = Luva
    public void AbrirQuiz()
    {
        painelQuiz.SetActive(true);
        textoFeedback.text = "";
        botaoContinuar.SetActive(false);
        Time.timeScale = 0f; // Pausa o jogo enquanto o funcionário responde
    }

    public void EscolherObjeto(int numeroObjeto)
    {
        if (numeroObjeto == 1) // 1 é o Extintor (Correto)
        {
            textoFeedback.color = Color.green;
            textoFeedback.text = "ACERTOU! O extintor é o equipamento correto para combater o incêndio na Indústria Santa Clara.";
            botaoContinuar.SetActive(true);
        }
        else if (numeroObjeto == 0)
        {
            textoFeedback.color = Color.red;
            textoFeedback.text = "ERROU! O capacete protege a cabeça, mas não apaga o fogo. Tente novamente!";
        }
        else if (numeroObjeto == 2)
        {
            textoFeedback.color = Color.red;
            textoFeedback.text = "ERROU! Os óculos protegem os olhos, mas não apagam o fogo. Tente novamente!";
        }
        else if (numeroObjeto == 3)
        {
            textoFeedback.color = Color.red;
            textoFeedback.text = "ERROU! A luva protege as mãos, mas não apaga o fogo. Tente novamente!";
        }
    }

    public void FecharQuiz()
    {
        painelQuiz.SetActive(false);
        Time.timeScale = 1f; // Volta o jogo ao normal
    }
}