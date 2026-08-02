using UnityEngine;
using TMPro;

public class PointsManager : MonoBehaviour
{
    [SerializeField] GameObject Tile;
    private GameObject pointText;
   
    void Start()
    {
        pointText = GameObject.Find("PointText");
    }

    // Update is called once per frame
    void Update()
    {
        pointText.GetComponent<TextMeshProUGUI>().text = Tile.GetComponent<BoardManager>().pointsProp.ToString();
    }
}
