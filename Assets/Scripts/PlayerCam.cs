using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCam : MonoBehaviour
{

    public float sensX;
    public float sensY;

    public Transform orientation;
    public Transform firepoint;
    public Transform gun;

    float xRotation;
    float yRotation;

    public float rotation_min;
    public float rotation_max;

    // Start is called before the first frame update
    void Start()
    {
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
    }

    // Update is called once per frame
    void Update()
    {
        //get mouse input

        float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * sensX;
        float mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * sensY;


        yRotation += mouseX;

        xRotation -= mouseY;

        //xRotation = Mathf.Clamp(xRotation, -90, 90);
        xRotation = Mathf.Clamp(xRotation, rotation_min, rotation_max);


        //rotate cam and orientation

        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);

        orientation.rotation = Quaternion.Euler(0, yRotation, 0);

        //firepoint.rotation = Quaternion.Euler(0, yRotation, 0);

        firepoint.rotation = transform.rotation;

        gun.localRotation = Quaternion.Euler(xRotation, -20f, 0f);

        //gun.rotation = transform.rotation;

    }
}
