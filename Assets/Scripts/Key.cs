using UnityEngine;

public class Anahtar : MonoBehaviour {
    void Update() {
        if (Input.GetKeyDown(KeyCode.F)) {
            GameObject player = GameObject.FindWithTag("Player");
            
            if (player == null) {
                return;
            }

            float mesafe = Vector3.Distance(transform.position, player.transform.position);
            

            if (mesafe < 10f) { // Test için mesafeyi baya artırdım
                LevelManager.instance.KeyPickedUp();
                Debug.Log("Anahtar başarıyla alındı!");
                Destroy(gameObject);
            }
        }
    }
}