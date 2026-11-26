using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    int blockLeft;
    void Start()
    {
        blockLeft = GameObject.FindGameObjectsWithTag("block").Length;
        Debug.Log(blockLeft);
    }

    public void DeCreaseBlock()
    {
        blockLeft--;
        Debug.Log("Quedan: " +  blockLeft + "bloque en el juego");
        if(blockLeft == 0)
        {
            nextSecene();
        }
    }
    
    public void nextSecene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex+1);
    }

    public void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
