using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;

public class MainMenu : MonoBehaviour
{
  public void PlayGame() {
   
        LoaderUtility.Initialize();
        SceneManager.LoadScene(1);
      
    }
}
