using UnityEngine;

public class enemy : MonoBehaviour
{
    [Header("Pengaturan Pergerakan Balap")]
    public float forwardSpeed = 25f;    // Dinaikkan ke 25 agar agresif menyalip Player
    public float sideSpeed = 25f;       // Sangat responsif saat banting setir pindah lajur
    public float minX = -3.2f;          // Koordinat aspal jalur kiri
    public float maxX = 3.2f;           // Koordinat aspal jalur kanan

    [Header("Radar Lebar Kotak (Anti-Tank)")]
    public float jarakDeteksiTank = 20f; // Jarak jangkauan radar ke depan (bersiap lebih awal)
    public Vector3 ukuranRadarBox = new Vector3(1.2f, 0.5f, 0.5f); // Setengah lebar area deteksi kotak

    private Rigidbody rb;
    private float targetX;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody>();

        // KUNCI FISIKA UTAMA BALAPAN PURE
        rb.useGravity = false;
        rb.isKinematic = false; 

        rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        // Reset total gaya gesek udara bawaan Unity agar mobil tidak loyo
        rb.drag = 0f;
        rb.angularDrag = 0f;

        gameObject.tag = "Enemy"; 

        // Tentukan jalur awal saat start game
        targetX = (transform.position.x > 0f) ? maxX : minX;
    }

    void FixedUpdate()
    {
        // --- PROTEKSI HITUNG MUNDUR (COUNTDOWN) ---
        // Enemy AI juga wajib diam membeku di garis start sampai aba-aba GO! berkumandang
        if (!CountdownManager.IsRaceStarted)
        {
            rb.velocity = new Vector3(0f, rb.velocity.y, 0f);
            return;
        }

        // 1. PINDAIAN RADAR KOTAK LEBAR UNTUK MENGHINDARI TANK DARI JAUH
        PindaiDanHindariTankBox();

        // 2. EKSEKUSI PERGERAKAN INSTAN (ANTI-MELAMBAT)
        float sisaJarakX = targetX - rb.position.x;
        float kecepatanX = Mathf.Clamp(sisaJarakX * sideSpeed, -sideSpeed, sideSpeed);

        // Memaksa kecepatan maju selalu konstan melesat ke depan (Z positif)
        rb.velocity = new Vector3(kecepatanX, 0f, forwardSpeed);

        // Proteksi bodi mobil agar tidak keluar dari marka jalan raya
        Vector3 clampedPosition = rb.position;
        clampedPosition.x = Mathf.Clamp(clampedPosition.x, minX, maxX);
        rb.position = clampedPosition;
    }

    /// <summary>
    /// Menggunakan BoxCast (Radar kotak lebar) agar Tank di lajur depan pasti terdeteksi dari jauh
    /// </summary>
    void PindaiDanHindariTankBox()
    {
        RaycastHit hit;

        // Tembakkan radar berbentuk kotak/balok ke depan sepanjang lajur sumbu Z
        bool adaObjekDiDepan = Physics.BoxCast(
            transform.position, 
            ukuranRadarBox, 
            Vector3.forward, 
            out hit, 
            transform.rotation, 
            jarakDeteksiTank
        );

        if (adaObjekDiDepan)
        {
            // Cek objek murni dari nama GameObject saja (Aman dari eror Tag)
            if (hit.collider.name.ToLower().Contains("tank"))
            {
                // TANK TERDETEKSI DARI JAUH! AI otomatis langsung banting setir ke lajur kosong seberang
                targetX = (rb.position.x > 0f) ? minX : maxX;
                
                Debug.Log("🤖 AI Enemy: 'Radar Box mendeteksi Tank dari jauh! Otomatis ganti lajur!'");
            }
        }
    }

    /// <summary>
    /// Logika otomatis menembus rintangan matematika (Obstacle) layaknya hantu
    /// </summary>
    void OnCollisionEnter(Collision col)
    {
        if (col.collider.CompareTag("Obstacle") || col.collider.name.ToLower().Contains("obstacle"))
        {
            Collider[] obstacleColliders = col.gameObject.GetComponentsInChildren<Collider>(true);
            Collider myCollider = GetComponent<Collider>();

            if (myCollider != null)
            {
                Physics.IgnoreCollision(col.collider, myCollider, true);
                foreach (Collider c in obstacleColliders)
                {
                    if (c != null) Physics.IgnoreCollision(c, myCollider, true);
                }
            }
        }
    }
}