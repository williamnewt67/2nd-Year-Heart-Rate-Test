using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartButton : MonoBehaviour
{
    // Start is called before the first frame update
    public void Mainbutton()
    {
        SceneManager.LoadScene("morgue"); // Loads morgue scene when button is pressed in the main menu
    }

    
   
}
