using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    Vector2 moveInput;

    Vector2 lookInput;

    void Update()

    {

        Vector3 dir = new Vector3(moveInput.x, moveInput.y, 0);

        transform.position += dir * 5f * Time.deltaTime;



        Vector3 MouseWorldPosition = Camera.main.ScreenToWorldPoint(lookInput);

        MouseWorldPosition.z = 0f;

        Vector3 MouseDirection = (MouseWorldPosition - transform.position).normalized;

        float angle = Mathf.Atan2(MouseDirection.y, MouseDirection.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0f, 0f, angle);






    }





    public void OnMove(InputAction.CallbackContext ctx)

    {

        moveInput = ctx.ReadValue<Vector2>();

    }
}
