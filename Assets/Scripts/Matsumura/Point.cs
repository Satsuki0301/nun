using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
public class Point : MonoBehaviour
{
    GameObject pointText;
    const int point = 10;
    int pointsum = 0;
    void Start()
    {
        this.pointText = GameObject.Find("Point");
    }
    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            pointsum = pointsum + point;
            this.pointText.GetComponent<TextMeshProUGUI>().text = this.pointsum.ToString() + " Point";
            Debug.Log(pointsum + " Point");
        }
        
    }
}
