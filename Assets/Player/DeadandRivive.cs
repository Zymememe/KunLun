using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class DeadandRivive : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Rigidbody2D rb1;
    private Animator anim1;
    [SerializeField] private AudioSource deadSoundEffect;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb1 = GetComponent<Rigidbody2D>();
        anim1 = GetComponent<Animator>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Trap"))
        {
            deadSoundEffect.Play();
            Died();
        }
    }
    private void Died()
    {
        rb1.bodyType = RigidbodyType2D.Static;
        anim1.SetTrigger("death");
    }
    private void RestarLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

}
