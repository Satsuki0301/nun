using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class ImageSwitcher : MonoBehaviour
{
    [SerializeField] private Image targetImage;
    [SerializeField] private Sprite[] sprites;
    private int currentIndex = 0;

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (sprites.Length == 0) return;
            currentIndex = (currentIndex + 1) % sprites.Length;
            targetImage.sprite = sprites[currentIndex];
        }
    }
}
