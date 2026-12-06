using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lamp_Anime : MonoBehaviour
{
    Animator animator;
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
                animator.SetTrigger("Color");
        if (Input.GetKeyDown(KeyCode.A))
                animator.SetTrigger("Scale");
        if (Input.GetKeyDown(KeyCode.S))
                animator.SetTrigger("Rotation");
        if (Input.GetKeyDown(KeyCode.D))
                animator.SetTrigger("Move");
    }
}
