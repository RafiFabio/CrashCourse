using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class QuestionManager : MonoBehaviour
{
    [Header("Spawning Row 1")]
    public GameObject obstaclePrefab;
    public float spawnZ = 30f;

    [Header("Billboard Row 1")]
    [SerializeField] private TMP_Text billboardText;

    [Header("Obstacle Row 1 - Drag Manual (Jika tidak pakai Prefab)")]
    public Obstacle obstacleLeft1;
    public Obstacle obstacleRight1;

    private GameObject lastObstacleParent;

    void Start()
    {
        if (billboardText == null)
            billboardText = FindTMPTextByName(new[] { "billboard", "question", "soal" });

        SpawnQuestion();
    }

    public void SpawnQuestion()
    {
        // 1. Generate matematika penjumlahan dasar
        int a = Random.Range(1, 11);
        int b = Random.Range(1, 11);
        int correct = a + b;

        if (billboardText != null)
            billboardText.text = $"{a} + {b}";

        // 2. Bersihkan objek rintangan lama jika menggunakan sistem prefab otomatis
        if (lastObstacleParent != null)
        {
            Destroy(lastObstacleParent);
        }

        Obstacle leftOb = obstacleLeft1;
        Obstacle rightOb = obstacleRight1;

        // 3. Sistem Instansiasi Prefab otomatis jika di-assign di Inspector
        if (obstaclePrefab != null)
        {
            GameObject obj = Instantiate(obstaclePrefab, new Vector3(0f, 0f, spawnZ), Quaternion.identity);
            lastObstacleParent = obj;

            Transform left = FindChildByName(obj.transform, "left");
            Transform right = FindChildByName(obj.transform, "right");

            if (left == null || right == null)
            {
                Debug.LogError("❌ Child 'left' atau 'right' tidak ditemukan di prefab rintangan!");
                return;
            }

            leftOb = left.GetComponentInChildren<Obstacle>();
            rightOb = right.GetComponentInChildren<Obstacle>();
        }

        // 4. Validasi komponen pengaman
        if (leftOb == null || rightOb == null)
        {
            Debug.LogError("❌ Row 1: Komponen script 'Obstacle' tidak ditemukan pada objek kiri/kanan!");
            return;
        }

        // 5. Generate nilai jawaban salah (Looping aman anti kembar)
        int wrong;
        int attempts = 0;
        do
        {
            wrong = correct + Random.Range(-3, 5);
            attempts++;
            if (attempts > 50) { wrong = correct + 1; break; }
        } 
        while (wrong == correct || wrong < 0);

        // 6. Acak penempatan posisi gerbang (Kiri atau Kanan)
        bool correctLeft = Random.Range(0, 2) == 0;

        if (correctLeft)
        {
            SetupAutoText(leftOb, correct, true);
            SetupAutoText(rightOb, wrong, false);
        }
        else
        {
            SetupAutoText(leftOb, wrong, false);
            SetupAutoText(rightOb, correct, true);
        }

        Debug.Log($"✅ Row 1 Berhasil Dibuat: {a} + {b} = {correct} | Salah: {wrong} | Posisi Benar: {(correctLeft ? "KIRI" : "KANAN")}");
    }

    void SetupAutoText(Obstacle ob, int value, bool isCorrect)
    {
        // Otomatis mencari komponen TMP_Text di dalam anak objek rintangan (Mencegah salah drag di Inspector)
        TMP_Text txt = ob.GetComponentInChildren<TMP_Text>(true);

        if (txt != null)
        {
            txt.gameObject.SetActive(true);
            txt.text = value.ToString();
            txt.color = isCorrect ? Color.green : Color.red;
        }
        else
        {
            Debug.LogWarning($"⚠️ Komponen TextMeshPro tidak ditemukan di anak objek: {ob.name}");
        }

        // Kirim data inisialisasi ke skrip rintangan individu
        ob.Init(value, isCorrect, txt);
    }

    Transform FindChildByName(Transform parent, string name)
    {
        foreach (Transform t in parent.GetComponentsInChildren<Transform>(true))
        {
            if (t.name.ToLower().Contains(name.ToLower()))
                return t;
        }
        return null;
    }

    TMP_Text FindTMPTextByName(string[] names)
    {
        // Menggunakan FindObjectsByType yang jauh lebih cepat dibanding FindObjectsOfType versi lama
        TMP_Text[] allTexts = FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var t in allTexts)
        {
            string lowerName = t.name.ToLower();
            foreach (var n in names)
            {
                if (lowerName.Contains(n)) return t;
            }
        }
        return null;
    }

    public void ClearCurrentQuestionRow()
    {
        if (lastObstacleParent != null)
            Destroy(lastObstacleParent);
    }

    public void SpawnQuestionNextFrame()
    {
        StartCoroutine(SpawnDelay());
    }

    IEnumerator SpawnDelay()
    {
        ClearCurrentQuestionRow();
        yield return null; // Beri jeda 1 frame agar proses destroy bersih dari memory Unity
        SpawnQuestion();
    }
}