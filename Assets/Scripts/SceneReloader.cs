using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneReloader : MonoBehaviour
{
    public void Reload()
    {
        int currentLevel1 = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentLevel1);
    }
}
