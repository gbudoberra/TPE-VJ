using UnityEngine;

public class CharacterJump : MonoBehaviour, IJump
{
    private const string GROUND_TAG = "Ground";

    public Rigidbody Rigidbody => _rigidbody;
    [SerializeField] private Rigidbody _rigidbody;

    public float JumpForce => _jumpForce;
    [SerializeField] private float _jumpForce = 10f;

    public bool IsGrounded => _isGrounded;
    [SerializeField] private bool _isGrounded;

    void Start()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    public void Jump()
    {
        if (_isGrounded)
        {
            _rigidbody.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);
            _isGrounded = false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag(GROUND_TAG))
        {
            _isGrounded = true;
        }
    }
}