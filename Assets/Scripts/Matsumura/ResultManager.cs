using TMPro;
using UnityEngine;

public class ResultManager : MonoBehaviour
{
    string score;
    [SerializeField] private TextMeshProUGUI ResultText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        /* score = PlayerPrefs.GetString("score");
         string score = PlayerPrefs.GetString("score", "データなし");
         Debug.Log("読み込んだスコア：" + score);*/
        //Debug.Log("読み込み：" + PlayerPrefs.GetString("score", "保存されていない"));
        string score = PlayerPrefs.GetString("score", "0") + " Points";

        ResultText.text = score;

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
