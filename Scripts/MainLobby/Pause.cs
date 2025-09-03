using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;

public class NewBehaviourScript : MonoBehaviour
{
  public   GameObject pausepanel;
    public AudioSource ad;
    public void Pause() {

      
        pausepanel.SetActive(true);

        Time.timeScale = 0;
         ad.Pause();
    }
    public void Continue() {
        pausepanel.SetActive(false);
        Time.timeScale = 1;
        ad.UnPause();
      
    }


    public void ReturnToMenu()
    {
        LoaderUtility.Deinitialize();

        SceneManager.LoadSceneAsync(0);
       
     
    }


}
