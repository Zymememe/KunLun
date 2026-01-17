using UnityEngine;
using UnityEngine.UI;
using static Allcount;

public class Coins : MonoBehaviour
{

    int cherr = GameManager.Instance.score;
    [SerializeField] private Text cherrText;
    [SerializeField] private AudioSource collecetSoundEffect;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Cherry"))
        {
            collecetSoundEffect.Play();
            Destroy(collision.gameObject);
            cherr++;
            cherrText.text = "Cherries" + cherr;
            GameManager.Instance.score = cherr;
        }
    }
}