using UnityEngine;
using UnityEngine.SceneManagement;

public class OpenProfileButton : MonoBehaviour
{
    public void OpenProfile()
    {
        AuthCrudUI.openCrudDirectly = true;
        SceneManager.LoadScene("AuthScene");
    }
}