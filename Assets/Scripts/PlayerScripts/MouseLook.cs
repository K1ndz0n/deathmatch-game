using UnityEngine;

public class MouseLook : MonoBehaviour
{
    [Header("Sensitivity")]
    public float mouseSensitivity = 2.5f;
    public Transform playerBody;

    [Header("Recoil")]
    public float recoilReturnSpeed = 10f;

    private float mouseXTotal = 0f;
    private float mouseYTotal = 0f;
    private float currentRecoilX = 0f;
    private float currentRecoilY = 0f;

    private void OnEnable()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (Cursor.lockState != CursorLockMode.Locked) return;

        float mouseX = Input.GetAxisRaw("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxisRaw("Mouse Y") * mouseSensitivity;

        mouseYTotal -= mouseY;
        mouseXTotal += mouseX;

        mouseYTotal = Mathf.Clamp(mouseYTotal, -90f, 90f);

        currentRecoilX = Mathf.Lerp(currentRecoilX, 0f, recoilReturnSpeed * Time.deltaTime);
        currentRecoilY = Mathf.Lerp(currentRecoilY, 0f, recoilReturnSpeed * Time.deltaTime);

        transform.localRotation = Quaternion.Euler(mouseYTotal + currentRecoilX, 0f, 0f);
        if (playerBody != null)
        {
            playerBody.rotation = Quaternion.Euler(0f, mouseXTotal + currentRecoilY, 0f);
        }
    }

    public void AddRecoil(float xAmount, float yAmount)
    {
        currentRecoilX -= xAmount;
        currentRecoilY += yAmount;
    }

    public void SetRecoilRecoverySpeed(float speed)
    {
        recoilReturnSpeed = speed;
    }
}