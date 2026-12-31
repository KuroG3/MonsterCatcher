using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class CharacterMovement2D : MonoBehaviour
{
    [SerializeField, Min(0f)] private float moveSpeed = 5f;

    private Rigidbody2D body;
    private Vector2 moveDirection;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    /// <summary>
    /// Sets the desired movement direction. Player input and CPU controllers can both call this.
    /// </summary>
    public void SetMoveDirection(Vector2 direction)
    {
        moveDirection = Vector2.ClampMagnitude(direction, 1f);
    }

    private void FixedUpdate()
    {
        body.MovePosition(body.position + moveDirection * moveSpeed * Time.fixedDeltaTime);
    }

    private void OnDisable()
    {
        moveDirection = Vector2.zero;
    }
}
