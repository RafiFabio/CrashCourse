using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; 
using TMPro; 

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    
    [HideInInspector]
    public bool isGameOver = false;

    [Header("UI Akhir Game")]
    public GameObject panelLoseUI; 
    public TextMeshProUGUI textKondisi; 

    [Header("UI Petunjuk Kontrol (Tutorial)")]
    public GameObject panelPetunjukUI; 

    private CanvasGroup panelCanvasGroup;
    private CanvasGroup petunjukCanvasGroup;
    private bool sedangMenampilkanPetunjuk = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Start()
    {
        StartCoroutine(JedaCariUI());
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(JedaCariUI());
    }

    IEnumerator JedaCariUI()
    {
        yield return null; 
        CariDanHubungkanUIOtomatis();
    }

    void Update()
    {
        // --- DETEKSI INPUT KHUSUS (A, D, SHIFT) ---
        if (sedangMenampilkanPetunjuk)
        {
            // Teks petunjuk akan otomatis hilang jika pemain mulai menekan A, D, atau Shift
            if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D) ||
                Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift))
            {
                StartCoroutine(FadeOutPetunjuk());
            }
        }
    }

    private void CariDanHubungkanUIOtomatis()
    {
        isGameOver = false;
        Time.timeScale = 1f; 
        sedangMenampilkanPetunjuk = false;

        if (SceneManager.GetActiveScene().name == "MainMenu")
        {
            Debug.Log("🏠 GameManager: Berada di MainMenu, pencarian UI dilewati.");
            panelLoseUI = null;
            textKondisi = null;
            panelCanvasGroup = null;
            panelPetunjukUI = null;
            petunjukCanvasGroup = null;
            return; 
        }

        // 1. Amankan Panel Akhir Game
        panelLoseUI = GameObject.FindWithTag("FinishUI");
        if (panelLoseUI != null)
        {
            panelCanvasGroup = panelLoseUI.GetComponent<CanvasGroup>();
            if (panelCanvasGroup == null) panelCanvasGroup = panelLoseUI.AddComponent<CanvasGroup>();

            textKondisi = panelLoseUI.GetComponentInChildren<TextMeshProUGUI>();

            Button[] semuaTombol = panelLoseUI.GetComponentsInChildren<Button>(true);
            Button btnRestart = null;
            Button btnExit = null;

            foreach (Button btn in semuaTombol)
            {
                if (btn.name == "Main Ulang" || btn.name == "Btn_Restart") btnRestart = btn;
                if (btn.name == "Exit" || btn.name == "Btn_Exit") btnExit = btn;
            }

            if (btnRestart != null)
            {
                btnRestart.onClick.RemoveAllListeners();
                btnRestart.onClick.AddListener(RestartGame);
            }

            if (btnExit != null)
            {
                btnExit.onClick.RemoveAllListeners();
                btnExit.onClick.AddListener(KembaliKeMenuUtama);
            }

            SetPanelVisibility(false);
        }

        // 2. Amankan & Munculkan Panel Petunjuk Kontrol
        panelPetunjukUI = GameObject.Find("panelPetunjukUI");
        if (panelPetunjukUI == null) panelPetunjukUI = GameObject.FindWithTag("PetunjukUI");

        if (panelPetunjukUI != null)
        {
            petunjukCanvasGroup = panelPetunjukUI.GetComponent<CanvasGroup>();
            if (petunjukCanvasGroup == null) petunjukCanvasGroup = panelPetunjukUI.AddComponent<CanvasGroup>();

            // Paksa muncul di awal game
            petunjukCanvasGroup.alpha = 1f;
            petunjukCanvasGroup.interactable = false;
            petunjukCanvasGroup.blocksRaycasts = false;
            sedangMenampilkanPetunjuk = true;
            
            Debug.Log("📖 SUKSES: Petunjuk Kontrol (A, D, Shift) ditampilkan!");
        }
    }

    // Efek menghilang halus saat tombol ditekan
    IEnumerator FadeOutPetunjuk()
    {
        sedangMenampilkanPetunjuk = false;
        if (petunjukCanvasGroup != null)
        {
            float durasi = 0.4f; // Kecepatan menghilang (0.4 detik)
            float waktuSelesai = 0f;
            while (waktuSelesai < durasi)
            {
                waktuSelesai += Time.deltaTime;
                petunjukCanvasGroup.alpha = Mathf.Lerp(1f, 0f, waktuSelesai / durasi);
                yield return null;
            }
            petunjukCanvasGroup.alpha = 0f;
        }
    }

    public void GameOverTabrakan()
    {
        if (isGameOver) return; 
        isGameOver = true;
        Time.timeScale = 1f; 

        if (textKondisi != null)
        {
            textKondisi.text = "YOU LOSE!";
            textKondisi.color = Color.red;
        }

        SetPanelVisibility(true);
    }

    public void LaporkanFinish(string tagPemenang)
    {
        if (isGameOver) return; 
        isGameOver = true;
        Time.timeScale = 1f; 

        if (textKondisi != null)
        {
            if (tagPemenang == "Player")
            {
                textKondisi.text = "YOU WIN!";
                textKondisi.color = Color.green;
            }
            else if (tagPemenang == "Enemy")
            {
                textKondisi.text = "YOU LOSE!";
                textKondisi.color = Color.red;
            }
        }

        SetPanelVisibility(true);
    }

    private void SetPanelVisibility(bool visible)
    {
        if (panelCanvasGroup != null)
        {
            panelCanvasGroup.alpha = visible ? 1f : 0f;
            panelCanvasGroup.interactable = visible;
            panelCanvasGroup.blocksRaycasts = visible;
        }
    }

    public void RestartGame()
    {
        isGameOver = false;
        Time.timeScale = 1f;
        SetPanelVisibility(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void KembaliKeMenuUtama()
    {
        isGameOver = false;
        Time.timeScale = 1f;
        SetPanelVisibility(false);
        SceneManager.LoadScene("MainMenu");
    }
}