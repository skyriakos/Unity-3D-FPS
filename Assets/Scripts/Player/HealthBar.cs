using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public float health;
    public float timer;
    public float maxHealth = 100f;
    public float speed = 2f;
    public Image frontHealthBar;
    public Image backHealthBar;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        health = Mathf.Clamp(health, 0, maxHealth); // 0 <= health <= maxhealth
        UpdateHealthUI();

        if (Input.GetKeyDown(KeyCode.Z))
        {
            Damage(10);
        }

    }

    public void UpdateHealthUI()
    {
        //Debug.Log(health);
        float fillF = frontHealthBar.fillAmount;
        float fillB = backHealthBar.fillAmount;
        float percentage = health / maxHealth;

        if (fillB > percentage) // otan fame damage
        {
            frontHealthBar.fillAmount = percentage;
            backHealthBar.color = Color.red;

            timer += Time.deltaTime;
            float completeTime = timer / speed;
            backHealthBar.fillAmount = Mathf.Lerp(fillB, percentage, completeTime); // gia smooth kinish apo a sto b se xrono t (Lerp(a,b,t))


        }
    }

    public void Damage(float damage)
    {
        health -= damage;
        timer = 0f;

    }

}
