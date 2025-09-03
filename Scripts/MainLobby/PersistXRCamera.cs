using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PersistXRCamera : MonoBehaviour
{
    private static PersistXRCamera instance;

    void Awake()
    {

        // Check if an instance of this object already exists
        if (instance == null)
        {
            // If not, set this as the instance and mark it to not be destroyed on load
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // Destroy any duplicate instances
            Destroy(gameObject);
        }
    }
}
