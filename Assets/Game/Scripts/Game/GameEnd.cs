using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class GameEnd : MonoBehaviour
{

    public void SwitchScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
