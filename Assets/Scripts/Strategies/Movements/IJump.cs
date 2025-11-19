using UnityEngine;

public interface IJump 
{
    Rigidbody Rigidbody { get; }
    float JumpForce { get; }
    bool IsGrounded { get; }
    void Jump();
}