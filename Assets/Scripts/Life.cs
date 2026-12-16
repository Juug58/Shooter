using UnityEngine;
using UnityEngine.UI;

public class Life : MonoBehaviour
{
    public float health = 100f;
    public float maxHealth = 100f;
    public Text healthText;

    public float interactDistance = 5f;
    public LayerMask interactLayer;
    public GameObject explosionPrefab;

    void Start() { UpdateHealthUI(); }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            TryPickUp();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Mine"))
        {
            Collider mineCollider = other.GetComponent<Collider>();
            if(mineCollider != null && mineCollider.enabled)
            {
                mineCollider.enabled = false;
                Explode(other.gameObject);
            }
        }
    }

    void Explode(GameObject mine)
    {
        TakeDamage(10f);
        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, mine.transform.position, mine.transform.rotation);
        } 
        Destroy(mine);
    }

    void TryPickUp()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactDistance, interactLayer))
        {
            if (hit.collider.CompareTag("FirstAidKit"))
            {
                AddHealth(20f);
                Destroy(hit.collider.gameObject);
            }
        }
    }

    public void AddHealth(float amount)
    {
        health += amount;
        if (health > maxHealth) health = maxHealth;
        UpdateHealthUI();
    }

    public void TakeDamage(float amount)
    {
        health -= amount;
        UpdateHealthUI();
    }

    void UpdateHealthUI()
    {
        if (healthText != null) healthText.text = "Жизней: " + health.ToString();
    }
}