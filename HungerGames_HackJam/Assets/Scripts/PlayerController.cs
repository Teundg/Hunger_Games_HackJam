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



       

      

       

       

        transform.rotation = Quaternion.Euler(0f, 0f, 0f);






    }





    public void OnMove(InputAction.CallbackContext ctx)

    {

        moveInput = ctx.ReadValue<Vector2>();

    }
}
