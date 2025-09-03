using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class checkimage : MonoBehaviour
{
   [SerializeField] private ARTrackedImageManager trackedImageManager;

    public SubtitleManager subtitleManager;
    public static string ImageName;
    private void Awake()
    {
        ImageName = "";
        trackedImageManager = FindObjectOfType<ARTrackedImageManager>();
    }

    private void OnEnable()
    {
        trackedImageManager.trackedImagesChanged += OnTrackedImagesChanged;
    }

    private void OnDisable()
    {
        trackedImageManager.trackedImagesChanged -= OnTrackedImagesChanged;
    }

    private void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs eventArgs)
    {
        foreach (ARTrackedImage trackedImage in eventArgs.added)
        {
            UpdateImage(trackedImage);
        }

        foreach (ARTrackedImage trackedImage in eventArgs.updated)
        {
            UpdateImage(trackedImage);
        }

        foreach (ARTrackedImage trackedImage in eventArgs.removed)
        {
            trackedImage.gameObject.SetActive(false);
        }
    }

    private void UpdateImage(ARTrackedImage trackedImage)
    {

       ImageName = trackedImage.referenceImage.name;

         Debug.Log($"Detected image: {trackedImage.referenceImage.name}");

    }

    private void Update()
    {
        Debug.Log("Eto image mo: "+ ImageName);
    }



}
