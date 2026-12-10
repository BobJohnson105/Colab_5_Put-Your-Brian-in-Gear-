using UnityEngine;
using UnityEngine.UI;

public class BrainIcon : MonoBehaviour
{
    private Sprite startImage;
    public Sprite selectedImage;

    [SerializeField] private Image image;

    private void Awake()
    {
        startImage = image.sprite;
    }

    public void ToggleIconSelected()
    {
        if (image.sprite == startImage)
        {
            image.sprite = selectedImage;
        }
        else
        {
            image.sprite = startImage;
        }
    }
    
}
