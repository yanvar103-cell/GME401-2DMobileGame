using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    private Rigidbody2D _rb; //reference to the rigidbody
    [SerializeField] private float _jumpForce = 5f;
    [SerializeField] LayerMask _groundlayer;
    private bool _canDetect = true;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        Movement();
    }

    private void Movement()
    {
        //horizontal inputs for left/right
        float horizontalInput = Input.GetAxisRaw("Horizontal"); //without Raw movement is smooth, input takes all values from 0 to 1 and from 0 to -1
        _rb.velocity = new Vector2(horizontalInput, _rb.velocity.y); //leave y as it is, so it is physical based instead of transform.position.y
        
        if(Input.GetKeyDown(KeyCode.Space) && IsGrounded())
        {
            _rb.velocity = new Vector2(horizontalInput, _jumpForce); //Jump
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
