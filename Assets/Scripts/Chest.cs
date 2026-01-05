using UnityEngine;
using TMPro; 

public class Sandik : MonoBehaviour {
    public GameObject oyunBittiYazisi; 

    void Update() {
        if (Input.GetKeyDown(KeyCode.E)) {
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null && Vector3.Distance(transform.position, player.transform.position) < 3f) {
                if (LevelManager.instance.hasKey) {
                    SandigiAc();
                } else {
                    Debug.Log("Anahtar yok");
                }
            }
        }
    }

    void SandigiAc() {
        Debug.Log("Sandık açıldı!");
        transform.Rotate(-90, 0, 0); // Kapağı açmak
        
        if (oyunBittiYazisi != null) {
            oyunBittiYazisi.SetActive(true); // Yazıyı görünür yap
        }

        
        Time.timeScale = 0f; //Oyunu bitince hareketi kesmek için

        this.enabled = false;
    }
}