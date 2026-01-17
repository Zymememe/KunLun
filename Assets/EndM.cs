using UnityEngine;
using UnityEngine.SceneManagement;

public class EndM : MonoBehaviour
{

    public void RedloadGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 5);
    }
}
