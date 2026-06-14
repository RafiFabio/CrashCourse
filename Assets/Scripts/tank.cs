using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TankGerak : MonoBehaviour
{
    [Header("Pengaturan Gerak")]
    [Tooltip("Kecepatan tank melaju. Gunakan nilai positif jika tank menghadap ke arah jalan, atau nilai negatif jika tank dipasang menghadap player (mundur).")]
    public float kecepatanTank = 10f; 

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody>();

        // Menggunakan Kinematic agar gerakan stabil pada lintasan (Spline) dan tidak terganggu gaya luar
        rb.isKinematic = true; 
        rb.useGravity = false;
    }

    void FixedUpdate()
    {
        // transform.forward akan selalu mengambil arah moncong/depan tank secara dinamis
        Vector3 arahGerak = transform.forward;

        // Hitung posisi baru berdasarkan arah hadap tank saat ini
        Vector3 posisiBaru = rb.position + arahGerak * kecepatanTank * Time.fixedDeltaTime;
        
        // Menggunakan MovePosition agar perpindahan objek Kinematic mulus dan sinkron dengan sistem fisika
        rb.MovePosition(posisiBaru);
    }

    // Menggunakan OnTriggerEnter karena objek bersifat Kinematic.
    // PASTIKAN komponen Collider di Tank atau di Mobil kamu sudah di-centang "Is Trigger"!
    private void OnTriggerEnter(Collider other)
    {
        // Deteksi jika yang menabrak/ditabrak adalah objek dengan Tag "Player"
        if (other.CompareTag("Player"))
        {
            Debug.Log("💥 Game Over! Player menabrak tank yang sedang melaju.");
            TriggerGameOver();
        }
    }

    void TriggerGameOver()
    {
        // Mencari script mobil player di dalam scene untuk memicu fungsi Game Over bawaannya
        mobil playerMobil = FindObjectOfType<mobil>();
        if (playerMobil != null)
        {
            playerMobil.TriggerGameOver();
        }
        else
        {
            // Fail-safe jika script mobil tidak ditemukan, langsung freeze game
            Time.timeScale = 0f; 
        }
    }
}