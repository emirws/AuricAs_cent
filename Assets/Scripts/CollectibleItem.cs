using UnityEngine;

public class CollectibleItem : MonoBehaviour
{
    [Header("Ayarlar")]
    public int scoreValue = 1; 
    public float rotateSpeed = 100f; 
    public float interactionDistance = 2.5f; 

    private Transform playerTransform;
    private bool isCollected = false; // Çift saymayı önlemek için güvenlik kilidi

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) playerTransform = player.transform;
    }

    void Update()
    {
        transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.E) && playerTransform != null && !isCollected)
        {
            float distance = Vector3.Distance(transform.position, playerTransform.position);
            if (distance <= interactionDistance)
            {
                Collect();
            }
        }
    } 
    public void Collect()
    {
        isCollected = true; // İlk girişte kilitle
        
        if (LevelManager.instance != null)
        {
            LevelManager.instance.CoinCollected();
        }
    
        Destroy(gameObject);
    }
}