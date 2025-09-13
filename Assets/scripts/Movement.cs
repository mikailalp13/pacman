using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Movement : MonoBehaviour
{
    public float speed = 10.0f;
    public float speed_multiplier = 1.0f;
    public Vector2 initial_direction;
    public LayerMask obstacle_layer;
    public Rigidbody2D rb { get; private set; }
    public Vector2 direction { get; private set; }
    public Vector2 next_direction { get; private set; }
    public Vector3 starting_position { get; private set; }

    private void Awake()
    {
        this.rb = GetComponent<Rigidbody2D>();
        this.starting_position = this.transform.position;
    }

    private void Start()
    {
        ResetState();
    }

    public void ResetState()
    {
        this.speed_multiplier = 1.0f;
        this.direction = this.initial_direction;
        this.next_direction = Vector2.zero;
        this.transform.position = this.starting_position;
        this.rb.bodyType = RigidbodyType2D.Dynamic;
        this.enabled = true;
    }

    private void Update()
    {
        if (this.next_direction != Vector2.zero)
        {
            SetDirection(this.next_direction);
        }
    }

    private void FixedUpdate()
    {
        Vector2 position = this.rb.position;
        Vector2 translation = this.direction * this.speed * this.speed_multiplier * Time.fixedDeltaTime;
        this.rb.MovePosition(position + translation);
    }

    public void SetDirection(Vector2 direction, bool forced = false)
    {
        if (forced || !Occupied(direction))
        {
            this.direction = direction;
            this.next_direction = Vector2.zero;
        }
        else
            this.next_direction = direction;
    }

    public bool Occupied(Vector2 direction)
    {
        RaycastHit2D hit = Physics2D.BoxCast(this.transform.position, Vector2.one * 0.75f, 0.0f, direction, 1.5f, this.obstacle_layer); // origin, size, angle, direction, distance
        return hit.collider != null;
    }
}
