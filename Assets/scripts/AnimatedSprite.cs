using UnityEngine;


[RequireComponent(typeof(SpriteRenderer))] // you cant have an animated sprite unless there's also a sprite renderer on that object
public class AnimatedSprite : MonoBehaviour
{
    public SpriteRenderer sprite_renderer { get; private set; }
    public Sprite[] sprites;
    public float animation_time = 0.125f;
    public int animation_frame { get; private set; }
    public bool loop = true;

    // unity calls this method when this object initialized
    private void Awake()
    {
        this.sprite_renderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        InvokeRepeating(nameof(Advance), this.animation_time, this.animation_time);
    }

    private void Advance()
    {
        if (!this.sprite_renderer.enabled)
            return;

        this.animation_frame++;

        if (this.animation_frame >= this.sprites.Length && this.loop)
            this.animation_frame = 0;

        if (this.animation_frame >= 0 && this.animation_frame < this.sprites.Length)
            this.sprite_renderer.sprite = this.sprites[this.animation_frame];
    }

    public void Restart()
    {
        this.animation_frame = -1;

        Advance();
    }
}
