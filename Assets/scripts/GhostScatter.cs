using UnityEngine;

public class GhostScatter : GhostBehaviour
{
    // unity function
    private void OnDisable()
    {
        this.ghost.chase.Enable() ;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Node node = other.GetComponent<Node>();

        if (node != null && this.enabled && !this.ghost.frightened.enabled)
        {
            int index = Random.Range(0, node.available_directions.Count);

            if (node.available_directions[index] == -this.ghost.movement.direction && node.available_directions.Count > 1)
            {
                index++;

                if (index >= node.available_directions.Count)
                    index = 0;
            }

            this.ghost.movement.SetDirection(node.available_directions[index]);
        }
    }
}
