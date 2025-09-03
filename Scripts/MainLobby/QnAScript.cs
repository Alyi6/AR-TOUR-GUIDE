using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Sockets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class QnAScript : MonoBehaviour
{
    public AudioSource audioSource;
    public TMP_Text subtitleText;



    public Attractions attractions;




    private OptionR OptionR;
    public GameObject B1;
    public GameObject B2;
    public GameObject mascot;

    public ScrollRect scrollRect;



    public static string POI;
    public static string ImageName;
    string selectedSubtitle;
    string selectedmode;
    string selectedguidemode;



    public float startTime;
    public float endTime;
    public float speed = 0.02f;
    private string texts;
    string currenttext = "";



  
    string dev;
    string Answer = "";

    private void Start()
    {
     
        selectedSubtitle = PlayerPrefs.GetString("SelectedSubtitle");
        selectedmode = PlayerPrefs.GetString("SelectedMode");
        selectedguidemode = PlayerPrefs.GetString("SelectedGuideMode");
        dev = selectedSubtitle + " " + selectedmode;
    }

    private void Update()
    {
           
        POI = TourPath.lastTargetline;
        ImageName = checkimage.ImageName;
   
    }


    public void ScriptManager()
    {
        Debug.Log("QNA"+POI);
        B1.SetActive(false);
        B2.SetActive(false);
        mascot.SetActive(true);


        switch (POI)
        {
          
            case"Hulk":
                StartCoroutine(Hulk_Statue2());           
                break;
            case "Globe":
                StartCoroutine(Globe_Statue());
                break;
            case "Main_Entrance":
                StartCoroutine(Main_Entrance());
                break;
            case "BatanesDormRoom":
                StartCoroutine(BatanesDormRoom());
                break;
            case "BatanesRoom":
                StartCoroutine(Batanes_Room());
                break;
            case "CastleRoom":
                StartCoroutine(Castle_Room());
                break;
            case "ViganRoom":
                StartCoroutine(Vigan_Room());
                break;
            case "BoholRoom":
                StartCoroutine(Bohol_Room());
                break;
            case "Bagui_Villa":
                StartCoroutine(Baguio_Villa());
                break;

            default:
                Debug.Log("what the sigma");
                break;
        }


    }
    public void FreeRoamScript() {
        B1.SetActive(false);
        B2.SetActive(false);
        mascot.SetActive(true);
        switch (SubtitleManager.LastImage)
        {
            case "Hulk":
                StartCoroutine(Hulk_Statue2());
                break;
            case "Globe":
                StartCoroutine(Globe_Statue());
                break;
            case "Main_Entrance":
                StartCoroutine(Main_Entrance());
                break;
            case "BatanesDormRoom":
                StartCoroutine(BatanesDormRoom());
                break;
            case "BatanesRoom":
                StartCoroutine(Batanes_Room());
                break;
            case "CastleRoom":
                StartCoroutine(Castle_Room());
                break;
            case "ViganRoom":
                StartCoroutine(Vigan_Room());
                break;
            case "BoholRoom":
                StartCoroutine(Bohol_Room());
                break;
            case "Bagui_Villa":
                StartCoroutine(Baguio_Villa());
                break;



            default:
                Debug.Log("what the sigma");
                break;
        }

    }

    IEnumerator Hulk_Statue2() // audio check box
    {
        switch (Answer)
        {
            
            case "Tagalog Compact1":
               
                currenttext ="";
                subtitleText.text = "";
               texts = attractions.hulk.answers[0];
                audioSource.clip = attractions.hulk.answerVoice[0];
               audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break; 

            case "Tagalog Compact2":
              
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.hulk.answers[1];
                audioSource.clip = attractions.hulk.answerVoice[1];
                audioSource.Play();
             

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "Tagalog Descriptive1":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.hulk.answers[2];
                audioSource.clip = attractions.hulk.answerVoice[2];
                audioSource.Play();
         

                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "Tagalog Descriptive2":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.hulk.answers[3];
                audioSource.clip = attractions.hulk.answerVoice[3];
                audioSource.Play();
             

                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "English Compact1":
              
              
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.hulk.answers[4];
                audioSource.clip = attractions.hulk.answerVoice[4];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                B1.SetActive(true);
                B2.SetActive(true);

                break; 

            case "English Compact2":
               
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.hulk.answers[5];
                audioSource.clip = attractions.hulk.answerVoice[5];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                B1.SetActive(true);
                B2.SetActive(true);

                break;

            case "English Descriptive1":
               
         
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.hulk.answers[6];
                audioSource.clip = attractions.hulk.answerVoice[6];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "English Descriptive2":
                 
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.hulk.answers[7];
                audioSource.clip = attractions.hulk.answerVoice[7];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            default:
                // Handle unknown POI 
                break;
                

        }
        StopCoroutine(Hulk_Statue2());
    }
    IEnumerator Globe_Statue()
    {
        switch (Answer)
        {

            case "Tagalog Compact1":
              
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.globe.answers[0];
                audioSource.clip = attractions.globe.answerVoice[0];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "Tagalog Compact2":
                B1.SetActive(false);
                B2.SetActive(false);
                texts = attractions.globe.answers[1];
                audioSource.clip = attractions.globe.answerVoice[1];
                audioSource.Play();
                currenttext = "";
                subtitleText.text = "";

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "Tagalog Descriptive1":
                B1.SetActive(false);
                B2.SetActive(false);
                audioSource.clip = attractions.globe.answerVoice[2];
                audioSource.Play();
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.globe.answers[2];

                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "Tagalog Descriptive2":
                B1.SetActive(false);
                B2.SetActive(false);
                audioSource.clip = attractions.globe.answerVoice[3];
                audioSource.Play();
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.globe.answers[3];

                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "English Compact1":
                B1.SetActive(false);
                B2.SetActive(false);
                audioSource.clip = attractions.globe.answerVoice[4];
                audioSource.Play();
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.globe.answers[4];
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);


                break;

            case "English Compact2":
                B1.SetActive(false);
                B2.SetActive(false);
                audioSource.clip = attractions.globe.answerVoice[5];
                audioSource.Play();
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.globe.answers[5];
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                B1.SetActive(true);
                B2.SetActive(true);

                break;

            case "English Descriptive1":
                B1.SetActive(false);
                B2.SetActive(false);
                audioSource.clip = attractions.globe.answerVoice[6];
                audioSource.Play();
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.globe.answers[6];
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "English Descriptive2":
                B1.SetActive(false);
                B2.SetActive(false);
                audioSource.clip = attractions.globe.answerVoice[7];
                audioSource.Play();

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.globe.answers[7];
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);

                break;

            default:
                // Handle unknown POI 
                break;
              

        }
        mascot.SetActive(true);
        StopCoroutine(Globe_Statue());

    }
    IEnumerator Main_Entrance() // audio check box
    {
        switch (Answer)
        {

            case "Tagalog Compact1":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.ME.answers[0];
                audioSource.clip = attractions.ME.answeraudio[0];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "Tagalog Compact2":
                B1.SetActive(false);
                B2.SetActive(false);
                texts = attractions.ME.answers[1];
                audioSource.clip = attractions.ME.answeraudio[1];
                audioSource.Play();
                currenttext = "";
                subtitleText.text = "";

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "Tagalog Descriptive1":
                B1.SetActive(false);
                B2.SetActive(false);
                audioSource.clip = attractions.ME.answeraudio[2];
                audioSource.Play();
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.ME.answers[2];

                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "Tagalog Descriptive2":
                B1.SetActive(false);
                B2.SetActive(false);
                audioSource.clip = attractions.ME.answeraudio[3];
                audioSource.Play();
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.ME.answers[3];

                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "English Compact1":
                B1.SetActive(false);
                B2.SetActive(false);
                audioSource.clip = attractions.ME.answeraudio[4];
                audioSource.Play();
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.ME.answers[4];
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);


                break;

            case "English Compact2":
                B1.SetActive(false);
                B2.SetActive(false);
                audioSource.clip = attractions.ME.answeraudio[5];
                audioSource.Play();
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.ME.answers[5];
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                B1.SetActive(true);
                B2.SetActive(true);

                break;

            case "English Descriptive1":
                B1.SetActive(false);
                B2.SetActive(false);
                audioSource.clip = attractions.ME.answeraudio[6];
                audioSource.Play();
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.ME.answers[6];
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "English Descriptive2":
                B1.SetActive(false);
                B2.SetActive(false);
                audioSource.clip = attractions.ME.answeraudio[7];
                audioSource.Play();

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.ME.answers[7];
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);

                break;

            default:
                // Handle unknown POI 
                break;


        }
        mascot.SetActive(true);
        StopCoroutine(Main_Entrance());

    }




    //Same QNA
    IEnumerator Baler_Location() // audio check box
    {
        switch (Answer)
        {

            case "Tagalog Compact1":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.hulk.answers[0];
                audioSource.clip = attractions.hulk.answerVoice[0];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "Tagalog Compact2":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.hulk.answers[1];
                audioSource.clip = attractions.hulk.answerVoice[1];
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "Tagalog Descriptive1":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.hulk.answers[2];
                audioSource.clip = attractions.hulk.answerVoice[2];
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "Tagalog Descriptive2":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.hulk.answers[3];
                audioSource.clip = attractions.hulk.answerVoice[3];
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "English Compact1":


                currenttext = "";
                subtitleText.text = "";
                texts = attractions.hulk.answers[4];
                audioSource.clip = attractions.hulk.answerVoice[4];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }

                B1.SetActive(true);
                B2.SetActive(true);

                break;

            case "English Compact2":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.hulk.answers[5];
                audioSource.clip = attractions.hulk.answerVoice[5];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }

                B1.SetActive(true);
                B2.SetActive(true);

                break;

            case "English Descriptive1":


                currenttext = "";
                subtitleText.text = "";
                texts = attractions.hulk.answers[6];
                audioSource.clip = attractions.hulk.answerVoice[6];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "English Descriptive2":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.hulk.answers[7];
                audioSource.clip = attractions.hulk.answerVoice[7];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            default:
                // Handle unknown POI 
                break;


        }
        StopCoroutine(Baler_Location());


    }
    IEnumerator Vigan_Room() // audio check box
    {
        switch (Answer)
        {

            case "Tagalog Compact1":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.vroom.answers[0];
               /* audioSource.clip = attractions.vroom.answerVoice[0];
                audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;

                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "Tagalog Compact2":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.vroom.answers[1];
               /* audioSource.clip = attractions.vroom.answerVoice[1];
                audioSource.Play();*/


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "Tagalog Descriptive1":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.vroom.answers[0];
             /*   audioSource.clip = attractions.vroom.answerVoice[2];
                audioSource.Play();*/


                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "Tagalog Descriptive2":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.vroom.answers[1];
               /* audioSource.clip = attractions.vroom.answerVoice[3];
                audioSource.Play();
*/

                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "English Compact1":


                currenttext = "";
                subtitleText.text = "";
                texts = attractions.vroom.answers[2];
              /*  audioSource.clip = attractions.vroom.answerVoice[4];
                audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                B1.SetActive(true);
                B2.SetActive(true);

                break;

            case "English Compact2":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.vroom.answers[3];
               /* audioSource.clip = attractions.vroom.answerVoice[5];
                audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                B1.SetActive(true);
                B2.SetActive(true);

                break;

            case "English Descriptive1":


                currenttext = "";
                subtitleText.text = "";
                texts = attractions.vroom.answers[2];
               /* audioSource.clip = attractions.vroom.answerVoice[6];
                audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "English Descriptive2":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.vroom.answers[3];
               /* audioSource.clip = attractions.vroom.answerVoice[7];
                audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            default:
                // Handle unknown POI 
                break;


        }
        StopCoroutine(Vigan_Room());


    }
    IEnumerator Batanes_Room() // audio check box
    {
        switch (Answer)
        {

            case "Tagalog Compact1":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.broom.answers[0];
                /* audioSource.clip = attractions.broom.answerVoice[0];
                 audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "Tagalog Compact2":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.broom.answers[1];
                /* audioSource.clip = attractions.broom.answerVoice[1];
                 audioSource.Play();*/


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "Tagalog Descriptive1":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.broom.answers[0];
                /*   audioSource.clip = attractions.broom.answerVoice[2];
                   audioSource.Play();*/


                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "Tagalog Descriptive2":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.broom.answers[1];
                /* audioSource.clip = attractions.broom.answerVoice[3];
                 audioSource.Play();
 */

                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "English Compact1":


                currenttext = "";
                subtitleText.text = "";
                texts = attractions.broom.answers[2];
                /*  audioSource.clip = attractions.broom.answerVoice[4];
                  audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                B1.SetActive(true);
                B2.SetActive(true);

                break;

            case "English Compact2":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.broom.answers[3];
                /* audioSource.clip = attractions.broom.answerVoice[5];
                 audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                B1.SetActive(true);
                B2.SetActive(true);

                break;

            case "English Descriptive1":


                currenttext = "";
                subtitleText.text = "";
                texts = attractions.broom.answers[2];
                /* audioSource.clip = attractions.broom.answerVoice[6];
                 audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "English Descriptive2":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.broom.answers[3];
                /* audioSource.clip = attractions.broom.answerVoice[7];
                 audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            default:
                // Handle unknown POI 
                break;


        }
        StopCoroutine(Batanes_Room());


    }
    IEnumerator BatanesDormRoom() // audio check box
    {
        switch (Answer)
        {

            case "Tagalog Compact1":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.bdroom.answers[0];
                 audioSource.clip = attractions.bdroom.answeraudio[0];
                 audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "Tagalog Compact2":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.bdroom.answers[1];
                /* audioSource.clip = attractions.bdroom.answerVoice[1];
                 audioSource.Play();*/


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "Tagalog Descriptive1":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.bdroom.answers[0];
                /*   audioSource.clip = attractions.bdroom.answerVoice[2];
                   audioSource.Play();*/


                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "Tagalog Descriptive2":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.bdroom.answers[1];
                /* audioSource.clip = attractions.bdroom.answerVoice[3];
                 audioSource.Play();
 */

                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "English Compact1":


                currenttext = "";
                subtitleText.text = "";
                texts = attractions.bdroom.answers[2];
                /*  audioSource.clip = attractions.bdroom.answerVoice[4];
                  audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                B1.SetActive(true);
                B2.SetActive(true);

                break;

            case "English Compact2":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.bdroom.answers[3];
                /* audioSource.clip = attractions.bdroom.answerVoice[5];
                 audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                B1.SetActive(true);
                B2.SetActive(true);

                break;

            case "English Descriptive1":


                currenttext = "";
                subtitleText.text = "";
                texts = attractions.bdroom.answers[2];
                /* audioSource.clip = attractions.bdroom.answerVoice[6];
                 audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "English Descriptive2":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.bdroom.answers[3];
                /* audioSource.clip = attractions.bdroom.answerVoice[7];
                 audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            default:
                // Handle unknown POI 
                break;


        }
        StopCoroutine(BatanesDormRoom());


    }
    IEnumerator Bohol_Room() // audio check box
    {
        switch (Answer)
        {

            case "Tagalog Compact1":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.boholroom.answers[0];
                /* audioSource.clip = attractions.boholroom.answerVoice[0];
                 audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "Tagalog Compact2":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.boholroom.answers[1];
                /* audioSource.clip = attractions.boholroom.answerVoice[1];
                 audioSource.Play();*/


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "Tagalog Descriptive1":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.boholroom.answers[0];
                /*   audioSource.clip = attractions.boholroom.answerVoice[2];
                   audioSource.Play();*/


                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "Tagalog Descriptive2":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.boholroom.answers[1];
                /* audioSource.clip = attractions.boholroom.answerVoice[3];
                 audioSource.Play();
 */

                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "English Compact1":


                currenttext = "";
                subtitleText.text = "";
                texts = attractions.boholroom.answers[2];
                /*  audioSource.clip = attractions.boholroom.answerVoice[4];
                  audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                B1.SetActive(true);
                B2.SetActive(true);

                break;

            case "English Compact2":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.boholroom.answers[3];
                /* audioSource.clip = attractions.boholroom.answerVoice[5];
                 audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                B1.SetActive(true);
                B2.SetActive(true);

                break;

            case "English Descriptive1":


                currenttext = "";
                subtitleText.text = "";
                texts = attractions.boholroom.answers[2];
                /* audioSource.clip = attractions.boholroom.answerVoice[6];
                 audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "English Descriptive2":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.boholroom.answers[3];
                /* audioSource.clip = attractions.boholroom.answerVoice[7];
                 audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            default:
                // Handle unknown POI 
                break;


        }
        StopCoroutine(Bohol_Room());


    }
    IEnumerator ViewDeck_Room() // audio check box
    {
        switch (Answer)
        {

            case "Tagalog Compact1":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.vroom.answers[0];
                /* audioSource.clip = attractions.vroom.answerVoice[0];
                 audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);

                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "Tagalog Compact2":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.vroom.answers[1];
                /* audioSource.clip = attractions.vroom.answerVoice[1];
                 audioSource.Play();*/


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "Tagalog Descriptive1":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.vroom.answers[0];
                /*   audioSource.clip = attractions.vroom.answerVoice[2];
                   audioSource.Play();*/


                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "Tagalog Descriptive2":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.vroom.answers[1];
                /* audioSource.clip = attractions.vroom.answerVoice[3];
                 audioSource.Play();
 */

                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "English Compact1":


                currenttext = "";
                subtitleText.text = "";
                texts = attractions.vroom.answers[0];
                /*  audioSource.clip = attractions.vroom.answerVoice[4];
                  audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }

                B1.SetActive(true);
                B2.SetActive(true);

                break;

            case "English Compact2":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.vroom.answers[1];
                /* audioSource.clip = attractions.vroom.answerVoice[5];
                 audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }

                B1.SetActive(true);
                B2.SetActive(true);

                break;

            case "English Descriptive1":


                currenttext = "";
                subtitleText.text = "";
                texts = attractions.vroom.answers[0];
                /* audioSource.clip = attractions.vroom.answerVoice[6];
                 audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "English Descriptive2":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.vroom.answers[1];
                /* audioSource.clip = vroom.answerVoice[7];
                 audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            default:
                // Handle unknown POI 
                break;


        }
        StopCoroutine("ViewDeck_Room");


    }
    IEnumerator Baguio_Villa() // audio check box
    {
        switch (Answer)
        {

            case "Tagalog Compact1":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.baguivilla.answers[0];
                /* audioSource.clip = attractions.baguivilla.answerVoice[0];
                 audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "Tagalog Compact2":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.baguivilla.answers[1];
                /* audioSource.clip = attractions.baguivilla.answerVoice[1];
                 audioSource.Play();*/


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "Tagalog Descriptive1":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.baguivilla.answers[0];
                /*   audioSource.clip = attractions.baguivilla.answerVoice[2];
                   audioSource.Play();*/


                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "Tagalog Descriptive2":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.baguivilla.answers[1];
                /* audioSource.clip = attractions.baguivilla.answerVoice[3];
                 audioSource.Play();
 */

                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "English Compact1":


                currenttext = "";
                subtitleText.text = "";
                texts = attractions.baguivilla.answers[2];
                /*  audioSource.clip = attractions.baguivilla.answerVoice[4];
                  audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                B1.SetActive(true);
                B2.SetActive(true);

                break;

            case "English Compact2":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.baguivilla.answers[3];
                /* audioSource.clip = attractions.baguivilla.answerVoice[5];
                 audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                B1.SetActive(true);
                B2.SetActive(true);

                break;

            case "English Descriptive1":


                currenttext = "";
                subtitleText.text = "";
                texts = attractions.baguivilla.answers[2];
                /* audioSource.clip = attractions.baguivilla.answerVoice[6];
                 audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "English Descriptive2":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.baguivilla.answers[3];
                /* audioSource.clip = attractions.baguivilla.answerVoice[7];
                 audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            default:
                // Handle unknown POI 
                break;


        }
        StopCoroutine(Baguio_Villa());


    }
    IEnumerator Castle_Room() // wag
    {
        switch (Answer)
        {

            case "Tagalog Compact1":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.croom.answers[0];
                /* audioSource.clip = attractions.croom.answerVoice[0];
                 audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;
                
            case "Tagalog Compact2":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.croom.answers[1];
                /* audioSource.clip = attractions.croom.answerVoice[1];
                 audioSource.Play();*/


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "Tagalog Descriptive1":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.croom.answers[0];
                /*   audioSource.clip = attractions.croom.answerVoice[2];
                   audioSource.Play();*/


                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "Tagalog Descriptive2":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.croom.answers[1];
                /* audioSource.clip = attractions.croom.answerVoice[3];
                 audioSource.Play();
 */

                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "English Compact1":


                currenttext = "";
                subtitleText.text = "";
                texts = attractions.croom.answers[2];
                /*  audioSource.clip = attractions.croom.answerVoice[4];
                  audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                B1.SetActive(true);
                B2.SetActive(true);

                break;

            case "English Compact2":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.croom.answers[3];
                /* audioSource.clip = attractions.croom.answerVoice[5];
                 audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                B1.SetActive(true);
                B2.SetActive(true);

                break;

            case "English Descriptive1":


                currenttext = "";
                subtitleText.text = "";
                texts = attractions.croom.answers[2];
                /* audioSource.clip = attractions.croom.answerVoice[6];
                 audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            case "English Descriptive2":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.croom.answers[3];
                /* audioSource.clip = attractions.croom.answerVoice[7];
                 audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                B1.SetActive(true);
                B2.SetActive(true);
                break;

            default:
                // Handle unknown POI 
                break;


        }
        StopCoroutine(Castle_Room());


    }





    public void QNA()
    {
        Answer = dev + "1";
        if (selectedguidemode.Equals("FreeRoam"))
        {
            FreeRoamScript();
        }
        else
        {
            ScriptManager();
        }



    }

    public void QNA2()
    {  
        Answer = dev + "2";
        if (selectedguidemode.Equals("FreeRoam"))
        {
            FreeRoamScript();
        }
        else
        {
            ScriptManager();
        }

    }
}
