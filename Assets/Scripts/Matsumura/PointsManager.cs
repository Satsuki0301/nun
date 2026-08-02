using UnityEngine;
using TMPro;

public class PointsManager : MonoBehaviour
{
    [SerializeField] private GameObject Tile;
    [SerializeField] private GameObject pointText;
   
    // Update is called once per frame
    void Update()
    {
        pointText.GetComponent<TextMeshProUGUI>().text = Tile.GetComponent<BoardManager>().pointsProp.ToString();
    }
}
