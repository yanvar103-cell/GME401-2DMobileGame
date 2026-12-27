using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MossGiant : Enemy
{
    public override void Update()
    {
        Debug.Log("MossGiant updating...");
        //transform.Translate();
    }

    private void Start()
    {
        Attack();
    }
}