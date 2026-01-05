using UnityEngine;
using UnityEngine.SceneManagement; // Sahne yönetimi için gerekli

public class PortalGecis : MonoBehaviour
{
    

    private void OnTriggerEnter(Collider other)
    {
        
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
}