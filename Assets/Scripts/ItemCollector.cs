using UnityEngine;
using UnityEngine.UI;

public class ItemCollector : MonoBehaviour
{

    int coinCount = 0;
    [SerializeField] AudioSource coinSound;
    [SerializeField] Text coinsText;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Coin"))
        {
            Destroy(other.gameObject);
            coinCount++;
            coinsText.text = "Coins: " + coinCount;
            coinSound.Play();
        }
    }


}
