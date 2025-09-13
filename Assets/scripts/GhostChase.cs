using UnityEngine;

public class GhostChase : GhostBehaviour
{
    private void OnDisable()
    {
        this.ghost.scatter.Enable();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        Node node = other.GetComponent<Node>();

        if (node != null && this.enabled && !this.ghost.frightened.enabled)
        {
            Vector2 direction = Vector2.zero;
            float min_distance = float.MaxValue;

            foreach (Vector2 available_direction in node.available_directions)
            {
                Vector3 new_position = this.transform.position + new Vector3(available_direction.x, available_direction.y, 0.0f);
                float distance = (this.ghost.target.position - new_position).sqrMagnitude;

                if (distance < min_distance)
                {
                    direction = available_direction;
                    min_distance = distance;
                }
            }

            this.ghost.movement.SetDirection(direction);
        }
    }

}
