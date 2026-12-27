using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spider : Enemy
{
    public override void Update()
    {
        Debug.Log("Spider updating...");
    }

    public override void Attack()
    {
        base.Attack();
        Debug.Log("Spider attack!");
    }
}
