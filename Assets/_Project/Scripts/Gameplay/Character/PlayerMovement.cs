using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
  
  
  private Vector2 direction;
  private Rigidbody2D rb;
  private CharacterStats  stats;
  private void Awake()
  {
    rb = GetComponent<Rigidbody2D>();
    stats = GetComponent<CharacterStats>();
  }
  private void Update(){
    direction = new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical")).normalized;
    
  }

  private void FixedUpdate()
  {
    rb.linearVelocity = direction * stats.MoveSpeed;
  }
}
