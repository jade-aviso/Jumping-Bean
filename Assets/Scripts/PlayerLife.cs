using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerLife : MonoBehaviour
{
    bool dead = false;
    [SerializeField] AudioSource deathSound;
    [SerializeField] GameObject gameOverPanel;
    [SerializeField] Button tryAgainButton;
    [SerializeField] Button exitButton;

    private void Start()
    {
        gameOverPanel.SetActive(false);
        tryAgainButton.onClick.AddListener(ReloadLevel);
        exitButton.onClick.AddListener(Exit);
    }

    private void Update()
    {
        if(transform.position.y < -1f && !dead)
        {
            Die();
        } 
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Enemy Body"))
        {
            GetComponent<MeshRenderer>().enabled = false;
            GetComponent<Rigidbody>().isKinematic = true;
            GetComponent<BeanMovement>().enabled = false;
            Die();
        }
    }

    void Die()
    {
        dead = true;
        deathSound.Play();
        gameOverPanel.SetActive(true);
        Invoke(nameof(ReloadLevel), 5f);
    }

    void ReloadLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void Exit()
    {
        SceneManager.LoadScene(0);
    }
}