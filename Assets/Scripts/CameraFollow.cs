using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float mouseSensitivity = 3f;
    public float distanceFromTarget = 5f;
    
    // Kamerayı yukarı kaydırmak için
    public float heightOffset = 1.8f; 
    
    public Vector2 pitchMinMax = new Vector2(-10, 60);

    private float yaw;   
    private float pitch;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void LateUpdate()
    {
        if (target == null) return;

        yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, pitchMinMax.x, pitchMinMax.y);

        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);

        // Amaç hem geride tutmak hem de 'heightOffset' kadar yukarı kaldırmak
        // target.position + (Vector3.up * heightOffset) ifadesi kameranın merkezini yukarı taşıyıor
        transform.position = target.position + (Vector3.up * heightOffset) - (transform.forward * distanceFromTarget);

        // Karakterin gövdesini sağa sola döndürmeyi açtım
        target.rotation = Quaternion.Euler(0f, yaw, 0f);
    }
}