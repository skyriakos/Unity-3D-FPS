using UnityEngine;

public class Bullet : MonoBehaviour
{
    public void OnCollisionEnter(Collision collision)
    {
        Transform hitTransform = collision.transform;

        //Debug.Log(hitTransform.name);
        if (hitTransform.CompareTag("Player"))
        {
            Debug.Log("hit Player");
            hitTransform.GetComponent<HealthBar>().Damage(20);
        }


        if (hitTransform.CompareTag("Enemy"))
        {
            Debug.Log("hit Enemy");
            hitTransform.GetComponent<EnemyHealth>().TakeDamage(20);
        }


        Destroy(gameObject);
    }
}
