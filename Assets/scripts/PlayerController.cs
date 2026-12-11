using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PlayerController : MonoBehaviour
{
    public GameDirector director;
    public float moveSpeed = 8.0f;
    public float minX = -5.5f;
    public float maxX = 5.5f;
    public bool canMove = true;

    void Update()
    {
        if (!canMove)
        {
            return;
        }

        float moveX = GetHorizontalInput();
        Vector3 pos = transform.position;
        pos.x += moveX * moveSpeed * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        transform.position = pos;
    }

    public void CatchCoin(int amount)
    {
        if (!canMove)
        {
            return;
        }

        if (director != null)
        {
            director.AddMoney(amount);
        }
    }

    private float GetHorizontalInput()
    {
        float x = 0f;
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            {
                x -= 1f;
            }
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            {
                x += 1f;
            }
        }
        if (Mouse.current != null && Mouse.current.leftButton.isPressed)
        {
            float mouseDelta = Mouse.current.delta.x.ReadValue();
            if (Mathf.Abs(mouseDelta) > 0.1f)
            {
                x = Mathf.Clamp(mouseDelta * 0.2f, -1f, 1f);
            }
        }
#else
        x = Input.GetAxis("Horizontal");
        if (Input.GetMouseButton(0))
        {
            float mouseDelta = Input.GetAxis("Mouse X");
            if (Mathf.Abs(mouseDelta) > 0.01f)
            {
                x = Mathf.Clamp(mouseDelta, -1f, 1f);
            }
        }
#endif
        return x;
    }
}