//Credit to skGameDev
// Source https://www.youtube.com/watch?v=Eeee4TU69x4

using UnityEngine;
using UnityEngine.UI;

public class creditsScript : MonoBehaviour 
{
    public float scrollSpeed = 40f; // Adjust the speed of which it scrolls by

    private RectTransform  rectTransform;

    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();
    }


    private void Update()
    {
        rectTransform.anchoredPosition += new Vector2(0, scrollSpeed * Time.deltaTime);
    }

}
