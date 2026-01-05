using UnityEngine;
using UnityEngine.SceneManagement; // Sahne yönetimi için gerekli

public class WaterDeath : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Eğer çarptığımız objenin etiketi "Water" ise
        if (other.CompareTag("Water"))
        {
            RestartLevel();
        }
    }

    void RestartLevel()
    {
        // Mevcut aktif sahneyi yeniden yükle
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}