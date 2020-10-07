using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    private SceneAnimationLoader _animationLoader;
    
    private void Start()
    {
        _animationLoader = FindObjectOfType<SceneAnimationLoader>();
    }
    public void StartFirstLevel()
    {
        _animationLoader.LoadAnimated(1);
    }

    public void MainMenu()
    {
        _animationLoader.LoadAnimated(0);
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
