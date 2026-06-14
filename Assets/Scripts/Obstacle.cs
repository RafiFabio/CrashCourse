using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Obstacle : MonoBehaviour
{
    [Header("Answer Settings")]
    public int answer;
    public bool isCorrect;

    [Header("Optional (Auto or Manual)")]
    public TMP_Text text;

    [Header("Physics Settings")]
    public PhysicMaterial frictionlessMaterial;

    [Header("Speed Boost Settings")]
    [Tooltip("Durasi bonus kecepatan dalam hitungan detik (misal 0.7 detik)")]
    public float durasiBoost = 0.7f; 

    private bool triggered = false;
    private Collider[] colliders;
    private List<Rigidbody> myRigidbodies = new List<Rigidbody>();
    private BoxCollider bumperSensor;
    private bool hasInitialized = false;

    void Awake()
    {
        SetupAwalKomponen();
    }

    void Start()
    {
        if (!hasInitialized)
        {
            ApplyObstacleLogic();
        }
    }

    void SetupAwalKomponen()
    {
        if (colliders != null && colliders.Length > 0) return;
        AmankanKomponenFisika();
        BuatBumperSensorOtomatis();
    }

    void AmankanKomponenFisika()
    {
        List<Collider> safeColliders = new List<Collider>();
        foreach (Collider c in GetComponentsInChildren<Collider>(true))
        {
            MeshCollider mc = c as MeshCollider;
            if (mc != null && !mc.convex)
            {
                mc.enabled = false;
                Debug.Log($"[Obstacle] MeshCollider non-convex dimatikan: {c.gameObject.name}");
                continue;
            }
            safeColliders.Add(c);
        }
        colliders = safeColliders.ToArray();

        myRigidbodies.Clear();
        Rigidbody[] rbs = GetComponentsInChildren<Rigidbody>(true);
        if (rbs != null) myRigidbodies.AddRange(rbs);

        Rigidbody parentRb = GetComponent<Rigidbody>();
        if (parentRb != null && !myRigidbodies.Contains(parentRb))
            myRigidbodies.Add(parentRb);
    }

    void BuatBumperSensorOtomatis()
    {
        Transform existing = transform.Find("BumperSensor");
        if (existing != null)
        {
            bumperSensor = existing.GetComponent<BoxCollider>();
            return;
        }

        GameObject sensorObj = new GameObject("BumperSensor");
        sensorObj.transform.SetParent(this.transform);
        sensorObj.transform.localPosition = new Vector3(0f, 1f, -1.5f);

        bumperSensor = sensorObj.AddComponent<BoxCollider>();
        bumperSensor.size      = new Vector3(4.5f, 4f, 0.5f);
        bumperSensor.isTrigger = true;

        var detector = sensorObj.AddComponent<ObstacleTriggerForwarder>();
        detector.parentObstacle = this;
    }

    public void Init(int ans, bool correct, TMP_Text overrideText = null)
    {
        SetupAwalKomponen();

        answer    = ans;
        isCorrect = correct;
        triggered = false;

        if (overrideText != null) text = overrideText;

        EnsureColliderForwarders();
        ApplyObstacleLogic();
        
        hasInitialized = true;
    }

    void ApplyObstacleLogic()
    {
        if (isCorrect)
        {
            if (bumperSensor != null) bumperSensor.enabled = false;
            MatikanSolidBlocker();

            foreach (Collider c in colliders)
                if (c != null && c != bumperSensor)
                {
                    c.isTrigger = true;
                    c.enabled   = true;
                }

            foreach (Rigidbody rb in myRigidbodies)
            {
                if (rb == null) continue;
                rb.isKinematic = true;
                rb.useGravity  = false;
                rb.constraints = RigidbodyConstraints.FreezeAll;
            }
        }
        else
        {
            if (bumperSensor != null) bumperSensor.enabled = true;

            foreach (Collider c in colliders)
                if (c != null && c != bumperSensor)
                {
                    c.isTrigger = false; 
                    c.enabled   = true;
                }

            foreach (Rigidbody rb in myRigidbodies)
            {
                if (rb == null) continue;
                rb.useGravity      = false;
                rb.isKinematic     = true;
                rb.constraints     = RigidbodyConstraints.FreezeAll;
            }

            EnsureSolidBlocker();
        }

        if (text != null)
        {
            text.gameObject.SetActive(true);
            text.text = answer.ToString();
        }
    }

    void EnsureSolidBlocker()
    {
        Transform existing = transform.Find("SolidBlocker");
        if (existing != null) Destroy(existing.gameObject);

        GameObject blocker = new GameObject("SolidBlocker");
        blocker.transform.SetParent(this.transform);
        blocker.transform.localPosition = Vector3.zero;
        blocker.transform.localRotation = Quaternion.identity;
        blocker.layer = LayerMask.NameToLayer("Default");

        AddBoxLayer(blocker, new Vector3(0f, 1.5f, 0f), new Vector3(6f, 5f, 2.5f));
        AddBoxLayer(blocker, new Vector3(0f, 0.1f, 0f), new Vector3(6f, 1.0f, 3.0f)); 
    }

    void AddBoxLayer(GameObject parent, Vector3 localPos, Vector3 size)
    {
        GameObject layer = new GameObject("BlockLayer");
        layer.transform.SetParent(parent.transform);
        layer.transform.localPosition = localPos;
        layer.transform.localRotation = Quaternion.identity;
        layer.layer = parent.layer;

        BoxCollider bc = layer.AddComponent<BoxCollider>();
        bc.size = size;
        bc.isTrigger = false;
        
        if (frictionlessMaterial != null) bc.material = frictionlessMaterial;

        Rigidbody rb = layer.AddComponent<IdentityRigidbodyKinematic>(); 
    }

    void MatikanSolidBlocker()
    {
        Transform blocker = transform.Find("SolidBlocker");
        if (blocker == null) return;
        foreach (Transform child in blocker)
            child.gameObject.SetActive(false);
        blocker.gameObject.SetActive(false);
    }

    // BENAR ditabrak → Tembus halus seketika + Kasih Speed Boost ke Mobil
    internal void OnTriggerEnter(Collider other)
    {
        if (triggered || !isCorrect) return;
        if (!other.CompareTag("Player")) return;

        triggered = true;

        if (text != null) text.gameObject.SetActive(false);

        // --- BAGIAN LOGIKA SPEED BOOST ---
        mobil player = other.GetComponentInParent<mobil>()
                    ?? other.GetComponent<mobil>()
                    ?? other.transform.root.GetComponentInChildren<mobil>();

        if (player != null)
        {
            player.BeriBonusKecepatan(durasiBoost); // Panggil fungsi boost di skrip mobil
        }

        // Matikan visual rintangan
        foreach (var renderer in GetComponentsInChildren<Renderer>())
        {
            renderer.enabled = false;
        }

        if (bumperSensor != null) bumperSensor.enabled = false;
        MatikanSolidBlocker();

        // Matikan rintangan salah di sebelahnya pada baris yang sama
        Transform barisParent = transform.parent;
        if (barisParent != null)
        {
            foreach (Obstacle obs in barisParent.GetComponentsInChildren<Obstacle>())
                if (obs != null && !obs.isCorrect)
                    obs.MatikanSensorBumperSecaraPaksa();
        }

        Debug.Log($"✅ [BENAR] {gameObject.name} dilewati + Speed Boost!");
        Destroy(gameObject, 0.05f); 
    }

    public void MatikanSensorBumperSecaraPaksa()
    {
        if (bumperSensor != null) bumperSensor.enabled = false;
        MatikanSolidBlocker();
        triggered = true;
    }

    internal void PemicuSensor(Collider other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;

        if (isCorrect)
        {
            OnTriggerEnter(other);
            return;
        }

        ExecuteGameOver(other.gameObject);
    }

    internal void OnCollisionEnter(Collision col)
    {
        if (triggered || isCorrect) return;
        if (!col.collider.CompareTag("Player")) return;

        ExecuteGameOver(col.gameObject);
    }

    void ExecuteGameOver(GameObject playerObj)
    {
        mobil player = playerObj.GetComponentInParent<mobil>()
                    ?? playerObj.GetComponent<mobil>()
                    ?? playerObj.transform.root.GetComponentInChildren<mobil>();

        if (player != null)
        {
            triggered = true;
            Debug.LogError($"🛑 [SALAH] {gameObject.name} Memperoleh Tabrakan — GAME OVER!");
            player.TriggerGameOver();
        }
        else
        {
            triggered = true;
            mobil darurat = FindFirstObjectByType<mobil>();
            if (darurat != null) darurat.TriggerGameOver();
        }
    }

    void EnsureColliderForwarders()
    {
        if (colliders == null) return;
        foreach (Collider c in colliders)
        {
            if (c == null || c.gameObject == gameObject || c == bumperSensor) continue;
            ObstacleColliderForwarder fwd = c.gameObject.GetComponent<ObstacleColliderForwarder>();
            if (fwd == null) fwd = c.gameObject.AddComponent<ObstacleColliderForwarder>();
            fwd.parentObstacle = this;
        }
    }
}

// --- FORWARDER & HELPER ---

public class ObstacleColliderForwarder : MonoBehaviour
{
    public Obstacle parentObstacle;
    void OnCollisionEnter(Collision col) => parentObstacle?.OnCollisionEnter(col);
}

public class ObstacleTriggerForwarder : MonoBehaviour
{
    public Obstacle parentObstacle;
    void OnTriggerEnter(Collider other) => parentObstacle?.PemicuSensor(other);
}

public class IdentityRigidbodyKinematic : Rigidbody
{
    void Awake()
    {
        this.isKinematic = true;
        this.useGravity = false;
        this.constraints = RigidbodyConstraints.FreezeAll;
    }
}