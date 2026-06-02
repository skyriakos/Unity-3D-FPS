using UnityEngine;
using UnityEngine.VFX;

public class PlayerShoot : MonoBehaviour
{
    public GameObject Munition;
    public Transform GunBarrelPlayer;
    public float speed = 20f;

    public VisualEffect piouVFX;
    public AudioSource piouSFX;

    void Update()
    {
        

        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        Debug.DrawRay(GunBarrelPlayer.position, GunBarrelPlayer.forward * 3f, Color.blue, 5f);
        Debug.DrawRay(GunBarrelPlayer.position, -GunBarrelPlayer.forward * 3f, Color.cyan, 5f);
        Debug.DrawRay(GunBarrelPlayer.position, GunBarrelPlayer.up * 3f, Color.green, 5f);
        Debug.DrawRay(GunBarrelPlayer.position, -GunBarrelPlayer.up * 3f, Color.yellow, 5f);
        Debug.DrawRay(GunBarrelPlayer.position, GunBarrelPlayer.right * 3f, Color.red, 5f);
        Debug.DrawRay(GunBarrelPlayer.position, -GunBarrelPlayer.right * 3f, Color.magenta, 5f);

        //GameObject sphere = Instantiate(Munition, GunBarrelPlayerPlayer.position, GunBarrelPlayerPlayer.rotation);
        //sphere.GetComponent<Rigidbody>().linearVelocity = -GunBarrelPlayerPlayer.forward * speed;
        //Destroy(sphere, 5f);

        Vector3 shootDirection = GunBarrelPlayer.right;
        GameObject bullet = GameObject.Instantiate(Resources.Load("Prefabs/Bullet") as GameObject, GunBarrelPlayer.position, Quaternion.LookRotation(shootDirection));
        bullet.GetComponent<Rigidbody>().linearVelocity = Quaternion.AngleAxis(Random.Range(-3f, 3f), Vector3.up) * shootDirection * 80;
    }
}