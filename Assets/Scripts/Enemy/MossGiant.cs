using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MossGiant : Enemy //child of Enemy class
{
    private Vector3 _currentTarget;
    private Animator _anim;
    private SpriteRenderer _sprite;
    
    private void Start()
    {
        _anim = GetComponentInChildren<Animator>();
        _sprite = transform.GetChild(0).GetComponent<SpriteRenderer>();
        transform.position = pointA.position;
        //Attack();
    }

    public override void Update()
    {
        //don't move while playing Idle animation
        if (_anim.GetCurrentAnimatorStateInfo(0).IsName("MossGiantIdle_anim")) //as we didn't add any layers, we are on layer 0
            return;
        
        Movement();
    }

    private void Movement()
    {
        if (_currentTarget == pointA.position) //flip 1st, after Idle animation
            _sprite.flipX = true;
        else
            _sprite.flipX = false;
        
        if (transform.position == pointA.position)
        {
            _currentTarget = pointB.position;
            _anim.SetTrigger("Idle"); //play Idle here
        }
        else if (transform.position == pointB.position)
        {
            _currentTarget = pointA.position;
            _anim.SetTrigger("Idle"); //play Idle here
        }

        transform.position = Vector3.MoveTowards(transform.position, _currentTarget, speed * Time.deltaTime);
    }
}