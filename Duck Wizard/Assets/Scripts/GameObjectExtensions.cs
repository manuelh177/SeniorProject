using UnityEngine;

public static class GameObjectExtensions
{
    //Extension method that destroys all children of a GameObject. Can be called from any GameObject anywhere.
    //I (Manuel) made this so that I could replace all rows of the inventory when refreshing it.
    public static void DestroyAllChildren(this GameObject gameObject)
    {
        if (gameObject == null) return;
        
        Transform transform = gameObject.transform;
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Object.Destroy(transform.GetChild(i).gameObject);
        }
    }
}