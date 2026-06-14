using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class finish : MonoBehaviour
{
    private bool sudahAdaPemenang = false; 

    private void Start()
    {
        sudahAdaPemenang = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (sudahAdaPemenang) return;

        if (other.CompareTag("Player") || other.CompareTag("Enemy"))
        {
            sudahAdaPemenang = true;

            // --- TRICK UTAMA: Matikan script pengikut kamera agar kamera berhenti diam di tempat ---
            Camera kameraUtama = Camera.main;
            if (kameraUtama != null)
            {
                // Mencari komponen script pengikut kamera yang menempel di Kamera Utama.
                // Sesuai daftar file kamu, nama script-nya kemungkinan adalah "CameraFollow"
                MonoBehaviour cameraScript = kameraUtama.GetComponent<MonoBehaviour>();
                
                if (cameraScript != null)
                {
                    cameraScript.enabled = false; // Matikan script pengikutnya! Kameranya akan langsung diam di posisinya saat ini.
                }
            }

            // Atur logika pergerakan otomatis akhir untuk Player
            mobil komponenPlayer = GameObject.FindObjectOfType<mobil>();
            if (komponenPlayer != null)
            {
                komponenPlayer.TriggerGameWin(); 
            }

            // Atur logika pergerakan otomatis akhir untuk Enemy (Musuh)
            HentikanKontrolMusuh();

            // Laporkan ke GameManager siapa pemenangnya untuk memunculkan notif UI
            if (GameManager.Instance != null)
            {
                GameManager.Instance.LaporkanFinish(other.tag);
            }
        }
    }

    private void HentikanKontrolMusuh()
    {
        enemy[] semuaMusuh = GameObject.FindObjectsOfType<enemy>();
        foreach (enemy musuh in semuaMusuh)
        {
            // Matikan script AI-nya agar tidak belok-belok lagi, tapi biarkan Rigidbody-nya tetap menggelinding maju lurus ke depan
            musuh.enabled = false; 
            
            Rigidbody rbMusuh = musuh.GetComponent<Rigidbody>();
            if (rbMusuh != null)
            {
                // Berikan kecepatan maju lurus konstan agar musuh tetap melaju melewati finish
                rbMusuh.velocity = new Vector3(0f, 0f, 25f); 
                rbMusuh.angularVelocity = Vector3.zero;
            }
        }
    }
}