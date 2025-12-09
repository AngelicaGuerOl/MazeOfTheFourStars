using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 2.0f;
    public float rotateSpeed = 2.0f;

    void Update()
    {
        float speed = Input.GetAxis("Vertical"); // valores entre -1 y 1

        // Rotación
        transform.Rotate(0, Input.GetAxis("Horizontal") * rotateSpeed, 0);

        // Dirección hacia adelante del jugador
        Vector3 forward = transform.TransformDirection(Vector3.forward);

        // CharacterController
        CharacterController controller = GetComponent<CharacterController>();  
        Animator anim = gameObject.GetComponent<Animator>();

        if (speed != 0) // si hay movimiento hacia adelante (+) o atrás (-)
        {
            anim.SetBool("forward", true); 
            controller.SimpleMove(forward * speed * moveSpeed);
        }
        else // quieto
        {
            anim.SetBool("forward", false);
        }
    }
}
