using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public void StartFirstLevel()
    {
        SceneAnimationLoader.Instance.LoadAnimated(1);
    }

    public void MainMenu()
    {
        SceneAnimationLoader.Instance.LoadAnimated(0);
    }

    public void Options()
    {
        throw new NotImplementedException();
    }

    public void Shop()
    {
        throw new NotImplementedException();
    }
}
