using System.Collections;
using UnityEngine;
using TMPro; // Wajib diimpor untuk memanipulasi TextMeshPro

public class CountdownManager : MonoBehaviour
{
    [Header("Komponen TextMeshPro 3D")]
    [SerializeField] private TextMeshPro countdownText;

    // Properti static agar script mobil dan enemy bisa mengecek apakah balapan sudah dimulai
    public static bool IsRaceStarted { get; private set; } = false;

    void Start()
    {
        // Pastikan status race di-reset ke FALSE setiap kali scene balapan dimulai/diulang
        IsRaceStarted = false;

        // --- PERBAIKAN: Mengubah komponen pencarian otomatis menjadi jenis TextMeshPro 3D ---
        if (countdownText == null)
        {
            countdownText = GetComponent<TextMeshPro>();
        }

        // Jalankan proses hitung mundur
        StartCoroutine(ProsesHitungMundur());
    }

    private IEnumerator ProsesHitungMundur()
    {
        // Tunggu 0.5 detik di awal agar layar loading benar-benar selesai stabil
        yield return new WaitForSeconds(0.5f);

        // Angka 3
        if (countdownText != null) countdownText.text = "3";
        yield return new WaitForSeconds(1f);

        // Angka 2
        if (countdownText != null) countdownText.text = "2";
        yield return new WaitForSeconds(1f);

        // Angka 1
        if (countdownText != null) countdownText.text = "1";
        yield return new WaitForSeconds(1f);

        // Tulisan MULAI!
        if (countdownText != null) countdownText.text = "GO!";
        IsRaceStarted = true; // Mengizinkan mobil & enemy untuk maju
        yield return new WaitForSeconds(1f);

        // Sembunyikan atau kosongkan teks setelah selesai
        if (countdownText != null) countdownText.text = "";
    }
}