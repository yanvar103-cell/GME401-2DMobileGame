using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Player : MonoBehaviour
{
    private Rigidbody2D _rb; //reference to the rigidbody
    [SerializeField] private float _walkSpeed = 1.5f;
    [SerializeField] private float _runSpeed = 3.5f;
    [SerializeField] private float _speed;

    [SerializeField] private float _jumpForce = 5f;
    [SerializeField] LayerMask _groundlayer;
    private bool _canDetect = true;
    private Animator _playerAnim;
    private Animator _swordAnim;
    private SpriteRenderer _playerSprite;
    private SpriteRenderer _swordSprite;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _playerAnim = transform.GetChild(0).GetComponent<Animator>();
        _swordAnim = transform.GetChild(1).GetComponent<Animator>();
        _playerSprite = transform.GetChild(0).GetComponent<SpriteRenderer>();
        _swordSprite = transform.GetChild(1).GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        Movement();
        
        if(Input.GetMouseButtonDown(0)) //&& IsGrounded() not needed now
        {
            _playerAnim.SetTrigger("AttackRegular");
            _swordAnim.SetTrigger("SwordAnim");
        }
    }

    private void Movement()
    {
        //horizontal inputs for left/right
        float horizontalInput = Input.GetAxisRaw("Horizontal"); //without Raw movement is smooth, input takes all values from 0 to 1 and from 0 to -1

        if (Input.GetKey(KeyCode.LeftShift))
        {
            _speed = _runSpeed;
            _playerAnim.SetFloat("Speed", _speed);
            _rb.velocity = new Vector2(horizontalInput * _speed, _rb.velocity.y); //leave y as it is, so it is physical based instead of transform.position.y
        }
        else
        {
            _speed = _walkSpeed;
            _playerAnim.SetFloat("Speed", _speed);
            _rb.velocity = new Vector2(horizontalInput * _speed, _rb.velocity.y); //leave y as it is, so it is physical based instead of transform.position.y
        }

        IsGrounded();//call it to set Jump anim bool to false
        
        if (horizontalInput == 0)
            _playerAnim.SetFloat("Speed", 0);//idle transition
        else
        {
            //_playerAnim.SetBool("Run", true);//run transition
            if (horizontalInput < 0)//turn left
            {
                _playerSprite.flipX = true;
                _swordSprite.flipX = true;
                Vector2 newPose = _swordSprite.transform.localPosition;
                newPose.x = -0.2f;
                _swordSprite.transform.localPosition = newPose;
            }
            else
            {
                _playerSprite.flipX = false;
                _swordSprite.flipX = false;
                Vector2 newPose = _swordSprite.transform.localPosition;
                newPose.x = 0.34f;
                _swordSprite.transform.localPosition = newPose;
            }
        }
            

        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
        {
            _rb.velocity = new Vector2(horizontalInput * _walkSpeed, _jumpForce); //Jump
            _playerAnim.SetBool("Jump", true);
            
            StartCoroutine(WaitBeforeDetect(0.5f)); // wait 0.5sec then start detecting
        }
    }

    bool IsGrounded()
    {
        RaycastHit2D hitInfo = Physics2D.Raycast(transform.position, Vector2.down, 0.1f, _groundlayer.value); // or 1 << 3
        //Debug.DrawRay(transform.position, Vector2.down * 0.1f, Color.green); //draws 0.1 unit line down
        if (hitInfo.collider != null && _canDetect == true)
        {
            //Debug.Log($"Hit: {hitInfo.collider.name}");
            _playerAnim.SetBool("Jump", false);
            return true; // here it exits the method not reaching return false below
        }
        return false;
    }

    IEnumerator WaitBeforeDetect(float time)
    {
        _canDetect = false;
        yield return new WaitForSeconds(time);
        _canDetect = true;
    }
}
