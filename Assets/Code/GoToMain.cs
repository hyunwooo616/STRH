using UnityEngine;
using UnityEngine.SceneManagement;

public class GoToMain : MonoBehaviour
{

    public void Resetting()
    {
        SceneManager.LoadScene("Main");
    }
}
