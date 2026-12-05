using UnityEngine;

public class customer : MonoBehaviour
{
    void Start()
    {
        SpriteRenderer sprite = GetComponentInChildren<SpriteRenderer>();

        if (sprite != null)
        {
            //Pick a new random color every time the sell scene opens
            sprite.color = Random.ColorHSV(0f, 1f, 0.5f, 1f, 0.8f, 1f);
        }
    }
}