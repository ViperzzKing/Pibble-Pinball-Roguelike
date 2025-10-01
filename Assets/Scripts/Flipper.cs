using System;
using UnityEngine;

public class Flipper : MonoBehaviour
{
    public HingeJoint2D hinge;
    public bool right;

    private void Update()
    {
        hinge.useMotor = (right && Input.GetKey(KeyCode.RightArrow)) 
                         || (!right && Input.GetKey(KeyCode.LeftArrow)) ? true : false; 

    }
}