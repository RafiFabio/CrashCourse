using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class QuestionManager4 : MonoBehaviour
{
    [Header("Billboard Row 4")]
    public TMP_Text billboardText4;

    [Header("Obstacle Row 4 - Drag Manual dari Hierarchy")]
    public Obstacle obstacleLeft4;
    public Obstacle obstacleRight4;

    void Start()
    {
        if (billboardText4 == null)
            billboardText4 = FindTMPTextByName(new[] { "billboard4", "blboard4", "soal4" });

        SpawnQuestion4();
    }

    public void SpawnQuestion4()
    {
        if (obstacleLeft4 == null || obstacleRight4 == null)
        {
            Debug.LogError("❌ QuestionManager4: obstacle belum di-assign!");
            return;
        }

        // --- LOGIKA PEMBAGIAN MUDAH DAN BULAT (1-5) ---
        // Tentukan hasil bagi yang mudah (angka 1 sampai 5)
        int correct = Random.Range(1, 6); 
        // Tentukan angka pembagi yang mudah (angka 1 to 5)
        int b = Random.Range(1, 6);       
        
        // Rumus dibalik: Angka yang dibagi (a) didapat dari (Hasil Benar x Pembagi)
        // Contoh: correct = 3, b = 2, maka a = 6. Soal di game: "6 : 2" (pasti bulat 3)
        int a = correct * b;

        if (billboardText4 != null)
            billboardText4.text = $"{a} : {b}"; // Menampilkan simbol titik dua (:) untuk pembagian

        // Generate jawaban salah (tetap angka bulat positif)
        int wrong;
        int attempts = 0;
        do
        {
            // Variasi jawaban salah di sekitar jawaban benar
            wrong = correct + Random.Range(-2, 3);
            attempts++;
            if (attempts > 50) { wrong = correct + 1; break; }
        } while (wrong == correct || wrong <= 0); // Proteksi agar tidak kembar dan tidak minus/nol

        // Acak posisi rintangan (Kiri atau Kanan)
        bool correctLeft = Random.Range(0, 2) == 0;

        if (correctLeft)
        {
            SetupAutoText(obstacleLeft4,  correct, true);
            SetupAutoText(obstacleRight4, wrong,   false);
        }
        else
        {
            SetupAutoText(obstacleLeft4,  wrong,   false);
            SetupAutoText(obstacleRight4, correct, true);
        }

        Debug.Log($"✅ QuestionManager4 Generated: {a} : {b} = {correct} | Jawaban Salah = {wrong}");
    }

    void SetupAutoText(Obstacle ob, int value, bool isCorrect)
    {
        TMP_Text txt = ob.GetComponentInChildren<TMP_Text>(true);

        if (txt != null)
        {
            txt.gameObject.SetActive(true);
            txt.text  = value.ToString();
            txt.color = isCorrect ? Color.green : Color.red;
        }
        else
        {
            Debug.LogWarning($"⚠️ Teks tidak ditemukan di dalam anak objek: {ob.name}");
        }

        ob.Init(value, isCorrect, txt);
    }

    // Dipanggil oleh GameManager/Trigger jika scene di-reset
    public void ResetObstacles()
    {
        if (obstacleLeft4 != null)
        {
            obstacleLeft4.gameObject.SetActive(true);
        }
        if (obstacleRight4 != null)
        {
            obstacleRight4.gameObject.SetActive(true);
        }
    }

    public void SpawnQuestion4NextFrame()
    {
        StartCoroutine(SpawnDelay());
    }

    IEnumerator SpawnDelay()
    {
        yield return null;
        SpawnQuestion4();
    }

    TMP_Text FindTMPTextByName(string[] names)
    {
        TMP_Text[] all = FindObjectsOfType<TMP_Text>(true);
        foreach (var t in all)
        {
            string lower = t.name.ToLower();
            foreach (var n in names)
                if (lower.Contains(n)) return t;
        }
        return null;
    }
}