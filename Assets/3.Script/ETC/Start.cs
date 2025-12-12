using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Start : MonoBehaviour
{
    public string nextscene = "main";

    public void gotonextscene()
    {
        SceneManager.LoadScene(nextscene);
    }
}
