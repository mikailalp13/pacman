using UnityEngine;

public class Power_pellet : Pellet
{
    public float duration = 8.0f;

    protected override void Eat()
    {
        Object.FindFirstObjectByType<GameManager>().PowerPelletEaten(this);
    }

}
