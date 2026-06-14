using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class QuestionManager5 : MonoBehaviour
{
    [Header("Billboard Row 5")]
    public TMP_Text billboardText5;

    [Header("Obstacle Row 5 - Drag Manual dari Hierarchy")]
    public Obstacle obstacleLeft5;
    public Obstacle obstacleRight5;

    void Start()
    {
        if (billboardText5 == null)
            billboardText5 = FindTMPTextByName(new[] { "billboard5", "blboard5", "soal5" });

        SpawnQuestion5();
    }

    public void SpawnQuestion5()
    {
        if (obstacleLeft5 == null || obstacleRight5 == null)
        {
            Debug.LogError("❌ QuestionManager5: obstacle belum di-assign!");
            return;
        }

        int a = Random.Range(1, 11); // Angka pertama (1-10)
        int b = Random.Range(1, 11); // Angka kedua (1-10)
        int c = Random.Range(1, 11); // Angka ketiga (1-10)
        
        int correct = 0;
        string formulaText = "";

        // Acak jenis pola soal: 0 untuk (x + x) - x, 1 untuk (x - x) + x
        int tipeSoal = Random.Range(0, 2);

        if (tipeSoal == 0)
        {
            // --- POLA: (a + b) - c ---
            // Proteksi: Pastikan hasil akhir tidak minus atau nol
            while ((a + b) - c <= 0)
            {
                c = Random.Range(1, 11); // Acak ulang c jika hasilnya <= 0
            }
            correct = (a + b) - c;
            formulaText = $"({a} + {b}) - {c}";
        }
        else
        {
            // --- POLA: (a - b) + c ---
            // Proteksi: Pastikan di dalam kurung (a - b) tidak minus agar anak-anak tidak bingung
            if (a < b)
            {
                int temp = a;
                a = b;
                b = temp; // Tukar posisi agar selalu (Angka Besar - Angka Kecil)
            }
            correct = (a - b) + c;
            formulaText = $"({a} - {b}) + {c}";
        }

        // Tampilkan soal ke papan billboard
        if (billboardText5 != null)
            billboardText5.text = formulaText;

        // Generate jawaban salah
        int wrong;
        int attempts = 0;
        do
        {
            wrong = correct + Random.Range(-3, 4); // Variasi jawaban salah di sekitar jawaban benar
            attempts++;
            if (attempts > 50) { wrong = correct + 2; break; }
        } while (wrong == correct || wrong <= 0); // Proteksi jangan sampai kembar atau bernilai <= 0

        // Acak posisi rintangan (Kiri atau Kanan)
        bool correctLeft = Random.Range(0, 2) == 0;

        if (correctLeft)
        {
            SetupAutoText(obstacleLeft5,  correct, true);
            SetupAutoText(obstacleRight5, wrong,   false);
        }
        else
        {
            SetupAutoText(obstacleLeft5,  wrong,   false);
            SetupAutoText(obstacleRight5, correct, true);
        }

        Debug.Log($"✅ QuestionManager5 Generated: {formulaText} = {correct} | Jawaban Salah = {wrong}");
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

    // Dipanggil saat scene di-reset / restart permainan
    public void ResetObstacles()
    {
        if (obstacleLeft5 != null)
        {
            obstacleLeft5.gameObject.SetActive(true);
        }
        if (obstacleRight5 != null)
        {
            obstacleRight5.gameObject.SetActive(true);
        }
    }

    public void SpawnQuestion5NextFrame()
    {
        StartCoroutine(SpawnDelay());
    }

    IEnumerator SpawnDelay()
    {
        yield return null;
        SpawnQuestion5();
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