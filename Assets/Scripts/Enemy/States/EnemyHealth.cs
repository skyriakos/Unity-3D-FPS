using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{


    private float maxHealth = 100f;
    private float health;

    public Canvas healthBar;
    public Slider healthSlider;
    public Image healthFill;
    public float lerpSpeed = 3f;

    private float targetHealth;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        targetHealth = Mathf.Lerp(targetHealth, health, Time.deltaTime * lerpSpeed);
        if (healthFill != null)
        {
            healthSlider.value = targetHealth;

        }
        
        if (targetHealth <= 0)
        {
            Destroy(gameObject);    
        }


        ///Debug.Log(targetHealth);
    
    }

    private void LateUpdate()
    {
        healthBar.transform.LookAt(Camera.main.transform);
        healthBar.transform.Rotate(0, 180, 0);
    }

    public void TakeDamage(float dmg)
    {
        health -= dmg;
    }


}
