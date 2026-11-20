using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
public class LoseWinScripts : MonoBehaviour
{
    public Stats stat;
    public TextMeshProUGUI placeText;
    public int scene;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    void OnEnable()
    {
    }
    public void PlayAgain(int amount)
    {
        if(stat.Gas>=amount)
        {
            SceneManager.LoadScene(scene);
        }
        
    }
    public void GoBack()
    {
        SceneManager.LoadScene(0);
    }
}
