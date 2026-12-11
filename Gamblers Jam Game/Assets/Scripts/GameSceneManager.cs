using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneManager : MonoBehaviour
{
    public static GameSceneManager instance {get; private set;}

    [SerializeField] private GameObject LoadingCanvas;

    private void Start() {
        LoadingCanvas.SetActive(false);
    }

    void Awake()
    {
        if (instance == null)
        {
            instance = this;    
        }
        else Destroy(gameObject);
    }

    public void LoadNextScene()
    {
        LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void ReloadScene()
    {
        LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadScene(int buildindex)
    {
        SceneManager.LoadScene(buildindex);
        LoadingCanvas.SetActive(true);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
