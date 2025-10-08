using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class RotateModel : MonoBehaviour
{
    public float rotationSpeed = 5f;
    private Vector3 lastMousePosition;
    void Update()
    {
       
        if (Input.GetMouseButton(0)) {
			Vector3 delta = Input.mousePosition - lastMousePosition;
		//	float rotX = delta.y * rotationSpeed * Time.deltaTime;//Mover arriba y abajo
        float rotY = -delta.x * rotationSpeed * Time.deltaTime;//Mover Izquierda/Derecha


            transform.Rotate(Vector3.up, rotY,Space.World);
           // transform.Rotate(Vector3.right, rotX,Space.World);
        }
        lastMousePosition = Input.mousePosition;
    }
}
