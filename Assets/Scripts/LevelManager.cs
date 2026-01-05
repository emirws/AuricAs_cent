using UnityEngine;
using System.Collections.Generic;

public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;
    
    [Header("Ayarlar")]
    public int totalCoinsToCollect = 3;
    private int collectedCoins = 0;

    [Header("Düşecek Bloklar")]
    public List<Rigidbody> fallingBlocks; // Düşecek blokların Rigidbody'lerini buraya sürükle

    void Awake()
    {
        instance = this;
    }
    
    
    
    public bool hasKey = false; 

    public void KeyPickedUp() {
        hasKey = true;
        Debug.Log("Envantere anahtar eklendi!");
    }

    public void CoinCollected()
    {
        collectedCoins++;
        Debug.Log("Coin toplandı! Toplam: " + collectedCoins);

        if (collectedCoins >= totalCoinsToCollect)
        {
            DropBlocks();
        }
    }

    void DropBlocks()
    {
        Debug.Log("3 Coin toplandı, bloklar düşüyor!");
        
        foreach (Rigidbody rb in fallingBlocks)
        {
            if (rb != null)
            {
                rb.isKinematic = false; // Kinematiği kapat ki fizik başlasın
                rb.useGravity = true;   // Yerçekimini aç
            }
        }
    }
}