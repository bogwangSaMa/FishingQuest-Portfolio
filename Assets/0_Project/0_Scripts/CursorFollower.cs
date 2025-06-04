using UnityEngine;
using UnityEngine.UI;

public class CursorFollower : MonoBehaviour
{
    public RectTransform cursorImage;
    public Canvas canvas;

    private static CursorFollower _instance;

    void Awake()
    {
        if (_instance != null)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
    }


    void Update()
    {
        Vector2 pos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.transform as RectTransform,
            Input.mousePosition,
            canvas.worldCamera,
            out pos
        );
        cursorImage.localPosition = pos;
    }
}
