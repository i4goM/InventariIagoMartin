using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Select_ButtonManager : MonoBehaviour
{
    [SerializeField] Button loginBttn;
    [SerializeField] Button singUpBttn;

    public void login()
    {
        SceneManager.LoadScene("Login");
    }
    
    public void signUp()
    {
        SceneManager.LoadScene("SignUp");
    }

}
