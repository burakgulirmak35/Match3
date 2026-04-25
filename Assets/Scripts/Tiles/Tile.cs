using UnityEngine;

public class Tile : MonoBehaviour
{
    public void Initialize(Vector3 worldPos)
    {
        transform.position = worldPos;
    }
}
