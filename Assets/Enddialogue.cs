
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class Enddialogue : MonoBehaviour
{
    public Text dialogueText;
    public Button nextButton;


    private string[] messages = {
        "As the last cherry is collected, a warm light spreads across Cherry Valley.",
        "The corrupted machines fall silent. The saw blades slow, then stop.The deadly spikes sink back into the earth, as if they were never there.The magical energy of the cherries flows into the ancient portal, restoring its power.",
        "You play as a brave adventurer tasked with:🔹 collecting all the magical cherries,🔹 avoiding the deadly spikes on the ground,🔹 and escaping the rotating saw blades that patrol from left to right.",
        "You step through the portal, knowing that Cherry Valley has been saved—for now.",
        "But beyond the light, more valleys await…"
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


        foreach (char letter in text.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(0.02f);
        }

        isTyping = false;
        nextButton.interactable = true;


        if (currentMessage == messages.Length - 1)
        {
            nextButton.GetComponentInChildren<Text>().text = "Restart";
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
            SceneManager.LoadScene("Start");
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
            SceneManager.LoadScene("Start");
        }
    }
}