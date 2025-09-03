using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Sockets;
using TMPro;
using Unity.VisualScripting;
// using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.UI;


[System.Serializable]
public class EnglishOP
{
    public string[] yapText;
    public AudioClip[] Englishvoices;
    public string[] answerText;

}
[System.Serializable]
public class TagalogOP
{
    public string[] yapText;
    public AudioClip[] Tagalogvoices;
    public string[] answerText;

}

public class OpeningSequence : MonoBehaviour
{

    public TourPath tp;
    public OpeningSequence os;


    public TagalogOP tagalogop;
    public EnglishOP englishop;
  
  



    public AudioSource audioSource;
    public TMP_Text questionText; // Reference to the question text UI
    public GameObject nextButton; // Reference to the button

    public GameObject sm;
    public GameObject panel_nxt;
    public GameObject panel_text;
    public GameObject guide;
    public GameObject mapo;
    public GameObject subs;



    public static string POI;
    public static string ImageName;
    string selectedSubtitle;
    string selectedmode;
    string selectedguidemode;

    public float startTime;
    public float endTime;
    public float speed = 0.5f;
    private string currenttext = "";

    string dev;

    public static int currentQuestionIndex = 0;




    void Awake() {
        Time.timeScale = 0;
    }
    void Start()
    {
        selectedSubtitle = PlayerPrefs.GetString("SelectedSubtitle");
        selectedguidemode = PlayerPrefs.GetString("SelectedGuideMode");
        selectedmode = PlayerPrefs.GetString("SelectedMode");
        Time.timeScale = 1;
        dev = selectedSubtitle;
        tp.enabled = false;

        currentQuestionIndex = -1;
        
        if (selectedguidemode.Equals("FreeRoam"))
        {
           
            // nextButton.SetActive(false);
            // tp.enabled = true;
            sm.SetActive(true);
            nextButton.SetActive(false);
            //freeroamntro();
            os.enabled = false;
        }
        else
        {
            nextButton.SetActive(true);
            panel_nxt.SetActive(true);
            nextButton.GetComponentInChildren<TMP_Text>().text = "???";
        }

    
        Debug.Log(selectedSubtitle = PlayerPrefs.GetString("SelectedSubtitle") + " : Mode");
        Debug.Log(selectedmode = PlayerPrefs.GetString("SelectedMode") + " : 2Mode");
        Debug.Log(selectedguidemode = PlayerPrefs.GetString("SelectedGuideMode") + " : GuideMode");


    }


    void Update()
    {
        Debug.Log(currentQuestionIndex);
        checkpoints();

    }

    public void DisplayQuestion()
    {
        nextButton.SetActive(false);
        currentQuestionIndex++;
        currenttext = "";
        questionText.text = "";
        if (selectedguidemode.Equals("FreeRoam"))
        {
            sm.SetActive(true);
            os.enabled = false;
        }
        if (currentQuestionIndex ==5) {
            guide.SetActive(false);
            panel_text.SetActive(false);
            nextButton.SetActive(false);

        }
        if (currentQuestionIndex <englishop.yapText.Length)
        {
            switch (dev) {
                case"English":
                     StartCoroutine(English());
                    break;
                case "Tagalog":
                    StartCoroutine(Tagalog());
                    break;
                default:
                    Debug.Log("TEK222222");
                    break;
            }

        }
      

    }



    public void checkpoints() {

        switch (currentQuestionIndex) {

            case 1:
                mapo.SetActive(true);
                break;
            case 3:
                tp.enabled = true;
                sm.SetActive(true);
                nextButton.SetActive(false);
                break;
            case 4:
                guide.SetActive(true);
                panel_text.SetActive(true);
                break;



            default:
                //idk
                break;

        }
        
    
    
    }



    IEnumerator English() // audio check box
    {
        guide.SetActive(true);
            panel_text.SetActive(true);
            questionText.text = "";
            currenttext = "";
            string temp = englishop.yapText[currentQuestionIndex];
            foreach (char letter in temp.ToCharArray())
            {
                currenttext += letter; // Add one letter at a time
                questionText.text = currenttext; // Update the text component
                yield return new WaitForSeconds(speed);


            }
            nextButton.GetComponentInChildren<TMP_Text>().text = englishop.answerText[currentQuestionIndex];
            nextButton.SetActive(true);
        StopCoroutine(English());

        

    }


    IEnumerator Tagalog() {
        guide.SetActive(true);
        panel_text.SetActive(true);
        questionText.text = "";
        currenttext = "";
        string temp = tagalogop.yapText[currentQuestionIndex];
        foreach (char letter in temp.ToCharArray())
        {
            currenttext += letter; // Add one letter at a time
            questionText.text = currenttext; // Update the text component
            yield return new WaitForSeconds(speed);
        }
        nextButton.GetComponentInChildren<TMP_Text>().text = tagalogop.answerText[currentQuestionIndex];
        nextButton.SetActive(true);
        StopCoroutine(Tagalog());

    }



 






   
  
}
