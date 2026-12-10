using UnityEngine;
using UnityEngine.UIElements;

public class Player : MonoBehaviour
{
    [SerializeField] private float _torqueForce;
    [SerializeField] private Rigidbody _ballRigidbody;
    [SerializeField] private Rigidbody _playerRigidbody;
    [SerializeField] private Animator _animator;
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _jump;
    [SerializeField] private float _mouseSensitivity;

    private Transform _cameraTrans;
    private float _rotationX;
    private float _rotationY;
    private bool _isGrounded; //= true;//*Changed from original code*
    public bool _walking;
    public bool _jumping;

    //anims werent working bc controller wasnt hooked up to the player in unity
    //

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    private void Start()
    {
        //Cursor.lockState = CursorLockMode.Locked; //commented out bc of error?
        _cameraTrans = Camera.main.transform;
        _animator = gameObject.GetComponent<Animator>();
        _walking = false;
        _jumping = false;

    }

    // ------------------------------------------------------------------------
    private void Update()
    {
        // Rotates the player based on where the mouse is pointed.
        // You don't need to change this code.
        float mouseY = Input.GetAxis("Mouse Y");
        _rotationY += mouseY * _mouseSensitivity;
        _rotationY = Mathf.Clamp(_rotationY, -60.0f, 60.0f);

        float mouseX = Input.GetAxis("Mouse X");
        _rotationX += mouseX * _mouseSensitivity;

        _cameraTrans.localEulerAngles = new Vector3(-_rotationY, 0, 0);
        transform.localEulerAngles = new Vector3(0, _rotationX, 0);

        // Code the player's left/right movement and jump using the veritcal
        //      and horizontal input.
        float vertical = Input.GetAxis("Vertical");
        vertical *= _moveSpeed * Time.deltaTime;

        float horizontal = Input.GetAxis("Horizontal");
        horizontal *= _moveSpeed * Time.deltaTime;

        //if (_playerRigidbody.linearVelocity.magnitude > 0.01f)
        //{
        //    _walking = true;
        //    _jumping = false;
        //    Debug.Log(_playerRigidbody.linearVelocity.magnitude);
        //}
        //else _walking = false;
        //Debug.Log(_playerRigidbody.linearVelocity.magnitude);

        //ALWAYS INCLUDE Time.deltaTime WHEN USING TRANSFORM.TRANSLATE
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S))
        {
            transform.Translate(new Vector3(0, 0, vertical));
            _walking = true;
        }
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D))
        {
            transform.Translate(new Vector3(horizontal, 0, 0));
            //_playerRigidbody.AddForce(new Vector3(horizontal, 0, 0));
            //_jumping = false;
            _walking = true;
        }
        else
        {
            _walking = false;
        }


        if (Input.GetKeyDown(KeyCode.Space) && _isGrounded == true)
        {
            Debug.Log("space was pressed");//working

            //_playerRigidbody.isKinematic = false;
            //wasn't jumping bc physics were still affecting it
            _playerRigidbody.AddForce(Vector3.up * _jump, ForceMode.Impulse);
            //_playerRigidbody.linearVelocity = new Vector3(_playerRigidbody.linearVelocity.x,
            //_jump, _playerRigidbody.linearVelocity.z);
            _isGrounded = false;
            //_walking = false;
            //_jumping = true;
        

            _ballRigidbody.AddTorque((
            ((horizontal + mouseX * _mouseSensitivity) * transform.forward) +
            (vertical * transform.right))
            * _torqueForce
       );


        }
        else
        {
            _playerRigidbody.isKinematic = false;
            //_isGrounded = true;
            //_jumping = false;


        }
        //Vector3 movement = new Vector3(horizontal, 0, vertical);
         
        //transform.Translate((movement) * _moveSpeed * Time.deltaTime);

        if (_isGrounded == false)
        {
            //Debug.Log("not on ground");//working
        }
        else if (_isGrounded == true)
        {
            //Debug.Log("on ground");//working
        }

        //if (transform.y < vertical) {
        // _isGrounded = true;
        //}
        //vertical *= _jump * ForceMode.Impulse
        //_isGrounded = false;
        //transform.Translate(_jump * vertical);

        //transform.Translate(Vector3.down);

        //}
        //_playerRigidbody.AddForce(new Vector3(0, vertical, 0) * 
        //    _jump, ForceMode.Impulse);
        //
        //transform.Translate(new Vector3(0, vertical * _jump, 0));


        //_isGrounded
        //_jump
        //_moveSpeed

        //if (Input.GetKey(KeyCode.W)) {
        // transform.TransformDirection(vertical);

        //}
        //transform these maybe?


        //else _walking = false;




        // This rotates the ball as you move.
        // You don't need to change this code.
        _ballRigidbody.AddTorque((
            ((horizontal + mouseX * _mouseSensitivity) * transform.forward) +
            (vertical * transform.right))
            * _torqueForce
        );

        //Sends the Boolean as enabled to the Animator. See Unity Doc Animator.SetBool
        if (_walking == false)
            _animator.SetBool("_walking", false);

        if (_walking == true)
            _animator.SetBool("_walking", true);

        if (_jumping == true)
            _animator.SetBool("_jumping", true);

        if (_jumping == false)
            _animator.SetBool("_jumping", false);
    }

    // ------------------------------------------------------------------------
    // Utilize a COLLISION method to prevent the player from double jumping.
    // The player should only be able to jump after making contact with the ground.
    
    //ref from wk6 in class activity
    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.tag.Equals("Ground"))
        {
            _isGrounded = true;
            _jumping = false;
        }
        //else _isGrounded = false;
    }

    private void OnCollisionExit(Collision collision2) {
        if (collision2.gameObject.tag == ("Ground"))
        {
            _isGrounded = false;
            _jumping = true;
        }
    }
}
