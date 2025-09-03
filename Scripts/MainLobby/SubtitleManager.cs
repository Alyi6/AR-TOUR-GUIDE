using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;
using System;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using Unity.VisualScripting;
//using static UnityEditor.PlayerSettings;
//using SerializableCallback;




public class SubtitleManager : MonoBehaviour
{
    public Attractions attractions;


    public AudioSource audioSource;
    public  TMP_Text subtitleText;
  

    
    public GameObject choice1;
    public GameObject choice2;
    public GameObject next;
    public GameObject guide;
    public GameObject paneltext;
    private OptionR OptionR;


    public static string  POI;
    public static string ImageName;
    public static string LastImage;
    string selectedSubtitle;
    string selectedmode;
    string selectedguidemode;


    public ScrollRect scrollRect;
    public QnAScript qna;
    public float startTime;
    public float endTime;
    public float speed = 0.05f;
    private string texts;
    string currenttext = "";








  
    public Boolean detected = false;
    public static Boolean ScriptRunning = false;

    string dev;


    private void Awake()
    {
        ScriptRunning = false;
        detected = false;
        selectedSubtitle = PlayerPrefs.GetString("SelectedSubtitle");
        selectedmode = PlayerPrefs.GetString("SelectedMode");
        selectedguidemode = PlayerPrefs.GetString("SelectedGuideMode");
        dev = selectedSubtitle + " " + selectedmode;

    }
    void Start()
    {
        Debug.Log("onSM");
        if (selectedguidemode.Equals("FreeRoam"))
        {
            freeroamntro();
        }
    }

    void Update()
    {
        Debug.Log(selectedSubtitle);
        try
        {
            ImageName = checkimage.ImageName;
            if (selectedguidemode.Equals("FreeRoam") && !ScriptRunning)
            {

                FreeRoam();
            }
            else
            {
                POI = TourPath.newTargetline;

                if (POI.Equals(ImageName))
                {
                    detected = true;
                }
                if (detected && !ScriptRunning)
                {
                    ScriptManager();
                    ScriptRunning = true;
                    detected = false;
                }
                freeroamntro();

            }



        }
        catch
        {

        }

    }

    public void ScriptManager() {

        choice1.SetActive(false);
        choice2.SetActive(false);
        next.SetActive(false);
        switch (POI){

            case "Main_Entrance":
                if (ImageName.Equals("Main_Entrance"))
                {
                    StartCoroutine(Main_Entrance());
                }
                break; 
            case "Hulk":
                if (ImageName.Equals("Hulk"))
                {
              
                    StartCoroutine(Hulk_Statue());
                }
                break; 
            case "Globe":
                if (ImageName.Equals("Globe"))
                {
                 
                    StartCoroutine(Globe_Statue());
                }
                break;
            case "SV_Shop":
                if (ImageName.Equals("SV_Shop"))
                {
                    StartCoroutine(SvShop());
                }
                break;

                //pools
            case "Wave":
                if (ImageName.Equals("Wave"))
                {
                    StartCoroutine(Wave());
                }
                break;
            case "Adult":
                if (ImageName.Equals("Adult"))
                {
                    StartCoroutine(Adult_Pool());
                }
                break;
            case "Avatar":
                if (ImageName.Equals("Avatar"))
                {
                    StartCoroutine(Avatar_Pool());
                }
                break;
            case "Batanes":
                if (ImageName.Equals("Batanes"))
                {
                    StartCoroutine(Batanes_Pool());
                }
                break;
            case "Batman":
                if (ImageName.Equals("Bataman"))
                {
                    StartCoroutine(Batman_Pool());
                }
                break;
            case "Castle_Pool":
                if (ImageName.Equals("Castle_Pool"))
                {
                    StartCoroutine(Castle_Pool());
                }
                break;
            case "Jurrasisc_Pool":
                if (ImageName.Equals("Jurrasic_Pool"))
                {
                    StartCoroutine(Jurassic_Pool());
                }
                break;
            case "Kiddie_Pool":
                if (ImageName.Equals("Kiddie_Pool"))
                {
                    StartCoroutine(Kiddie_Pool());
                }
                break;
            case "InfinityPool":
                if (ImageName.Equals("InfinityPool"))
                {
                    StartCoroutine(Infinity_Pool());
                }
                break;
            case "MinionPool":
                if (ImageName.Equals("MinionPool"))
                {
                    StartCoroutine(Minion_Pool());
                }
                break;

            //Cottages
            case "Apayao":
                if (ImageName.Equals("Apayao"))
                {
                    StartCoroutine(Apayo_Cottage());
                }
                break;
            case "Baler":
                if (ImageName.Equals("Baler"))
                {
                    StartCoroutine(Baler_Cottage());
                }
                break;
            case "Calatagan":
                if (ImageName.Equals("Calatagam"))
                {
                    StartCoroutine(Calatagan_Cottage());
                }
                break;
            case "Gazebo":
                if (ImageName.Equals("Gazebo"))
                {
                    StartCoroutine(Gazeeboo_Cottage());
                }
                break;

                //Rooms

            case "BatanesDormRoom":
                if (ImageName.Equals("BatanesDormRoom"))
                {
                    StartCoroutine(BatanesDormRoom());
                }
                break;
            case "BatanesRoom":
                if (ImageName.Equals("BatanesRoom"))
                {
                    StartCoroutine(Batanes_Room());
                }
                break;
            case "CastleRoom":
                if (ImageName.Equals("CastleRoom"))
                {
                    StartCoroutine(Castle_Room());
                }
                break;
            case "ViganRoom":
                if (ImageName.Equals("ViganRoom"))
                {
                    StartCoroutine(Vigan_Room());
                }
                break;
            case "Bagui_Villa":
                if (ImageName.Equals("Bagui_Villa"))
                {
                    StartCoroutine(Baguio_Villa());
                }
                break;
            case "BoholRoom":
                if (ImageName.Equals("BoholRoom"))
                {
                    StartCoroutine(Bohol_Room());
                }
                break;


            default:
                // Handle unknown POI 
                break;
        }

     


    }
    public void FreeRoam() {

   
        choice1.SetActive(false);
        choice2.SetActive(false);
        next.SetActive(false);
       
        switch (ImageName){

            case "Main_Entrance":
                 StartCoroutine(Main_Entrance());           
                break; 
            case "Hulk":        
                StartCoroutine(Hulk_Statue());
                break; 
            case "Globe":      
                 StartCoroutine(Globe_Statue());
                break;
            case "SV_Shop":
                StartCoroutine(SvShop());
                break;
            case "MaxRider":
                 StartCoroutine(MaxRider());              
                break;

                //pools
            case "Wave":
                    StartCoroutine(Wave());
                break;
            case "Jurassic_Entrance":
                    StartCoroutine(Jurassic_Entrance());
                break;
            case "Adult":
                StartCoroutine(Adult_Pool());
                break;
            case "Avatar":
                StartCoroutine(Avatar_Pool());
                break;
            case "Batanes":
                StartCoroutine(Batanes_Pool());
                break;
            case "Batman":
                StartCoroutine(Batman_Pool());
                break;
            case "Castle_Pool":
                StartCoroutine(Castle_Pool());
                break;
            case "Jurrasisc_Pool":
                StartCoroutine(Jurassic_Pool());
                break;
            case "Kiddie_Pool":
                StartCoroutine(Kiddie_Pool());
                break;
            case "MinionPool":
                StartCoroutine(Minion_Pool());
                break;
            case "InfinityPool":
                StartCoroutine(Infinity_Pool());
                break;


            //cottages
            case "Apayao":
                StartCoroutine(Apayo_Cottage());
                break;
            case "Bagui_Villa":
                StartCoroutine(Baguio_Villa());
                break;
            case "Baler":
                StartCoroutine(Baler_Cottage());
                break;
            case "Calatagan":
                StartCoroutine(Calatagan_Cottage());
                break;
            case "Gazebo":
                StartCoroutine(Gazeeboo_Cottage());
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

            default:
        
                break;
        }
       

    }
    public void freeroamntro()
    {
        if (!ScriptRunning)
        {
            if (selectedSubtitle.Equals("English"))
            {
                StartCoroutine(FREnglish());
            }
            else if (selectedSubtitle.Equals("Tagalog"))
            {
                StartCoroutine(FRTagalog());
            }

        }

    }

    IEnumerator Main_Entrance() // audio check box
    {
        ScriptRunning = true;
        currenttext = "";
        subtitleText.text = "";
        choice1.SetActive(false);
        choice2.SetActive(false);
        paneltext.SetActive(true);
        guide.SetActive(true);

        switch (dev)
        {

            case "Tagalog Compact":
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.SVS.substext[0];
                audioSource.clip = attractions.SVS.subvoice[0];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

              

                break;

            case "Tagalog Descriptive":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.SVS.substext[0];
                audioSource.clip = attractions.SVS.subvoice[0];
                audioSource.Play();

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

              
               
                next.SetActive(true);

                break;

            case "English Compact":
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.SVS.substext[1];
                audioSource.clip = attractions.SVS.subvoice[1];
                audioSource.Play();
           

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                next.SetActive(true);

               

                break;

            case "English Descriptive":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.SVS.substext[1];
                audioSource.clip = attractions.SVS.subvoice[1];
                audioSource.Play();

              

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
               
                next.SetActive(true);

              
                break;

            default:
                // Handle unknown POI 
                break;


        }
        LastImage = "Main_Entrance";
        TourPath.newTargetline = "";
        detected = false;
        StopCoroutine(Main_Entrance());


    }
    IEnumerator SvShop() // audio check box
    {

        ScriptRunning = true;
        currenttext = "";
        subtitleText.text = "";
        choice1.SetActive(false);
        choice2.SetActive(false);
        paneltext.SetActive(true);
        guide.SetActive(true);

        switch (dev)
        {

            case "Tagalog Compact":
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.ME.substext[0];
                audioSource.clip = attractions.ME.subvoice[0];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.ME.question[0];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.ME.question[1];

                break;

            case "Tagalog Descriptive":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.ME.substext[1];
                audioSource.clip = attractions.ME.subvoice[1];
                audioSource.Play();

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.ME.question[2];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.ME.question[3];

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                break;

            case "English Compact":
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.ME.substext[2];
                audioSource.clip = attractions.ME.subvoice[2];
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.ME.question[4];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.ME.question[5];

                break;

            case "English Descriptive":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.ME.substext[3];
                audioSource.clip = attractions.ME.subvoice[3];
                audioSource.Play();



                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.ME.question[6];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.ME.question[7];
                break;

            default:
                // Handle unknown POI 
                break;


        }
        LastImage = "SV_Shop";
        TourPath.newTargetline = "";
        detected = false;
        StopCoroutine(SvShop());

    }
    IEnumerator MaxRider() // audio check box
    {
        switch (dev)
        {

            case "Tagalog Compact":

                texts = "";
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                    choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "Tagalog Descriptive":

                audioSource.Play();
                texts = "";

                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                 choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Compact":

                audioSource.Play();

                texts = "";

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }



                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Descriptive":
                audioSource.Play();



                texts = "";

                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                  choice2.GetComponentInChildren<TMP_Text>().text = "";*/
                break;

            default:
                // Handle unknown POI 
                break;


        }

        TourPath.newTargetline = "";
        ScriptRunning = false;
        detected = false;
        StopCoroutine("MaxRider");

    }
    IEnumerator Jurassic_Entrance()
    {
        switch (dev)
        {

            case "Tagalog Compact":

                texts = "";
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                    choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "Tagalog Descriptive":

                audioSource.Play();
                texts = "";

                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                 choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Compact":

                audioSource.Play();

                texts = "";

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }



                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Descriptive":
                audioSource.Play();



                texts = "";

                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                  choice2.GetComponentInChildren<TMP_Text>().text = "";*/
                break;

            default:
                // Handle unknown POI 
                break;


        }

        TourPath.newTargetline = "";
        ScriptRunning = false;
        detected = false;
        StopCoroutine("Jurassic_Entrance");

    }
    IEnumerator View_Deck2() // audio check box
    {
        switch (dev)
        {

            case "Tagalog Compact":

                texts = "";
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                    choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "Tagalog Descriptive":

                audioSource.Play();
                texts = "";

                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                 choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Compact":

                audioSource.Play();

                texts = "";

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }



                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Descriptive":
                audioSource.Play();



                texts = "";

                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                  choice2.GetComponentInChildren<TMP_Text>().text = "";*/
                break;

            default:
                // Handle unknown POI 
                break;


        }

        TourPath.newTargetline = "";
        ScriptRunning = false;
        detected = false;
        StopCoroutine("View_Deck2"); 

    }
    IEnumerator Stage() // audio check box
    {
        switch (dev)
        {

            case "Tagalog Compact":

                texts = "";
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                    choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "Tagalog Descriptive":

                audioSource.Play();
                texts = "";

                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                 choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Compact":

                audioSource.Play();

                texts = "";

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }



                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Descriptive":
                audioSource.Play();



                texts = "";

                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                  choice2.GetComponentInChildren<TMP_Text>().text = "";*/
                break;

            default:
                // Handle unknown POI 
                break;


        }

        TourPath.newTargetline = "";
        ScriptRunning = false;
        detected = false;
        StopCoroutine("Stage");


    }
    IEnumerator Toilet() // audio check box
    {
        switch (dev)
        {

            case "Tagalog Compact":

                texts = "";
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


              

                break;

            case "Tagalog Descriptive":

                audioSource.Play();
                texts = "";

                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


              

                break;

            case "English Compact":

                audioSource.Play();

                texts = "";

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }



           

                break;

            case "English Descriptive":
                audioSource.Play();



                texts = "";

                break;

            default:
                // Handle unknown POI 
                break;


        }

        TourPath.newTargetline = "";
        ScriptRunning = false;
        detected = false;
        StopCoroutine("Toilet");


    }
    IEnumerator Foods() // audio check box
    {
        switch (dev)
        {

            case "Tagalog Compact":

                texts = "";
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                    choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "Tagalog Descriptive":

                audioSource.Play();
                texts = "";

                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                 choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Compact":

                audioSource.Play();

                texts = "";

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }



                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Descriptive":
                audioSource.Play();



                texts = "";

                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                  choice2.GetComponentInChildren<TMP_Text>().text = "";*/
                break;

            default:
                // Handle unknown POI 
                break;


        }

        TourPath.newTargetline = "";
        ScriptRunning = false;
        detected = false;
        StopCoroutine("Foods");


    }





    IEnumerator Wave() // MO
    {
        ScriptRunning = true;
        currenttext = "";
        subtitleText.text = "";
        choice1.SetActive(false);
        choice2.SetActive(false);
        paneltext.SetActive(true);
        guide.SetActive(true);

        switch (dev)
        {

            case "Tagalog Compact":
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.wave.substext[0];

                audioSource.clip = attractions.wave.subvoice[0];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }


                next.SetActive(true);

                break;

            case "Tagalog Descriptive":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.wave.substext[1];

                audioSource.clip = attractions.wave.subvoice[1];
                audioSource.Play();

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                next.SetActive(true);

                break;

            case "English Compact":
                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.wave.subvoice[2];
                texts = attractions.wave.substext[2];
                audioSource.Play();
               

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                next.SetActive(true);

                break;

            case "English Descriptive":

                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.wave.subvoice[3];
                texts = attractions.wave.substext[3];
                audioSource.Play();

              

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                next.SetActive(true);
                break;

            default:
                // Handle unknown POI 
                break;



        }
        LastImage = "Wave_Pool";
        TourPath.newTargetline = "";
       
        detected = false;
        StopCoroutine(Wave());
    }
    IEnumerator Jurassic_Pool() // 
    {
        ScriptRunning = true;
        currenttext = "";
        subtitleText.text = "";
        choice1.SetActive(false);
        choice2.SetActive(false);
        paneltext.SetActive(true);
        guide.SetActive(true);

        switch (dev)
        {

            case "Tagalog Compact":
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.jurassic_pool.substext[0];

                audioSource.clip = attractions.jurassic_pool.subvoice[0];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }


                next.SetActive(true);

                break;

            case "Tagalog Descriptive":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.jurassic_pool.substext[1];

                audioSource.clip = attractions.jurassic_pool.subvoice[1];
                audioSource.Play();

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                next.SetActive(true);

                break;

            case "English Compact":
                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.jurassic_pool.subvoice[2];
                texts = attractions.jurassic_pool.substext[2];
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                next.SetActive(true);

                break;

            case "English Descriptive":

                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.jurassic_pool.subvoice[3];
                texts = attractions.jurassic_pool.substext[3];
                audioSource.Play();



                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                next.SetActive(true);
                break;

            default:
                // Handle unknown POI 
                break;



        }
        LastImage = "Jurrasic_Pool";
        TourPath.newTargetline = "";
       
        detected = false;
        StopCoroutine(Jurassic_Pool());

    }
    IEnumerator Infinity_Pool() // pic
    {
        ScriptRunning = true;
        currenttext = "";
        subtitleText.text = "";
        choice1.SetActive(false);
        choice2.SetActive(false);
        paneltext.SetActive(true);
        guide.SetActive(true);
        switch (dev)
        {

            case "Tagalog Compact":
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.infinity.substext[0];

                audioSource.clip = attractions.infinity.subvoice[0];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }


                next.SetActive(true);

                break;

            case "Tagalog Descriptive":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.infinity.substext[1];

                audioSource.clip = attractions.infinity.subvoice[1];
                audioSource.Play();

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                next.SetActive(true);

                break;

            case "English Compact":

                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.infinity.subvoice[2];
                texts = attractions.infinity.substext[2];
                audioSource.Play();

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                next.SetActive(true);

                break;

            case "English Descriptive":

                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.infinity.subvoice[3];
                texts = attractions.infinity.substext[3];
                audioSource.Play();



                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                next.SetActive(true);
                break;

            default:
                // Handle unknown POI 
                break;



        }
        LastImage = "Infinity_Pool";
        TourPath.newTargetline = "";

        detected = false;
        StopCoroutine(Infinity_Pool());
    }
    IEnumerator Adult_Pool() // 
    {
        ScriptRunning = true;
        currenttext = "";
        subtitleText.text = "";
        choice1.SetActive(false);
        choice2.SetActive(false);
        paneltext.SetActive(true);
        guide.SetActive(true);

        switch (dev)
        {

            case "Tagalog Compact":
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.adult.substext[0];

                audioSource.clip = attractions.adult.subvoice[0];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }


                next.SetActive(true);

                break;

            case "Tagalog Descriptive":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.adult.substext[1];

                audioSource.clip = attractions.adult.subvoice[1];
                audioSource.Play();

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                next.SetActive(true);

                break;

            case "English Compact":
                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.adult.subvoice[2];
                audioSource.Play();
                texts = attractions.adult.substext[2];

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
      
                next.SetActive(true);

                break;

            case "English Descriptive":

                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.adult.subvoice[3];
                audioSource.Play();

                texts = attractions.adult.substext[3];

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                next.SetActive(true);
                break;

            default:
                // Handle unknown POI 
                break;


        }
        LastImage = "Adult";
        TourPath.newTargetline = "";
       
        detected = false;
        StopCoroutine(Adult_Pool());

    }
    IEnumerator Minion_Pool() // pic
    {
        ScriptRunning = true;
        currenttext = "";
        subtitleText.text = "";
        choice1.SetActive(false);
        choice2.SetActive(false);
        paneltext.SetActive(true);
        guide.SetActive(true);

        switch (dev)
        {

            case "Tagalog Compact":
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.minions_pool.substext[0];

                audioSource.clip = attractions.minions_pool.subvoice[0];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }


                next.SetActive(true);

                break;

            case "Tagalog Descriptive":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.minions_pool.substext[1];

                audioSource.clip = attractions.minions_pool.subvoice[1];
                audioSource.Play();

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                next.SetActive(true);

                break;

            case "English Compact":
                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.minions_pool.subvoice[2];
                audioSource.Play();
                texts = attractions.minions_pool.substext[2];

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                next.SetActive(true);

                break;

            case "English Descriptive":

                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.minions_pool.subvoice[3];
                audioSource.Play();

                texts = attractions.minions_pool.substext[3];

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                next.SetActive(true);
                break;

            default:
                // Handle unknown POI 
                break;


        }
        LastImage = "Minion_Pool";
        TourPath.newTargetline = "";

        detected = false;
        StopCoroutine(Minion_Pool());
    }
    IEnumerator Twin_Pool() // pic
    {
        switch (dev)
        {

            case "Tagalog Compact":

                texts = "";
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                    choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "Tagalog Descriptive":

                audioSource.Play();
                texts = "";

                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                 choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Compact":

                audioSource.Play();

                texts = "";

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }



                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Descriptive":
                audioSource.Play();



                texts = "";

                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                  choice2.GetComponentInChildren<TMP_Text>().text = "";*/
                break;

            default:
                // Handle unknown POI 
                break;


        }

        TourPath.newTargetline = "";
       
        detected = false;
        StopCoroutine("Twin_Pool");

    }
    IEnumerator Batanes_Pool() // 
    {
        ScriptRunning = true;
        currenttext = "";
        subtitleText.text = "";
        choice1.SetActive(false);
        choice2.SetActive(false);
        paneltext.SetActive(true);
        guide.SetActive(true);

        switch (dev)
        {

            case "Tagalog Compact":
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.batanes_pool.substext[0];
                audioSource.clip = attractions.batanes_pool.subvoice[0];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }


                next.SetActive(true);

                break;

            case "Tagalog Descriptive":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.batanes_pool.substext[1];
                audioSource.clip = attractions.batanes_pool.subvoice[1];
                audioSource.Play();

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                next.SetActive(true);

                break;

            case "English Compact":
                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.batanes_pool.subvoice[2];
                texts = attractions.batanes_pool.substext[2];
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                next.SetActive(true);

                break;

            case "English Descriptive":

                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.batanes_pool.subvoice[3];
                texts = attractions.batanes_pool.substext[3];
                audioSource.Play();



                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                next.SetActive(true);
                break;

            default:
                // Handle unknown POI 
                break;



        }
        LastImage = "Batanes_Pool";
        TourPath.newTargetline = "";
       
        detected = false;
        StopCoroutine(Batanes_Pool());

    }
    IEnumerator Avatar_Pool() //
    {
        ScriptRunning = true;
        currenttext = "";
        subtitleText.text = "";
        choice1.SetActive(false);
        choice2.SetActive(false);
        paneltext.SetActive(true);
        guide.SetActive(true);

        switch (dev)
        {

            case "Tagalog Compact":
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.avatar.substext[0];
                audioSource.clip = attractions.avatar.subvoice[0];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }


                next.SetActive(true);

                break;

            case "Tagalog Descriptive":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.avatar.substext[1];

                audioSource.clip = attractions.avatar.subvoice[1];
                audioSource.Play();

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                next.SetActive(true);

                break;

            case "English Compact":
                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.avatar.subvoice[2];
                texts = attractions.avatar.substext[2];
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                next.SetActive(true);

                break;

            case "English Descriptive":

                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.avatar.subvoice[3];
                texts = attractions.avatar.substext[3];
                audioSource.Play();



                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                next.SetActive(true);
                break;

            default:
                // Handle unknown POI 
                break;



        }
        LastImage = "Avatar";
        TourPath.newTargetline = "";
       
        detected = false;
        StopCoroutine(Avatar_Pool());

    }
    IEnumerator Batman_Pool() // 
    {
        ScriptRunning = true;
        currenttext = "";
        subtitleText.text = "";
        choice1.SetActive(false);
        choice2.SetActive(false);
        paneltext.SetActive(true);
        guide.SetActive(true);

        switch (dev)
        {

            case "Tagalog Compact":
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.batmanCave.substext[0];
                audioSource.clip = attractions.batmanCave.subvoice[0];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }


                next.SetActive(true);

                break;

            case "Tagalog Descriptive":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.batmanCave.substext[1];

                audioSource.clip = attractions.batmanCave.subvoice[1];
                audioSource.Play();

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                next.SetActive(true);

                break;

            case "English Compact":
                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.batmanCave.subvoice[2];
                texts = attractions.batmanCave.substext[2];
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                next.SetActive(true);

                break;

            case "English Descriptive":

                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.batmanCave.subvoice[3];
                texts = attractions.batmanCave.substext[3];
                audioSource.Play();



                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                next.SetActive(true);
                break;

            default:
                // Handle unknown POI 
                break;



        }
        LastImage = "Batman";
        TourPath.newTargetline = "";
       
        detected = false;
        StopCoroutine(Batman_Pool());


    }
    IEnumerator Castle_Pool() // 
    {
        ScriptRunning = true;
        currenttext = "";
        subtitleText.text = "";
        choice1.SetActive(false);
        choice2.SetActive(false);
        paneltext.SetActive(true);
        guide.SetActive(true);

        switch (dev)
        {

            case "Tagalog Compact":
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.castle_pool.substext[0];
                audioSource.clip = attractions.castle_pool.subvoice[0];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }


                next.SetActive(true);

                break;

            case "Tagalog Descriptive":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.castle_pool.substext[1];

                audioSource.clip = attractions.castle_pool.subvoice[1];
                audioSource.Play();

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                next.SetActive(true);

                break;

            case "English Compact":
                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.castle_pool.subvoice[2];
                texts = attractions.castle_pool.substext[2];
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                next.SetActive(true);

                break;

            case "English Descriptive":

                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.castle_pool.subvoice[3];
                texts = attractions.castle_pool.substext[3];
                audioSource.Play();



                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                next.SetActive(true);
                break;

            default:
                // Handle unknown POI 
                break;



        }
        LastImage = "Castle_Pool";
        TourPath.newTargetline = "";
       
        detected = false;
        StopCoroutine(Castle_Pool());


    }
    IEnumerator Kiddie_Pool() // 
    {
        ScriptRunning = true;
        currenttext = "";
        subtitleText.text = "";
        choice1.SetActive(false);
        choice2.SetActive(false);
        paneltext.SetActive(true);
        guide.SetActive(true);

        switch (dev)
        {

            case "Tagalog Compact":
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.kiddie_pool.substext[0];

                audioSource.clip = attractions.kiddie_pool.subvoice[0];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }


                next.SetActive(true);

                break;

            case "Tagalog Descriptive":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.kiddie_pool.substext[1];

                audioSource.clip = attractions.kiddie_pool.subvoice[1];
                audioSource.Play();

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                next.SetActive(true);

                break;

            case "English Compact":
                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.kiddie_pool.subvoice[2];
                texts = attractions.kiddie_pool.substext[2];
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                next.SetActive(true);

                break;

            case "English Descriptive":

                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.kiddie_pool.subvoice[3];
                texts = attractions.kiddie_pool.substext[3];
                audioSource.Play();



                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                next.SetActive(true);
                break;

            default:
                // Handle unknown POI 
                break;



        }
        LastImage = "Kiddie_Pool";
        TourPath.newTargetline = "";
       
        detected = false;
        StopCoroutine(Kiddie_Pool());


    }




    IEnumerator Tagaytay_Cottage() // picx
    {
        switch (dev)
        {

            case "Tagalog Compact":

                texts = "";
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                    choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "Tagalog Descriptive":

                audioSource.Play();
                texts = "";

                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                 choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Compact":

                audioSource.Play();

                texts = "";

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }



                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Descriptive":
                audioSource.Play();



                texts = "";

                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                  choice2.GetComponentInChildren<TMP_Text>().text = "";*/
                break;

            default:
                // Handle unknown POI 
                break;


        }

        TourPath.newTargetline = "";
       
        detected = false;
        StopCoroutine("Tagaytay_Cottage");

    }
    IEnumerator Camiguin_Cottage() // pic
    {
        switch (dev)
        {

            case "Tagalog Compact":

                texts = "";
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                    choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "Tagalog Descriptive":

                audioSource.Play();
                texts = "";

                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                 choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Compact":

                audioSource.Play();

                texts = "";

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }



                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Descriptive":
                audioSource.Play();



                texts = "";

                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                  choice2.GetComponentInChildren<TMP_Text>().text = "";*/
                break;

            default:
                // Handle unknown POI 
                break;


        }

        TourPath.newTargetline = "";
       
        detected = false;
        StopCoroutine("Camiguin_Cottage");

    }
    IEnumerator Calatagan_Cottage() // 
    {

        ScriptRunning = true;
        currenttext = "";
        subtitleText.text = "";
        choice1.SetActive(false);
        choice2.SetActive(false);
        paneltext.SetActive(true);
        guide.SetActive(true);

        switch (dev)
        {

            case "Tagalog Compact":
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.calatagan.substext[0];
                audioSource.clip = attractions.calatagan.subvoice[0];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                }


                next.SetActive(true);

                break;

            case "Tagalog Descriptive":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.calatagan.substext[1];

                audioSource.clip = attractions.calatagan.subvoice[1];
                audioSource.Play();

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }
                next.SetActive(true);

                break;

            case "English Compact":
                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.calatagan.subvoice[2];
                texts = attractions.calatagan.substext[2];
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }

                next.SetActive(true);

                break;

            case "English Descriptive":

                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.calatagan.subvoice[3];
                texts = attractions.calatagan.substext[3];
                audioSource.Play();



                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }

                next.SetActive(true);
                break;

            default:
                // Handle unknown POI 
                break;



        }
        LastImage = "Calatagan";
        TourPath.newTargetline = "";
        detected = false;
        StopCoroutine(Calatagan_Cottage());



    }
    IEnumerator Subic_Cottage() // pic
    {
        switch (dev)
        {

            case "Tagalog Compact":

                texts = "";
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                    choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "Tagalog Descriptive":

                audioSource.Play();
                texts = "";

                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                 choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Compact":

                audioSource.Play();

                texts = "";

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }



                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Descriptive":
                audioSource.Play();



                texts = "";

                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                  choice2.GetComponentInChildren<TMP_Text>().text = "";*/
                break;

            default:
                // Handle unknown POI 
                break;


        }

        TourPath.newTargetline = "";
       
        detected = false;
        StopCoroutine("Subic_Cottage");

    }
    IEnumerator Boracay_Cottage() // 
    {
        ScriptRunning = true;
        currenttext = "";
        subtitleText.text = "";
        choice1.SetActive(false);
        choice2.SetActive(false);

        switch (dev)
        {

            case "Tagalog Compact":
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.boracayCottage.substext[0];

                audioSource.clip = attractions.boracayCottage.subvoice[0];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }


                next.SetActive(true);

                break;

            case "Tagalog Descriptive":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.boracayCottage.substext[1];

                audioSource.clip = attractions.boracayCottage.subvoice[1];
                audioSource.Play();

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                next.SetActive(true);

                break;

            case "English Compact":
                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.boracayCottage.subvoice[2];
                texts = attractions.boracayCottage.substext[2];
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                next.SetActive(true);

                break;

            case "English Descriptive":

                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.boracayCottage.subvoice[3];
                texts = attractions.boracayCottage.substext[3];
                audioSource.Play();



                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                next.SetActive(true);
                break;

            default:
                // Handle unknown POI 
                break;



        }
        LastImage = "Boracay_Cottage";
        TourPath.newTargetline = "";
       
        detected = false;
        StopCoroutine(Boracay_Cottage());

    }
    IEnumerator Gazeeboo_Cottage() // 
    {
        ScriptRunning = true;
        currenttext = "";
        subtitleText.text = "";
        choice1.SetActive(false);
        choice2.SetActive(false);
        paneltext.SetActive(true);
        guide.SetActive(true);

        switch (dev)
        {

            case "Tagalog Compact":
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.gazebo.substext[0];
                audioSource.clip = attractions.gazebo.subvoice[0];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }


                next.SetActive(true);

                break;

            case "Tagalog Descriptive":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.gazebo.substext[1];

                audioSource.clip = attractions.gazebo.subvoice[1];
                audioSource.Play();

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                next.SetActive(true);

                break;

            case "English Compact":
                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.gazebo.subvoice[2];
                texts = attractions.gazebo.substext[2];
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                next.SetActive(true);

                break;

            case "English Descriptive":

                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.gazebo.subvoice[3];
                texts = attractions.gazebo.substext[3];
                audioSource.Play();



                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                next.SetActive(true);
                break;

            default:
                // Handle unknown POI 
                break;



        }
        LastImage = "Gazebo";
        TourPath.newTargetline = "";
       
        detected = false;
        StopCoroutine(Gazeeboo_Cottage());

    }
    IEnumerator Jurassic_Cottage() // piv
    {
        switch (dev)
        {

            case "Tagalog Compact":

                texts = "";
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                    choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "Tagalog Descriptive":

                audioSource.Play();
                texts = "";

                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                 choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Compact":

                audioSource.Play();

                texts = "";

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }



                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Descriptive":
                audioSource.Play();



                texts = "";

                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                  choice2.GetComponentInChildren<TMP_Text>().text = "";*/
                break;

            default:
                // Handle unknown POI 
                break;


        }

        TourPath.newTargetline = "";
       
        detected = false;
        StopCoroutine("Jurassic_Cottage");


    }
    IEnumerator Jurassic_Hut() // pic
    {
        switch (dev)
        {

            case "Tagalog Compact":

                texts = "";
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                    choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "Tagalog Descriptive":

                audioSource.Play();
                texts = "";

                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                 choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Compact":

                audioSource.Play();

                texts = "";

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }



                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Descriptive":
                audioSource.Play();



                texts = "";

                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                  choice2.GetComponentInChildren<TMP_Text>().text = "";*/
                break;

            default:
                // Handle unknown POI 
                break;


        }

        TourPath.newTargetline = "";
       
        detected = false;
        StopCoroutine("Jurassic_Hut");


    }
    IEnumerator Apayo_Cottage() // MO
    {
        ScriptRunning = true;
        currenttext = "";
        subtitleText.text = "";
        choice1.SetActive(false);
        choice2.SetActive(false);
        paneltext.SetActive(true);
        guide.SetActive(true);

        switch (dev)
        {

            case "Tagalog Compact":
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.apayo.substext[0];

                audioSource.clip = attractions.apayo.subvoice[0];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }


                next.SetActive(true);

                break;

            case "Tagalog Descriptive":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.apayo.substext[1];

                audioSource.clip = attractions.apayo.subvoice[1];
                audioSource.Play();

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                next.SetActive(true);

                break;

            case "English Compact":
                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.apayo.subvoice[2];
                texts = attractions.apayo.substext[2];
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                next.SetActive(true);

                break;

            case "English Descriptive":

                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.apayo.subvoice[3];
                texts = attractions.apayo.substext[3];
                audioSource.Play();



                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                next.SetActive(true);
                break;

            default:
                // Handle unknown POI 
                break;



        }
        LastImage = "Apayao";
        TourPath.newTargetline = "";
       
        detected = false;
        StopCoroutine(Apayo_Cottage());

    }
    IEnumerator Baler_Cottage() // x
    {
        ScriptRunning = true;
        currenttext = "";
        subtitleText.text = "";
        choice1.SetActive(false);
        choice2.SetActive(false);
        paneltext.SetActive(true);
        guide.SetActive(true);

        switch (dev)
        {

            case "Tagalog Compact":
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.balerCottage.substext[0];

                audioSource.clip = attractions.balerCottage.subvoice[0];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }


                next.SetActive(true);

                break;

            case "Tagalog Descriptive":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.balerCottage.substext[1];

                audioSource.clip = attractions.balerCottage.subvoice[1];
                audioSource.Play();

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                next.SetActive(true);

                break;

            case "English Compact":
                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.balerCottage.subvoice[2];
                texts = attractions.balerCottage.substext[2];
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                next.SetActive(true);

                break;

            case "English Descriptive":

                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.balerCottage.subvoice[3];
                texts = attractions.balerCottage.substext[3];
                audioSource.Play();



                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                next.SetActive(true);
                break;

            default:
                // Handle unknown POI 
                break;



        }
        LastImage = "Baler";
        TourPath.newTargetline = "";
       
        detected = false;
        StopCoroutine(Baler_Cottage());

    }



    IEnumerator Hulk_Statue() // x
    {
        ScriptRunning = true;
        currenttext = "";
        subtitleText.text = "";
        choice1.SetActive(false);
        choice2.SetActive(false);
        paneltext.SetActive(true);
        guide.SetActive(true);
        switch (dev)
        {

            case "Tagalog Compact":
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.hulk.substext[0];
                audioSource.clip = attractions.hulk.subvoice[0];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.hulk.question[0];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.hulk.question[1];

                break;

            case "Tagalog Descriptive":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.hulk.substext[1];
                audioSource.clip =  attractions.hulk.subvoice[1];
                audioSource.Play();

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.GetComponentInChildren<TMP_Text>().text =  attractions.hulk.question[2];
                choice2.GetComponentInChildren<TMP_Text>().text =  attractions.hulk.question[3];

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                break;

            case "English Compact":
                currenttext = "";
                subtitleText.text = "";
             
                texts =  attractions.hulk.substext[2];
                audioSource.clip =  attractions.hulk.subvoice[2];
                audioSource.Play();

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text =  attractions.hulk.question[4];
                choice2.GetComponentInChildren<TMP_Text>().text =  attractions.hulk.question[5];

                break;

            case "English Descriptive":

                currenttext = "";
                subtitleText.text = "";
            

                texts =  attractions.hulk.substext[3];
                audioSource.clip =  attractions.hulk.subvoice[3];
                audioSource.Play();

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text =  attractions.hulk.question[6];
                choice2.GetComponentInChildren<TMP_Text>().text =  attractions.hulk.question[7];
                break;

            default:
                // Handle unknown POI 
                break;


        }
        LastImage = "Hulk";
        TourPath.newTargetline = "";
        Debug.Log("STOP");
        detected = false;
        StopCoroutine(Hulk_Statue());
    }
    IEnumerator Globe_Statue() {

        ScriptRunning = true;
        currenttext = "";
        subtitleText.text = "";
        choice1.SetActive(false);
        choice2.SetActive(false);
        paneltext.SetActive(true);
        guide.SetActive(true);

        switch (dev)
        {

            case "Tagalog Compact":
          
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.globe.substext[0];
                audioSource.clip = attractions.globe.subvoice[0];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.globe.question[0];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.globe.question[1];

                break;

            case "Tagalog Descriptive":

                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.globe.subvoice[1];
                texts = attractions.globe.substext[1];
                audioSource.Play();
             

                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.globe.question[2];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.globe.question[3];

                break;

            case "English Compact":
                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.globe.subvoice[2];
                texts = attractions.globe.substext[2];
                audioSource.Play();
              

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.globe.question[4];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.globe.question[5];

                break;

            case "English Descriptive":
               
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.globe.substext[3];
                audioSource.clip = attractions.globe.subvoice[3];
                audioSource.Play();

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.globe.question[6];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.globe.question[7];
                break;

            default:
                // Handle unknown POI 
                break;


        }

        TourPath.newTargetline = "";
        LastImage = "Globe";
        next.SetActive(true);
        detected = false;
        StopCoroutine(Globe_Statue());

    }
    IEnumerator Bumblebee_Statue() {
        switch (dev)
        {

            case "Tagalog Compact":

                texts = "";
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                    choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "Tagalog Descriptive":

                audioSource.Play();
                texts = "";

                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                 choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Compact":

                audioSource.Play();

                texts = "";

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }



                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Descriptive":
                audioSource.Play();



                texts = "";

                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                  choice2.GetComponentInChildren<TMP_Text>().text = "";*/
                break;

            default:
                // Handle unknown POI 
                break;


        }

        TourPath.newTargetline = "";
       
        detected = false;
        StopCoroutine("Bumblebee_Statue");
    }
    IEnumerator Marvel_Statue()
    {
        switch (dev)
        {

            case "Tagalog Compact":

                texts = "";
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                    choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "Tagalog Descriptive":

                audioSource.Play();
                texts = "";

                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                 choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Compact":

                audioSource.Play();

                texts = "";

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }



                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Descriptive":
                audioSource.Play();



                texts = "";

                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                  choice2.GetComponentInChildren<TMP_Text>().text = "";*/
                break;

            default:
                // Handle unknown POI 
                break;


        }

        TourPath.newTargetline = "";
       
        detected = false;
        StopCoroutine("Marvel_Statue");
    }
    IEnumerator Avenger_Statue()
    {
        switch (dev)
        {

            case "Tagalog Compact":

                texts = "";
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                    choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "Tagalog Descriptive":

                audioSource.Play();
                texts = "";

                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                 choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Compact":

                audioSource.Play();

                texts = "";

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }



                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Descriptive":
                audioSource.Play();



                texts = "";

                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                  choice2.GetComponentInChildren<TMP_Text>().text = "";*/
                break;

            default:
                // Handle unknown POI 
                break;


        }

        TourPath.newTargetline = "";
       
        detected = false;
        StopCoroutine("Avenger_Statue");
    }
    IEnumerator Jones_Statue()//piv
    {
        switch (dev)
        {

            case "Tagalog Compact":

                texts = "";
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                    choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "Tagalog Descriptive":

                audioSource.Play();
                texts = "";

                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                 choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Compact":

                audioSource.Play();

                texts = "";

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }



                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Descriptive":
                audioSource.Play();



                texts = "";

                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                  choice2.GetComponentInChildren<TMP_Text>().text = "";*/
                break;

            default:
                // Handle unknown POI 
                break;


        }

        TourPath.newTargetline = "";
       
        detected = false;
        StopCoroutine("Jones_Statue");
    }
    IEnumerator Jurassic_Statue()
    {
        switch (dev)
        {

            case "Tagalog Compact":

                texts = "";
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                    choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "Tagalog Descriptive":

                audioSource.Play();
                texts = "";

                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                 choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Compact":

                audioSource.Play();

                texts = "";

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }



                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Descriptive":
                audioSource.Play();



                texts = "";

                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                  choice2.GetComponentInChildren<TMP_Text>().text = "";*/
                break;

            default:
                // Handle unknown POI 
                break;


        }

        TourPath.newTargetline = "";
       
        detected = false;
        StopCoroutine("Jurassic_Statue");
    }



    //QNA are the same
    IEnumerator Baler_Location() // audio check box
    {
        ScriptRunning = true;
        currenttext = "";
        subtitleText.text = "";
        choice1.SetActive(false);
        choice2.SetActive(false);
        switch (dev)
        {

            case "Tagalog Compact":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.vroom.substext[0];
                audioSource.clip = attractions.vroom.subvoice[0];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.vroom.question[0];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.vroom.question[1];

                break;

            case "Tagalog Descriptive":

                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.vroom.subvoice[1];
                texts = attractions.vroom.substext[1];
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.vroom.question[0];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.vroom.question[1];

                break;

            case "English Compact":
                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.vroom.subvoice[2];
                texts = attractions.vroom.substext[2];
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.vroom.question[0];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.vroom.question[1];

                break;

            case "English Descriptive":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.vroom.substext[3];
                audioSource.clip = attractions.vroom.subvoice[3];
                audioSource.Play();

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.vroom.question[0];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.vroom.question[1];
                break;

            default:
                // Handle unknown POI 
                break;


        }

        TourPath.newTargetline = "";
        LastImage = "Vigan";
        next.SetActive(true);
        detected = false;
        StopCoroutine(Baler_Location());


    }
    IEnumerator Vigan_Room() // audio check box
    {
        ScriptRunning = true;
        currenttext = "";
        subtitleText.text = "";
        choice1.SetActive(false);
        choice2.SetActive(false);
        paneltext.SetActive(true);
        guide.SetActive(true);
        switch (dev)
        {

            case "Tagalog Compact":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.vroom.substext[0];
              /*  audioSource.clip = attractions.vroom.subvoice[0];
                audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.vroom.question[0];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.vroom.question[1];

                break;

            case "Tagalog Descriptive":

                currenttext = "";
                subtitleText.text = "";
              /*  audioSource.clip = attractions.vroom.subvoice[1];
                texts = attractions.vroom.substext[1];*/
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.vroom.question[0];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.vroom.question[1];

                break;

            case "English Compact":
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.vroom.substext[2];
                audioSource.clip = attractions.vroom.subvoice[0];
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.vroom.question[2];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.vroom.question[3];

                break;

            case "English Descriptive":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.vroom.substext[3];
                audioSource.clip = attractions.vroom.subvoice[1];
                audioSource.Play();

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.vroom.question[2];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.vroom.question[3];
                break;

            default:
                // Handle unknown POI 
                break;


        }

        TourPath.newTargetline = "";
        LastImage = "Vigan";
        next.SetActive(true);
        detected = false;
        StopCoroutine(Vigan_Room());


    }
    IEnumerator Batanes_Room() // audio check box
    {
        ScriptRunning = true;
        currenttext = "";
        subtitleText.text = "";
        choice1.SetActive(false);
        choice2.SetActive(false);
        paneltext.SetActive(true);
        guide.SetActive(true);
        switch (dev)
        {

            case "Tagalog Compact":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.broom.substext[0];
              /*  audioSource.clip = attractions.broom.subvoice[0];
                audioSource.Play();*/
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.broom.question[0];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.broom.question[1];

                break;

            case "Tagalog Descriptive":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.broom.substext[1];
              /*  audioSource.clip = attractions.broom.subvoice[1];
                audioSource.Play();*/


                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.broom.question[0];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.broom.question[1];

                break;

            case "English Compact":
                currenttext = "";
                subtitleText.text = "";
                texts = attractions.broom.substext[2];
             /*   audioSource.clip = attractions.broom.subvoice[2];
                audioSource.Play();*/


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.broom.question[2];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.broom.question[3];

                break;

            case "English Descriptive":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.broom.substext[3];
              /*  audioSource.clip = attractions.broom.subvoice[3];
                audioSource.Play();*/

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.broom.question[2];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.broom.question[3];
                break;

            default:
                // Handle unknown POI 
                break;


        }

        TourPath.newTargetline = "";
        LastImage = "BatanesRoom";
        next.SetActive(true);
        detected = false;
        StopCoroutine(Batanes_Room());


    }
    IEnumerator BatanesDormRoom() // audio check box
    {
        ScriptRunning = true;
        currenttext = "";
        subtitleText.text = "";
        choice1.SetActive(false);
        choice2.SetActive(false);
        paneltext.SetActive(true);
        guide.SetActive(true);
        switch (dev)
        {

            case "Tagalog Compact":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.bdroom.substext[0];
                audioSource.clip = attractions.bdroom.subvoice[0];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.bdroom.question[0];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.bdroom.question[1];

                break;

            case "Tagalog Descriptive":

                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.bdroom.subvoice[0];
                texts = attractions.bdroom.substext[1];
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.bdroom.question[0];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.bdroom.question[1];

                break;

            case "English Compact":
                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.bdroom.subvoice[1];
                texts = attractions.bdroom.substext[2];
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.bdroom.question[2];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.bdroom.question[3];

                break;

            case "English Descriptive":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.bdroom.substext[3];
             /*   audioSource.clip = attractions.bdroom.subvoice[3];
                audioSource.Play();*/

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.bdroom.question[2];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.bdroom.question[3];
                break;

            default:
                // Handle unknown POI 
                break;


        }

        TourPath.newTargetline = "";
        LastImage = "BatanesDormRoom";
        next.SetActive(true);
        detected = false;
        StopCoroutine(BatanesDormRoom());


    }
    IEnumerator Bohol_Room() // audio check box
    {
        ScriptRunning = true;
        currenttext = "";
        subtitleText.text = "";
        choice1.SetActive(false);
        choice2.SetActive(false);
        paneltext.SetActive(true);
        guide.SetActive(true);
        switch (dev)
        {

            case "Tagalog Compact":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.boholroom.substext[0];
                audioSource.clip = attractions.boholroom.subvoice[0];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.boholroom.question[0];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.boholroom.question[1];

                break;

            case "Tagalog Descriptive":

                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.boholroom.subvoice[1];
                texts = attractions.boholroom.substext[1];
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.boholroom.question[0];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.boholroom.question[1];

                break;

            case "English Compact":
                currenttext = "";
                subtitleText.text = "";
             
                texts = attractions.boholroom.substext[2];
             /*   audioSource.clip = attractions.boholroom.subvoice[2];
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

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.boholroom.question[2];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.boholroom.question[3];

                break;

            case "English Descriptive":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.boholroom.substext[3];
               /* audioSource.clip = attractions.boholroom.subvoice[3];
                audioSource.Play();*/

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.boholroom.question[2];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.boholroom.question[3];
                break;

            default:
                // Handle unknown POI 
                break;


        }

        TourPath.newTargetline = "";
        LastImage = "BoholRoom";
        next.SetActive(true);
        detected = false;
        StopCoroutine(Bohol_Room());


    }
    IEnumerator ViewDeck_Room() // audio check box
    {
        switch (dev)
        {

            case "Tagalog Compact":

                texts = "";
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                    choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "Tagalog Descriptive":

                audioSource.Play();
                texts = "";

                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }


                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                 choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Compact":

                audioSource.Play();

                texts = "";

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                }



                /* choice1.GetComponentInChildren<TMP_Text>().text = "";
                choice2.GetComponentInChildren<TMP_Text>().text = "";*/

                break;

            case "English Descriptive":
                audioSource.Play();



                texts = "";

                /*  choice1.GetComponentInChildren<TMP_Text>().text = "";
                  choice2.GetComponentInChildren<TMP_Text>().text = "";*/
                break;

            default:
                // Handle unknown POI 
                break;


        }

        TourPath.newTargetline = "";
       
        detected = false;
        StopCoroutine("ViewDeck_Room");


    }
    IEnumerator Baguio_Villa() // audio check box
    {
        ScriptRunning = true;
        currenttext = "";
        subtitleText.text = "";
        choice1.SetActive(false);
        choice2.SetActive(false);
        paneltext.SetActive(true);
        guide.SetActive(true);
        switch (dev)
        {

            case "Tagalog Compact":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.baguivilla.substext[0];
                audioSource.clip = attractions.baguivilla.subvoice[0];
                audioSource.Play();
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.baguivilla.question[0];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.baguivilla.question[1];

                break;

            case "Tagalog Descriptive":

                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.baguivilla.subvoice[1];
                texts = attractions.baguivilla.substext[1];
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.baguivilla.question[0];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.baguivilla.question[1];

                break;

            case "English Compact":
                currenttext = "";
                subtitleText.text = "";
                audioSource.clip = attractions.baguivilla.subvoice[2];
                texts = attractions.baguivilla.substext[2];
                audioSource.Play();


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.baguivilla.question[2];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.baguivilla.question[3];

                break;

            case "English Descriptive":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.baguivilla.substext[3];
                audioSource.clip = attractions.baguivilla.subvoice[3];
                audioSource.Play();

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.baguivilla.question[2];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.baguivilla.question[3];
                break;

            default:
                // Handle unknown POI 
                break;


        }

        TourPath.newTargetline = "";
        LastImage = "Baguio_Villa";
        next.SetActive(true);
        detected = false;
        StopCoroutine(Baguio_Villa());


    }
    IEnumerator Castle_Room() // audio check box
    {
        ScriptRunning = true;
        currenttext = "";
        subtitleText.text = "";
        choice1.SetActive(false);
        choice2.SetActive(false);
        paneltext.SetActive(true);
        guide.SetActive(true);
        switch (dev)
        {

            case "Tagalog Compact":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.croom.substext[0];
                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter;
                    subtitleText.text = currenttext;
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.croom.question[0];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.croom.question[1];

                break;

            case "Tagalog Descriptive":

                currenttext = "";
                subtitleText.text = "";
               
                texts = attractions.croom.substext[1];
            /*    audioSource.clip = attractions.croom.subvoice[1];
                audioSource.Play();*/


                foreach (char letter in texts.ToCharArray())
                {

                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.croom.question[0];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.croom.question[1];

                break;

            case "English Compact":
                currenttext = "";
                subtitleText.text = "";
            
                texts = attractions.croom.substext[2];
             /*   audioSource.clip = attractions.croom.subvoice[2];
                audioSource.Play();*/


                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.croom.question[2];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.croom.question[3];

                break;

            case "English Descriptive":

                currenttext = "";
                subtitleText.text = "";
                texts = attractions.croom.substext[3];
               /* audioSource.clip = attractions.croom.subvoice[3];
                audioSource.Play();*/

                foreach (char letter in texts.ToCharArray())
                {
                    currenttext += letter; // Add one letter at a time
                    subtitleText.text = currenttext; // Update the text component
                    yield return new WaitForSeconds(speed);
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = 0f;
                }

                choice1.SetActive(true);
                choice2.SetActive(true);
                next.SetActive(true);

                choice1.GetComponentInChildren<TMP_Text>().text = attractions.croom.question[2];
                choice2.GetComponentInChildren<TMP_Text>().text = attractions.croom.question[3];
                break;

            default:
                // Handle unknown POI 
                break;


        }

        TourPath.newTargetline = "";
        LastImage = "CastleRoom";
        next.SetActive(true);
        detected = false;
        StopCoroutine(Castle_Room());


    }

       
    public void blank()
    {

        next.SetActive(false);
        choice1.SetActive(false);
        choice2.SetActive(false);
        guide.SetActive(false);
        paneltext.SetActive(false);
        ScriptRunning = false;
        LastImage = "";
        checkimage.ImageName = "";
        detected = false;
        StopAllCoroutines();
        audioSource.Stop();
        qna.StopAllCoroutines();
        qna.audioSource.Stop();
        if (selectedguidemode.Equals("FreeRoam"))
        {
            freeroamntro();
        }

    }
    public void cnosub() {
        paneltext.SetActive(false);
    
    }
    IEnumerator FREnglish() // audio check box
    {
        paneltext.SetActive(true);
        Debug.Log("stopls");
        currenttext = "";
        subtitleText.text = "";
        string temp = "You are have chosen in Free Roam, Aim the camera to an atrraction and yappie should appear";
        foreach (char letter in temp.ToCharArray())
        {
            currenttext += letter; // Add one letter at a time
            subtitleText.text = currenttext; // Update the text component
            yield return new WaitForSeconds(speed);
            Canvas.ForceUpdateCanvases();
            scrollRect.verticalNormalizedPosition = 0f;

        }

        StopCoroutine(FREnglish());

    }

    IEnumerator FRTagalog() // audio check box
    {
        paneltext.SetActive(true);
        currenttext = "";
        subtitleText.text = "";
        string temp = "Ikaw ay nakasalukoyan naka Free Roam, itutok and kamera sa mga atraksyon at si Yappie ay mag sasalita";
        foreach (char letter in temp.ToCharArray())
        {
            currenttext += letter; // Add one letter at a time
            subtitleText.text = currenttext; // Update the text component
            yield return new WaitForSeconds(speed);
            Canvas.ForceUpdateCanvases();
            scrollRect.verticalNormalizedPosition = 0f;
        }
        StopCoroutine(FRTagalog());
    }

 

}
