using UnityEngine;

public class ResultManager : MonoBehaviour
{
    string score;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        score = PlayerPrefs.GetString("score");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
