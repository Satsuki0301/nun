using UnityEngine;
using TMPro;
public class GameDirector : MonoBehaviour
{
    GameObject timerText;
    float time = 10.0f;
    void Start()
    {
        this.timerText = GameObject.Find("Time");
    }
    void Update()
    {
        this.time -= Time.deltaTime;
        this.timerText.GetComponent<TextMeshProUGUI>().text =
            this.time.ToString("F1");
        if (time <= 0)
        {
            Time.timeScale = 0;
        }
    }
}
