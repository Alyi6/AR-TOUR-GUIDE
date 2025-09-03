using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class KeepInView : MonoBehaviour
{
    public Camera arCamera;
    // public Vector3 offset = new Vector3(0, 0, 1);
    public UnityEvent onActionComplete;
    public float distanceFromCamera = 2.0f;
    public float rightOffset = 1.0f;

   /* public Vector2 startScreenPosition;
    public Vector2 endScreenPosition;


    public Vector3 startPosition;
    public Vector3 endPosition;
    public float duration = 5.0f; // duration in seconds
*/
    void Update()
    {

       /* arCamera = Camera.main;
        StartCoroutine(MoveOverTime());*/

//center screen object 
            Vector3 right = arCamera.transform.right;
             Vector3 forward = arCamera.transform.forward;
            Vector3 cameraPosition = arCamera.transform.position;

            Vector3 newPosition = cameraPosition + forward * distanceFromCamera + right * rightOffset;
        transform.position = newPosition;
        transform.rotation = Camera.main.transform.rotation;

      
        
        
        //     Update object's position
     

        // Optionally, ensure the object faces the camera
        //   transform.LookAt(arCamera.transform);
      //  transform.rotation = Quaternion.Euler(0f, Camera.main.transform.rotation.eulerAngles.y, 0f);

        /////////////////////////////////


        //  transform.position = arCamera.transform.position + arCamera.transform.forward * offset.z;
        // transform.rotation = Quaternion.LookRotation(arCamera.transform.forward, arCamera.transform.up);

        // Vector3 viewportPoint = Camera.main.WorldToViewportPoint(transform.position);
        // viewportPoint.x = Mathf.Clamp01(viewportPoint.x);
        //  viewportPoint.y = Mathf.Clamp01(viewportPoint.y);
        //  transform.position = Camera.main.ViewportToWorldPoint(viewportPoint);
        //  StartCoroutine(PerformAction());
    }



    /* IEnumerator MoveOverTime()
     {
         float elapsedTime = 0;
         Vector3 startWorldPosition = arCamera.ScreenToWorldPoint(new Vector3(startScreenPosition.x, startScreenPosition.y, arCamera.nearClipPlane));
         Vector3 endWorldPosition = arCamera.ScreenToWorldPoint(new Vector3(endScreenPosition.x, endScreenPosition.y, arCamera.nearClipPlane));

         while (elapsedTime < duration)
         {
             transform.position = Vector3.Lerp(startWorldPosition, endWorldPosition, elapsedTime / duration);
             elapsedTime += Time.deltaTime;
             yield return null;
         }
         transform.position = endWorldPosition;
     }*/






  /*  IEnumerator PerformAction()
    {
        // Simulate action duration
        yield return new WaitForSeconds(20.0f); // Example: wait for 5 seconds

        // Trigger the event after the action is complete
        onActionComplete.Invoke();
    }*/
}
