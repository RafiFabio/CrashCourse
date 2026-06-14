using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class QuestionManager3 : MonoBehaviour
{
    [Header("Billboard Row 3")]
    public TMP_Text billboardText3;

    [Header("Obstacle Row 3 - Drag Manual dari Hierarchy")]
    public Obstacle obstacleLeft3;
    public Obstacle obstacleRight3;

    void Start()
    {
        if (billboardText3 == null)
            billboardText3 = FindTMPTextByName(new[] { "billboard3", "blboard3", "soal3" });

        SpawnQuestion3();
    }

    public void SpawnQuestion3()
    {
        if (obstacleLeft3 == null || obstacleRight3 == null)
        {
            Debug.LogError("❌ QuestionManager3: obstacle belum di-assign!");
            return;
        }

        // --- GENERATE SOAL PERKALIAN GAMPANG ---
        // Menggunakan rentang angka 1 sampai 5 agar hasil perkalian tidak terlalu besar (maksimal 25)
        int a = Random.Range(1, 6); 
        int b = Random.Range(1, 6); 
        int correct = a * b;

        if (billboardText3 != null)
            billboardText3.text = $"{a} x {b}"; // Menggunakan tanda 'x' untuk perkalian

        // --- GENERATE JAWABAN SALAH ---
        int wrong;
        int attempts = 0;
        do
        {
            // Membuat jawaban salah berkisar di sekitar jawaban yang benar (+- beberapa angka)
            wrong = correct + Random.Range(-3, 4);
            attempts++;
            
            if (attempts > 50) 
            { 
                wrong = correct + 2; 
                break; 
            }
        // Pastikan jawaban salah tidak sama dengan benar, dan tidak menghasilkan angka 0 atau minus
        } while (wrong == correct || wrong <= 0);

        // Acak sisi benar (Kiri atau Kanan)
        bool correctLeft = Random.Range(0, 2) == 0;

        if (correctLeft)
        {
            SetupAutoText(obstacleLeft3,  correct, true);
            SetupAutoText(obstacleRight3, wrong,   false);
        }
        else
        {
            SetupAutoText(obstacleLeft3,  wrong,   false);
            SetupAutoText(obstacleRight3, correct, true);
        }

        Debug.Log($"✅ QuestionManager3: {a} x {b} = {correct} | wrong={wrong} | correctSide={(correctLeft ? "LEFT" : "RIGHT")}");
    }

    void SetupAutoText(Obstacle ob, int value, bool isCorrect)
    {
        TMP_Text txt = ob.GetComponentInChildren<TMP_Text>(true);

        if (txt != null)
        {
            txt.gameObject.SetActive(true);
            txt.text  = value.ToString();
            
            // Opsional: Jika kamu ingin warna teks rintangan netral (putih) agar pemain tidak langsung tahu kuncinya sebelum nabrak:
            // txt.color = Color.white; 
            txt.color = isCorrect ? Color.green : Color.red; 
        }
        else
        {
            Debug.LogWarning($"⚠️ Teks tidak ditemukan di dalam anak objek: {ob.name}");
        }

        ob.Init(value, isCorrect, txt);
    }

    // Dipanggil GameManager jika ingin reset soal row 3
    public void ResetObstacles()
    {
        if (obstacleLeft3 != null)
        {
            obstacleLeft3.gameObject.SetActive(true);
        }
        if (obstacleRight3 != null)
        {
            obstacleRight3.gameObject.SetActive(true);
        }
    }

    public void SpawnQuestion3NextFrame()
    {
        StartCoroutine(SpawnDelay());
    }

    IEnumerator SpawnDelay()
    {
        yield return null;
        SpawnQuestion3();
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