using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class ImageSwitcher : MonoBehaviour
{
    [SerializeField] private SpriteRenderer targetSpriteRenderer;
    [SerializeField] private Sprite[] sprites;
    private int currentIndex = 0;

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            // UIã‚ğƒNƒŠƒbƒN‚µ‚Ä‚¢‚½‚çˆ—‚µ‚È‚¢
            if (EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            if (sprites.Length == 0) return;
            currentIndex = (currentIndex + 1) % sprites.Length;
            targetSpriteRenderer.sprite = sprites[currentIndex];
        }
    }
}
