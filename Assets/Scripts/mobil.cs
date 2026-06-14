using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class mobil : MonoBehaviour
{
    [Header("Pengaturan Kecepatan")]
    public float forwardSpeed = 20f;
    public float sideSpeed = 10f;

    [Header("Pengaturan Speed Boost")]
    [Tooltip("Kecepatan tambahan saat melewati rintangan yang benar (misal +10f)")]
    public float bonusSpeedAmount = 10f; 
    private float currentBonusSpeed = 0f; // Variabel dinamis untuk menampung bonus kecepatan sementara
    private Coroutine boostCoroutine; // Menyimpan referensi coroutine agar tidak tumpang tindih

    [Header("Pengaturan Rem")]
    [Range(0f, 1f)]
    public float brakeFactor = 0.3f;

    [Header("Batas Lintasan X")]
    public float minX = -4f;
    public float maxX = 4f;

    private Rigidbody rb;
    private Camera mainCamera;
    private Quaternion originalCamRotation;

    // --- VARIABEL AUDIO ---
    private AudioSource suaraMesin; 
    private bool suaraSudahMulai = false; // Flag penanda agar fungsi Play() tidak dipanggil berulang-ulang

    private bool isGameOver = false;
    private bool isFinished = false; // Variabel untuk mengunci status menang saat finish

    public static event System.Action OnGameOver;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody>();

        rb.useGravity = false;
        rb.isKinematic = false;
        rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        // Memastikan tag objek diset ke Player agar dikenali oleh garis finish
        gameObject.tag = "Player";

        mainCamera = Camera.main;
        if (mainCamera != null) originalCamRotation = mainCamera.transform.localRotation;

        // --- AMBIL KOMPONEN AUDIO SOURCE ---
        suaraMesin = GetComponent<AudioSource>();
        if (suaraMesin != null)
        {
            // Jangan mainkan suara dulu di awal game (saat countdown berlangsung)
            suaraMesin.Stop(); 
        }
    }

    void Update()
    {
        // Jika sudah Game Over atau sudah Finish, matikan semua input kontrol dan kamera
        if (isGameOver || isFinished) return;

        if (mainCamera != null)
        {
            if (Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyDown(KeyCode.RightControl))
                mainCamera.transform.localRotation = originalCamRotation * Quaternion.Euler(0, 180f, 0);
            else if (Input.GetKeyUp(KeyCode.LeftControl) || Input.GetKeyUp(KeyCode.RightControl))
                mainCamera.transform.localRotation = originalCamRotation;
        }
    }

    void FixedUpdate()
    {
        // --- PROTEKSI HITUNG MUNDUR (COUNTDOWN) ---
        if (!CountdownManager.IsRaceStarted)
        {
            rb.velocity = new Vector3(0f, rb.velocity.y, 0f);
            return;
        }

        // --- KONDISI KETIKA BALAPAN BARU DIMULAI (COUNTDOWN SELESAI) ---
        if (CountdownManager.IsRaceStarted && !suaraSudahMulai && !isGameOver && !isFinished)
        {
            if (suaraMesin != null)
            {
                if (PlayerPrefs.GetInt("SFX_Status", 1) == 0)
                {
                    suaraMesin.mute = true; 
                }
                else
                {
                    suaraMesin.mute = false; 
                    if (!suaraMesin.isPlaying) suaraMesin.Play();
                }
            }
            suaraSudahMulai = true;
        }

        // --- FIXED: KETIKA FINISH, MOBIL DIKUNCI MAJU LURUS SECARA OTOMATIS ---
        if (isFinished && !isGameOver)
        {
            rb.velocity = new Vector3(0f, 0f, forwardSpeed);
            rb.angularVelocity = Vector3.zero;
            return; // Abaikan semua input di bawah (A, D, Shift, dsb)
        }

        // Jika sudah Game Over karena menabrak rintangan, hentikan total
        if (isGameOver) return;

        float horizontal = 0f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) horizontal = -1f;
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) horizontal = 1f;

        // Hitung kecepatan dasar berdasarkan input rem
        float currentForwardSpeed = forwardSpeed;
        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
            currentForwardSpeed = forwardSpeed * brakeFactor;

        Vector3 currentVelocity = rb.velocity;
        currentVelocity.x = horizontal * sideSpeed;
        
        // Kecepatan maju ditambahkan dengan currentBonusSpeed dari Coroutine
        currentVelocity.z = currentForwardSpeed + currentBonusSpeed;
        
        rb.velocity = currentVelocity;

        Vector3 clampedPosition = rb.position;
        clampedPosition.x = Mathf.Clamp(clampedPosition.x, minX, maxX);
        rb.position = clampedPosition;
    }

    // --- FUNGSI: Dipanggil oleh finish.cs saat Player melewati finish ---
    public void TriggerGameWin()
    {
        if (isGameOver || isFinished) return;
        isFinished = true; // Mengunci kontrol player

        // Hentikan coroutine boost jika sedang berjalan
        if (boostCoroutine != null) StopCoroutine(boostCoroutine);
        currentBonusSpeed = 0f;

        // PERBAIKAN: Berikan dorongan awal maju lurus konstan agar mobil tetap melaju melewati finish
        rb.velocity = new Vector3(0f, 0f, forwardSpeed);
        rb.angularVelocity = Vector3.zero;

        Debug.Log("🏁 [WIN] Player melewati finish, melepaskan kamera, dan tetap melaju!");

        // HUBUNGKAN KE GAMEMANAGER: Laporkan bahwa Player berhasil finish
        if (GameManager.Instance != null)
        {
            GameManager.Instance.LaporkanFinish("Player");
        }
    }

    // --- FUNGSI: Dipanggil saat menabrak tank / salah jawaban ---
    public void TriggerGameOver()
    {
        if (isGameOver || isFinished) return;
        isGameOver = true;

        // MATIKAN SUARA MESIN KARENA MOBIL HANCUR/MENABRAK RINTANGAN
        if (suaraMesin != null && suaraMesin.isPlaying)
        {
            suaraMesin.Stop();
        }

        if (boostCoroutine != null) StopCoroutine(boostCoroutine);
        currentBonusSpeed = 0f;

        // Hentikan mobil seketika karena menabrak rintangan
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        Debug.Log("💥 [GAME OVER] Menabrak rintangan jawaban salah!");
        
        if (GameManager.Instance != null)
        {
            GameManager.Instance.GameOverTabrakan();
        }

        OnGameOver?.Invoke();
    }

    public void BeriBonusKecepatan(float durasi)
    {
        if (isGameOver || isFinished) return;

        if (boostCoroutine != null)
        {
            StopCoroutine(boostCoroutine);
        }
        
        boostCoroutine = StartCoroutine(ProsesBoostKecepatan(durasi));
    }

    private IEnumerator ProsesBoostKecepatan(float durasi)
    {
        currentBonusSpeed = bonusSpeedAmount;
        yield return new WaitForSeconds(durasi);
        currentBonusSpeed = 0f;
        boostCoroutine = null;
    }
}