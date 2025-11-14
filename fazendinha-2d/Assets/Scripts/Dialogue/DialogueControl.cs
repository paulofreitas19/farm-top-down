using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DialogueControl : MonoBehaviour
{
    [Header("Components")]
    public GameObject dialogueObj; //objeto que contém a janela do dialogo
    public Image profileSprite; //sprite do perfil
    public Text speechText; //texto da fala
    public Text actorNameText; //nome do NPC

    [Header("Settings")]
    public float typingSpeed; //velocidade da fala

    //Variáveis de controle
    public bool isShowing; //se a janela está visível
    public int index; //contador das sentenças
    public string[] sentences; //

    public static DialogueControl instance;

    public enum idiom
    {
        pt,
        eng,
        spa
    }

    public idiom language;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    //Coroutine ou Corrotina é um método que permite controlar o tempo de execução 
    IEnumerator TypeSentence()
    { 
        foreach(char letter in sentences[index].ToCharArray())
        {
            speechText.text += letter;
            yield return new WaitForSeconds(typingSpeed);

        }
    }

    //pular para próxima frase/fala
    public void NextSentence()
    {
        if(speechText.text == sentences[index])
        {
            if (index < sentences.Length - 1)
            {
                index++;
                speechText.text = "";
                StartCoroutine(TypeSentence());
            }

            else
            {
                index = 0;
                speechText.text = "";
                sentences = null;
                dialogueObj.SetActive(false);
                isShowing = false;
            }
        }
    }

    //chamar a fala do npc
    public void Speech(string[] txt)
    {
        if (!isShowing)
        {
            dialogueObj.SetActive(true);
            sentences = txt;
            StartCoroutine(TypeSentence());
            isShowing = true;
        }
    }
}
