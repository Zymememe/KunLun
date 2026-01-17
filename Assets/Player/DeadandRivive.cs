using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class DeadandRivive : MonoBehaviour
{
    private Rigidbody2D rb1;
    private Animator anim1;
    [SerializeField] private AudioSource deadSoundEffect;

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

        // 使用完整的类名
        Allcount.GameManager.Instance.score = 0;

        // 延迟重启场景
        Invoke("RestartLevel", 1f);
    }

    private void RestartLevel()
    {
        // 确保分数为0
        Allcount.GameManager.Instance.score = 0;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}