using UnityEngine;

public class CollisionDebug : MonoBehaviour
{
    void OnCollisionEnter(Collision col)
    {
        Debug.Log($"[CollisionDebug] {gameObject.name} collided with {col.gameObject.name}");
    }
}
