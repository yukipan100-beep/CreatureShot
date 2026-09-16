using UnityEngine;

public class MoveImage : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] int dir;
    [SerializeField] float limitX;
    [SerializeField] float startX;

    RectTransform rect;

    void Start()
    {
        rect = GetComponent<RectTransform>();
    }

    void Update()
    {
        rect.anchoredPosition += new Vector2(speed * dir * Time.deltaTime, 0);

        if (dir == 1 && rect.anchoredPosition.x > limitX)
        {
            rect.anchoredPosition = new Vector2(startX, rect.anchoredPosition.y);
        }

        if (dir == -1 && rect.anchoredPosition.x < limitX)
        {
            rect.anchoredPosition = new Vector2(startX, rect.anchoredPosition.y);
        }
    }
}
