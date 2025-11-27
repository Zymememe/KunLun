using UnityEngine;
using UnityEngine.SceneManagement;

public class EndM : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void RedloadGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 5);
    }
}
