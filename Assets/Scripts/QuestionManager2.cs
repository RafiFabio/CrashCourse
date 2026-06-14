using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class QuestionManager2 : MonoBehaviour
{
    [Header("Billboard Row 2")]
    public TMP_Text billboardText2;

    [Header("Obstacle Row 2 - Drag Manual dari Hierarchy")]
    public Obstacle obstacleLeft2;
    public Obstacle obstacleRight2;

    void Start()
    {
        if (billboardText2 == null)
            billboardText2 = FindTMPTextByName(new[] { "billboard2", "blboard2", "soal2" });

        SpawnQuestion2();
    }

    public void SpawnQuestion2()
    {
        if (obstacleLeft2 == null || obstacleRight2 == null)
        {
            Debug.LogError("❌ QuestionManager2: obstacle belum di-assign!");
            return;
        }

        // Generate soal pengurangan
        int a = Random.Range(1, 11);
        int b = Random.Range(1, 11);
        if (a < b) { int t = a; a = b; b = t; }
        int correct = a - b;

        if (billboardText2 != null)
            billboardText2.text = $"{a} - {b}";

        // Generate jawaban salah
        int wrong;
        int attempts = 0;
        do
        {
            wrong = correct + Random.Range(-3, 5);
            attempts++;
            if (attempts > 50) { wrong = correct + 1; break; }
        } while (wrong == correct || wrong < 0);

        // Acak sisi benar
        bool correctLeft = Random.Range(0, 2) == 0;

        if (correctLeft)
        {
            SetupAutoText(obstacleLeft2,  correct, true);
            SetupAutoText(obstacleRight2, wrong,   false);
        }
        else
        {
            SetupAutoText(obstacleLeft2,  wrong,   false);
            SetupAutoText(obstacleRight2, correct, true);
        }

        Debug.Log($"✅ QuestionManager2: {a} - {b} = {correct} | wrong={wrong} | correctSide={(correctLeft ? "LEFT" : "RIGHT")}");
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

    // Dipanggil GameManager jika ingin reset soal row 2
    public void ResetObstacles()
    {
        if (obstacleLeft2 != null)
        {
            // Aktifkan kembali collider & reset triggered
            obstacleLeft2.gameObject.SetActive(true);
        }
        if (obstacleRight2 != null)
        {
            obstacleRight2.gameObject.SetActive(true);
        }
    }

    public void SpawnQuestion2NextFrame()
    {
        StartCoroutine(SpawnDelay());
    }

    IEnumerator SpawnDelay()
    {
        yield return null;
        SpawnQuestion2();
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