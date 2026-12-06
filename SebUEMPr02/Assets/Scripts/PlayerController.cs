using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Player Movement")]
    public float walkSpeed = 6.0f;
    public float runSpeed = 12.0f;
    public float jump = 8.0f;
    public float gravity = 20.0f;

    [Header("Player Camera")]
    public Camera camera;
    public float mouseHorizontal = 3.0f;
    public float mouseVertical = 3.0f;
    public float minRotation = -65.0f;
    public float maxRotation = 65.0f;
    float h_mouse, v_mouse;

    public bool isGrounded;
    private Vector3 move = Vector3.zero;
    CharacterController characterController;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
    }
    void Update()
    {
        h_mouse = mouseHorizontal * Input.GetAxis("Mouse X");
        v_mouse += mouseVertical * Input.GetAxis("Mouse Y");

        v_mouse = Mathf.Clamp(v_mouse, minRotation, maxRotation);
        camera.transform.localEulerAngles = new Vector3(-v_mouse, 0, 0);
        transform.Rotate(0, h_mouse, 0);

        if (characterController.isGrounded)
        {
            isGrounded = true;
            move = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));

            if (Input.GetKey(KeyCode.LeftShift))
            {
                move = transform.TransformDirection(move) * runSpeed;
            }
            else
            {
                move = transform.TransformDirection(move) * walkSpeed;
            }

            if (Input.GetKey(KeyCode.Space))
            {
                move.y = jump;
                isGrounded = false;
            }
        }
        move.y -= gravity * Time.deltaTime;
        characterController.Move(move * Time.deltaTime);
    }
}
