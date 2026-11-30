using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    // Coloque o nome exato da cena do seu jogo no Inspector
    public string nomeDaCenaDoJogo = "Fase1";

    public void Jogar()
    {
        SceneManager.LoadScene(nomeDaCenaDoJogo);
    }

    public void Sair()
    {
        Debug.Log("Saindo do jogo..."); // Aparece no console para testar no editor
        Application.Quit(); // Fecha o jogo quando estiver compilado (.exe, .apk, etc.)
    }
}
