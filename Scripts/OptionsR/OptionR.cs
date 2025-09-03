using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public enum Mode { Tagalog, English }
public class OptionR : MonoBehaviour
{
    public Mode selectedGameMode = Mode.English;

    public void SetGameMode(Mode mode)
    {
        selectedGameMode = mode;
    }
    
    public Mode GetGameMode()
    {
        return selectedGameMode;
    }










}
