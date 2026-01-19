using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MainMenuControl : MonoBehaviour
{
    [SerializeField] GameObject fadeOut;
    
    void Start()
    {
        
    }

    
    void Update()
    {
        
    }

    public void StartGame()
    {
        StartCoroutine(StartButton());

    }
    IEnumerator StartButton()
    {
        fadeOut.SetActive(true);
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene(1);
    }
}
