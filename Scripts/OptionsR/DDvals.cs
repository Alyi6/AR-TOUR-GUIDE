using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DDvals : MonoBehaviour
{
    /* public TMP_Dropdown subtitleDropdown;
    

     // String to store the selected subtitle
   
     void Start()
     {
             ApplySubtitle();
             OnSelect();
             OnSelect2();

     }


     // Called when the dropdown value changes
     public void OnSubtitleChanged()
     {
         int dpindex = subtitleDropdown.value;
        selectedSubtitle = subtitleDropdown.options[dpindex].text;
         ApplySubtitle();
     }




    


     public void ApplySubtitle()
     {
         PlayerPrefs.SetString("SelectedSubtitle", selectedSubtitle);

     }*/

    public List<Toggle> toggles = new();
    public List<Toggle> toggles2 = new();

    string selectedSubtitle = "English";
    string mode;
    string guide_mode;

    public Toggle[] togglez; // Assign your checkboxes in the Inspector
    public TMP_Dropdown dropdowns; // Assign your dropdowns in the Inspector


  
    private const string ToggleKeyPrefix = "ToggleState_";
    private const string DropdownKey = "SelectedDropdownValue";

    
    private void Start()
    {
       
        // Load toggle states from PlayerPrefs
        LoadToggleStates();
        LoadDropdownValue();
        // Add listeners to each toggle
        foreach (var toggle in togglez)
        {
            toggle.onValueChanged.AddListener(delegate { OnToggleChanged(); });
        }

        dropdowns.onValueChanged.AddListener(delegate { OnDropdownValueChanged(dropdowns); });
    }

    private void OnToggleChanged()
    {
        int trueCount = 0;

        // Count how many toggles are true
        foreach (var toggle in togglez)
        {
            if (toggle.isOn)
            {
                trueCount++;
            }
        }

        // If more than 2 toggles are true, turn off the last one that was toggled
        if (trueCount > 2)
        {
            foreach (var toggle in togglez)
            {
                if (toggle.isOn)
                {
                    toggle.isOn = false;
                    trueCount--;
                }

                // Stop if we've turned off enough toggles
                if (trueCount <= 2)
                {
                    break;
                }
            }
        }

        // Save toggle states to PlayerPrefs
        SaveToggleStates();
    }

    private void SaveToggleStates()
    {
        for (int i = 0; i < togglez.Length; i++)
        {
            PlayerPrefs.SetInt(ToggleKeyPrefix + i, togglez[i].isOn ? 1 : 0);
 

        }
        PlayerPrefs.Save(); // Ensure that the PlayerPrefs are saved
    }

    private void LoadToggleStates()
    {
        for (int i = 0; i < togglez.Length; i++)
        {
            int toggleState = PlayerPrefs.GetInt(ToggleKeyPrefix + i, 0); // Default to 0 (false)
            togglez[i].isOn = toggleState == 1; // Set toggle state
        }
    }

    private void OnDropdownValueChanged(TMP_Dropdown dropdown)
    {
       
        PlayerPrefs.SetInt(DropdownKey, dropdown.value);
        PlayerPrefs.Save();
    }
    private void LoadDropdownValue()
    {
        selectedSubtitle = "English";
        // Check if there is a saved value and load it
        if (PlayerPrefs.HasKey(DropdownKey))
        {
            int savedValue = PlayerPrefs.GetInt(DropdownKey);
            dropdowns.value = savedValue; // Set the dropdown to the saved value
            selectedSubtitle = dropdowns.value.ToString();
        }
    }


    void Update()
    {
        OnSelect();
        OnSelect2();
        OnSubtitleChanged();
    }

    public void OnSelect()
    {
        foreach (var toggle in toggles)
        {
            toggle.onValueChanged.AddListener(state => {

                mode = toggle.name;
                Debug.Log(mode);
                PlayerPrefs.SetString("SelectedMode", mode);//

            });
        }
    }



    public void OnSelect2()
    {

        foreach (var toggle2 in toggles2)
        {
            toggle2.onValueChanged.AddListener(state => {

                guide_mode = toggle2.name;
                Debug.Log("This is the guide" + guide_mode);
                PlayerPrefs.SetString("SelectedGuideMode", guide_mode);

            });



        }



    }



    public void OnSubtitleChanged()
    {
        int dpindex = dropdowns.value;
        selectedSubtitle = dropdowns.options[dpindex].text;
        PlayerPrefs.SetString("SelectedSubtitle", selectedSubtitle);
        Debug.Log(selectedSubtitle);

    }







}
