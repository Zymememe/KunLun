using UnityEngine;
using UnityEngine.UI;

public class collector : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private int cherries = 0;
    [SerializeField] private Text cherriesText;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Cherry"))
        {
            Destroy(collision.gameObject);
            cherries++;
            cherriesText.text = "Cherries" + cherries;
        }
    }
}
