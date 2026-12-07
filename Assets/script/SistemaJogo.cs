using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class SistemaJogo : MonoBehaviour
{
    public TextMeshProUGUI textoPontos;
    public GameObject painelQuiz;
    public GameObject telaVitoria;
    public GameObject telaDerrota;

    [Header("Textos de Erro dentro do Painel")]
    public GameObject erroCapacete;
    public GameObject erroLuva;
    public GameObject erroOculos;

    private int pontos = 0;
    private int erros = 0;

    public void Acertou()
    {
        CancelInvoke(nameof(EsconderErros));
        EsconderErros();

        pontos += 100;
        textoPontos.text = "Pontos: " + pontos;
        painelQuiz.SetActive(false);
        telaVitoria.SetActive(true);

        // Reinicia a fase automaticamente após 3 segundos
        Invoke(nameof(ReiniciarJogo), 3f);
    }

    public void Errou()
    {
        pontos -= 20;
        if (pontos < 0) pontos = 0;
        textoPontos.text = "Pontos: " + pontos;

        erros++;
        if (erros >= 3)
        {
            CancelInvoke(nameof(EsconderErros));
            EsconderErros();
            painelQuiz.SetActive(false);
            telaDerrota.SetActive(true);

            // Reinicia a fase automaticamente após 3 segundos
            Invoke(nameof(ReiniciarJogo), 3f);
        }
        else
        {
            CancelInvoke(nameof(EsconderErros));
            Invoke(nameof(EsconderErros), 1.5f);
        }
    }

    private void EsconderErros()
    {
        if (erroCapacete != null) erroCapacete.SetActive(false);
        if (erroLuva != null) erroLuva.SetActive(false);
        if (erroOculos != null) erroOculos.SetActive(false);
    }

    public void ReiniciarJogo()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}