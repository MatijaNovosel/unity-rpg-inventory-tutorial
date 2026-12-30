using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Tooltip : MonoBehaviour
{
    private const float Padding = 5f;

    public static Tooltip Singleton;

    [SerializeField] private RectTransform tooltipTransform;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text descriptionText;

    private void Awake()
    {
        Singleton = this;
        Hide();
    }

    private void LateUpdate()
    {
        Vector2 mouse = Mouse.current.position.ReadValue();
        Vector2 size = tooltipTransform.rect.size * tooltipTransform.lossyScale;
        Vector2 position = mouse + new Vector2(Padding, Padding);

        if (position.x + size.x > Screen.width) position.x = mouse.x - size.x - Padding;
        if (position.y + size.y > Screen.height) position.y = mouse.y - size.y - Padding;

        tooltipTransform.position = position;
    }

    public void Show(Item item)
    {
        titleText.text = item.name;
        descriptionText.text = item.description;
        tooltipTransform.gameObject.SetActive(true);
    }

    public void Hide()
    {
        tooltipTransform.gameObject.SetActive(false);
    }
}
