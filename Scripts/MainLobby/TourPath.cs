using System.Collections;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using TMPro;
using Unity.VisualScripting;
//using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using static UnityEngine.GraphicsBuffer;

public class TourPath : MonoBehaviour
{
    [SerializeField]
    private Camera Minimap;
    [SerializeField]
    private GameObject[] POI2;
    public GameObject B1, B2, Nxt, guide, texts,trackinghold;
    public TMP_Text TrackingText;

    private NavMeshPath path; //obs
    private LineRenderer line; //line


    
    public OpeningSequence os;
    public SubtitleManager sm;
    public QnAScript qna;
    public static string newTargetline;
    public static string lastTargetline;
    string selectedguidemode;

    private Vector3 targetPosition = Vector3.zero;
    int currentTargetIndex = 1;
    private bool lineToggle = false;

    int ctr = 0;

    private void Start()
    {
        trackinghold.SetActive(true);
        
        selectedguidemode = PlayerPrefs.GetString("SelectedGuideMode");

        targetPosition = GameObject.Find("Hulk").transform.position;
        newTargetline = "Hulk";
        line = transform.GetComponent<LineRenderer>();
        path = new NavMeshPath();
        lastTargetline = newTargetline;
        Debug.Log("onTP" + newTargetline);
        TrackingText.text = "Currently Tracking: Hulk";
    }

    private void Update()
    {
        Line();
        Debug.Log("TP LAST : " + lastTargetline);
    }

    public void Line()
    {
        lineToggle = true;
        if (lineToggle)
        {
            NavMesh.CalculatePath(transform.position, targetPosition, NavMesh.AllAreas, path);
            line.positionCount = path.corners.Length;
            line.SetPositions(path.corners);
            line.enabled = true;
      
        }

    }





    public void SwitchTarget()
    {
        selectedguidemode = PlayerPrefs.GetString("SelectedGuideMode");
        // Debug.Log("HUr");
       
            ctr++;
        if (ctr < POI2.Length)
        {
            string newTarget = "";
            TrackingText.text = "Currently Tracking: " + newTarget;

            foreach (GameObject go in POI2)
            {


                GameObject target = POI2[currentTargetIndex];
                lastTargetline = target.name;
                newTarget = target.name;
                newTargetline = target.name;
                Debug.Log("New target: " + target.name);
            }



            if (selectedguidemode.Equals("Guided") && newTargetline.Equals("Main_Entrance"))
            {
                //  OpeningSequence.currentQuestionIndex++;
                os.DisplayQuestion();
                Debug.Log("oi");
            }

            currentTargetIndex = currentTargetIndex + 1;
            targetPosition = GameObject.Find(newTarget).transform.position;
            TrackingText.text = "Currently Tracking: " + newTarget;
        }
       

    }

    void SetNewTarget(GameObject target)//buton switch target
    {

         Line();
       /* StopCoroutine(Lines());
        StartCoroutine(Lines());*/

    }


}
