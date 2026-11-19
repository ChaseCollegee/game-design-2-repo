using UnityEngine;
using System.Collections;
using TMPro;

public class TypewriterEffect : MonoBehaviour
{
    public DialogueManagerSO dialogueManagerSO;
    public int charPerSecond = 50;
    public TextMeshProUGUI dialogueText;

    public bool IsTyping { get; private set; }
    private int totalChars;

    [Header("Sound")]
    public AudioClip typeWriteSound;
    public AudioSource audioSource;
    public bool playOneShot;
    public bool loopSound;

    void OnEnable()
    {
        dialogueManagerSO.OnTriggerTypeWriterEffect += TypeWriter;
        dialogueManagerSO.OnDialogueEnd += FinishTyping;
    }
    void OnDisable() 
    {
        dialogueManagerSO.OnTriggerTypeWriterEffect -= TypeWriter; 
        dialogueManagerSO.OnDialogueEnd -= FinishTyping;
        FinishTyping();
    }

    void Start() { audioSource.loop = loopSound; }

    public void TypeWriter(string text)
    {
        PlaySound();
        StopAllCoroutines();
        StartCoroutine(TypeWritingEffect(text));
        Debug.Log("Typing: " + text);
    }

    // call this to instantly finish the current line
    public void Skip()
    {
        if (!IsTyping) return;
        StopAllCoroutines();
        FinishTyping();
    }

    private void FinishTyping()
    {
        StopAllCoroutines();
        dialogueText.maxVisibleCharacters = totalChars;
        IsTyping = false;
        audioSource.Stop();
        if (loopSound && audioSource != null) audioSource.Stop();
    }

    public IEnumerator TypeWritingEffect(string text)
    {
        IsTyping = true;
        dialogueText.text = text;
        dialogueText.maxVisibleCharacters = 0;
        dialogueText.ForceMeshUpdate();
        totalChars = dialogueText.textInfo.characterCount;
        float delay = 1f / charPerSecond;

        for (int i = 1; i <= totalChars; i++)
        {
            dialogueText.maxVisibleCharacters = i;
            yield return new WaitForSeconds(delay);
        }
        FinishTyping();
    }

    void PlaySound()
    {
        if (audioSource == null) return;
        if (playOneShot)
        {
            if (typeWriteSound == null) return;
            audioSource.PlayOneShot(typeWriteSound);
        }
        else
        {
            if (audioSource.clip != typeWriteSound)
            {
                audioSource.clip = typeWriteSound;
            }
            audioSource.Play();
        }
    }
}
