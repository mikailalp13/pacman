using UnityEngine;

public class Passage : MonoBehaviour
{
    public Transform connection;
    private void OnTriggerEnter2D(Collider2D other)
    {
        Vector3 position = other.transform.position;
        position.x = this.connection.position.x;
        position.y = this.connection.position.y;
        
        // to solve pacman was getting stuck
        if (this.connection.name == "connection_left")
            position.x += 0.5f;
        else if (this.connection.name == "connection_right")
            position.x -= 0.5f;
        
        other.transform.position = position;
    }
}
