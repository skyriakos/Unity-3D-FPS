using UnityEngine;

public class PlayerLook : MonoBehaviour
{

    public Camera cam;
    private float Rotation = 0f; // poso pano h kato kitei o player - 0 kitaei efthia

    public float xSensitivity = 30f;
    public float ySensitivity = 30f;


    private bool isCursorlocked = false;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        isCursorlocked = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            isCursorlocked = false;
        }

        else if (Input.GetMouseButtonDown(0) && isCursorlocked == false)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            isCursorlocked = true;
        }
    }

    public void ProcessLook(Vector2 input)
    {
        float mouseX = input.x;
        float mouseY = input.y;

        // up/down look
        Rotation -= (mouseY * Time.deltaTime) * ySensitivity; // + gia inverted camera, - gia normal camera
        Rotation = Mathf.Clamp(Rotation, -80f, 80f); //Mathf.Clamp -> gia na valoume oria sto xRotation
        cam.transform.localRotation = Quaternion.Euler(Rotation, 0f, 0f);

        // right/left look
        transform.Rotate(Vector3.up * (mouseX * Time.deltaTime) * xSensitivity);
    }
}
