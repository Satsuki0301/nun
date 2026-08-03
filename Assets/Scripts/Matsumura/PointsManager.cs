using UnityEngine;
using TMPro;

public class PointsManager : MonoBehaviour
{
    [SerializeField] private GameObject Tile;
    [SerializeField] private GameObject pointText;
    [SerializeField] private GameObject canvas;
    private string score;

    private void Start()
    {
        //DontDestroyOnLoad(canvas);
    }

    // Update is called once per frame
    void Update()
    {
        /*score = Tile.GetComponent<BoardManager>().pointsProp.ToString();
        pointText.GetComponent<TextMeshProUGUI>().text = score;
        PlayerPrefs.SetString("score", score);
        PlayerPrefs.Save();*/
        score = Tile.GetComponent<BoardManager>().pointsProp.ToString();

        //Debug.Log("score = " + score);

        pointText.GetComponent<TextMeshProUGUI>().text = score;

        PlayerPrefs.SetString("score", score);
        PlayerPrefs.Save();

       // Debug.Log("ï€ë∂ämîFÅF" + PlayerPrefs.GetString("score", "ï€ë∂Ç≥ÇÍÇƒÇ¢Ç»Ç¢"));
    }
}
