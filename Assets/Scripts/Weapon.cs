using UnityEngine;

public class Weapon : MonoBehaviour
{
    public Transform firePoint;
    public GameObject bulletPrefab;

    public AudioClip shootSound;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        audioSource.playOnAwake = false;
    }

    void Update()
    {
        // 1. Logika Mengatur Arah Tembakan (Memutar FirePoint)
        // Jika menekan D (Kanan)
        if (Input.GetAxisRaw("Horizontal") > 0)
        {
            firePoint.rotation = Quaternion.Euler(0, 0, 0); // Menghadap Kanan (0 derajat)
        }
        // Jika menekan A (Kiri)
        else if (Input.GetAxisRaw("Horizontal") < 0)
        {
            firePoint.rotation = Quaternion.Euler(0, 0, 180); // Menghadap Kiri (180 derajat)
        }
        // Jika menekan W (Atas)
        else if (Input.GetAxisRaw("Vertical") > 0)
        {
            firePoint.rotation = Quaternion.Euler(0, 0, 90); // Menghadap Atas (90 derajat)
        }
        // Jika menekan S (Bawah)
        else if (Input.GetAxisRaw("Vertical") < 0)
        {
            firePoint.rotation = Quaternion.Euler(0, 0, -90); // Menghadap Bawah (-90 derajat)
        }

        // 2. Logika Menembak
        if (Input.GetButtonDown("Fire1"))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        // ADD THIS LINE - Play shoot sound
        if (shootSound != null)
        {
            audioSource.PlayOneShot(shootSound);
        }

        // Munculkan peluru sesuai rotasi FirePoint saat ini
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
    }
}
