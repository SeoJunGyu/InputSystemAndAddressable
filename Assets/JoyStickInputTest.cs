using UnityEngine;
using UnityEngine.InputSystem;

public class JoyStickInputTest : MonoBehaviour
{
    public float moveSpeed;
    public float rotSpeed;

    private Vector2 playerRot;
    private Vector2 playerMove;
    private Vector2 playerLook;

    public void OnMove(InputAction.CallbackContext context)
    {
        playerMove = context.ReadValue<Vector2>();
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        playerLook = context.ReadValue<Vector2>();
    }

    public void OnChangeColor(InputAction.CallbackContext context)
    {
        Color color = Color.black;
        switch (context.action.activeControl.name)
        {
            case "buttonSouth":
                color = Color.red;
                break;
            case "buttonEast":
                color = Color.green;
                break;
            case "buttonWest":
                color = Color.blue;
                break;
            case "buttonNorth":
                color = Color.yellow;
                break;
        }

        GetComponent<Renderer>().material.color = color;
    }

    private void Update()
    {
        Move(playerMove);
        Look(playerLook);
    }

    private void Move(Vector2 direction)
    {
        if (direction.sqrMagnitude < 0.01)
        {
            return;
        }

        var scaledMoveSpeed = moveSpeed * Time.deltaTime;
        transform.position += new Vector3(direction.x, direction.y, 0) * scaledMoveSpeed;
    }

    private void Look(Vector2 rotate)
    {
        if (rotate.sqrMagnitude < 0.01)
        {
            return;
        }

        var scaledRotSpeed = rotSpeed * Time.deltaTime;
        transform.Rotate(new Vector3(rotate.y, -rotate.x, 0) * scaledRotSpeed);
    }
}
