using UnityEngine;

public class StartScreenUI : MonoBehaviour
{
    public GameObject controlsPanel;

    void Start()
    {
        Time.timeScale = 0f;      // Pause game
        controlsPanel.SetActive(true);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
        {
            controlsPanel.SetActive(false);
            Time.timeScale = 1f;  // Start game
        }
    }
}
