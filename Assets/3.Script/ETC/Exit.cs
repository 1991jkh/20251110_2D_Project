using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Exit : MonoBehaviour
{
    public void exitgame()
    {
        Debug.Log("exitgame");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;//¿¡µðÅÍ ÇÃ·¹À×¸ðµå ²¨Áü
#endif
    }
}
