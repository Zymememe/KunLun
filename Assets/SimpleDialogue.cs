
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class SimpleDialogue : MonoBehaviour
{
    public Text dialogueText;
    public Button nextButton;

    // 你的四句话
    private string[] messages = {
        "In a faraway land lies Cherry Valley, once a peaceful place filled with sweet, glowing cherries. These cherries are no ordinary fruit—they contain magical energy that keeps the valley alive.",
        "But one day, the ancient Shadow Machine Factory went haywire. Abandoned saws began to move on their own, and dangerous spikes sprouted from the ground, injuring any intruder. The valley became impassable, and the magic of the cherries is in danger of disappearing.",
        "You play as a brave adventurer tasked with:🔹 collecting all the magical cherries,🔹 avoiding the deadly spikes on the ground,🔹 and escaping the rotating saw blades that patrol from left to right.",
        "Only by collecting enough cherries can you activate the portal at the end of the level and save the next part of Cherry Valley.",
        "Can you overcome the dangers and save the valley from ultimate destruction?"
    };

    private int currentMessage = 0;
    private bool isTyping = false;
    private Coroutine typingCoroutine;

    void Start()
    {
        nextButton.interactable = false;

        typingCoroutine = StartCoroutine(TypeText(messages[0]));

        nextButton.onClick.AddListener(NextMessage);
    }


    IEnumerator TypeText(string text)
    {
        isTyping = true;
        dialogueText.text = "";

        // 逐个字符显示
        foreach (char letter in text.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(0.02f);
        }

        isTyping = false;
        nextButton.interactable = true;

        // 如果是最后一句，改变按钮文字
        if (currentMessage == messages.Length - 1)
        {
            nextButton.GetComponentInChildren<Text>().text = "Play";
        }
    }

    void NextMessage()
    {

        if (isTyping)
        {
            StopCoroutine(typingCoroutine);
            dialogueText.text = messages[currentMessage];
            isTyping = false;
            nextButton.interactable = true;
            return;
        }

        currentMessage++;

        if (currentMessage < messages.Length)
        {
            nextButton.interactable = false;

            typingCoroutine = StartCoroutine(TypeText(messages[currentMessage]));
        }
        else
        {
            SceneManager.LoadScene("Level1");
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {
            NextMessage();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene("Level1");
        }
    }
}