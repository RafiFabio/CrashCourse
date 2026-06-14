using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SettingsMenu : MonoBehaviour
{
    [Header("Komponen UI Toggle")]
    [SerializeField] private Toggle toggleBGM;
    [SerializeField] private Toggle toggleSFX;

    private AudioSource bgmMenuLokal;

    void Start()
    {
        // Cari apakah ada AudioSource yang sedang menyala di scene Setting ini
        bgmMenuLokal = FindObjectOfType<AudioSource>();

        // 1. Membaca status audio yang tersimpan sebelumnya (1 = ON, 0 = OFF)
        if (toggleBGM != null)
            toggleBGM.isOn = PlayerPrefs.GetInt("BGM_Status", 1) == 1;

        if (toggleSFX != null)
            toggleSFX.isOn = PlayerPrefs.GetInt("SFX_Status", 1) == 1;

        // Apply status awal saat scene dibuka
        SuaikanAudioInstan();

        // 2. Daftarkan fungsi pendengar DYNAMIC
        if (toggleBGM != null) toggleBGM.onValueChanged.AddListener(SetBGM);
        if (toggleSFX != null) toggleSFX.onValueChanged.AddListener(SetSFX);
    }

    // --- FUNGSI UNTUK MENGATUR ON/OFF BGM SECARA REALTIE ---
    public void SetBGM(bool statusAktif)
    {
        if (statusAktif)
        {
            PlayerPrefs.SetInt("BGM_Status", 1);
            if (bgmMenuLokal != null) bgmMenuLokal.mute = false;
            Debug.Log("🎵 BGM Aktif");
        }
        else
        {
            PlayerPrefs.SetInt("BGM_Status", 0);
            if (bgmMenuLokal != null) bgmMenuLokal.mute = true;
            Debug.Log("🔇 BGM Mati");
        }
        PlayerPrefs.Save();
    }

    // --- FUNGSI UNTUK MENGATUR ON/OFF SUARA MOBIL ---
    public void SetSFX(bool statusAktif)
    {
        if (statusAktif)
        {
            PlayerPrefs.SetInt("SFX_Status", 1);
            Debug.Log("🏎️ SFX Mobil Aktif");
        }
        else
        {
            PlayerPrefs.SetInt("SFX_Status", 0);
            Debug.Log("🏎️ SFX Mobil Mati");
        }
        PlayerPrefs.Save();
    }

    // Fungsi tambahan agar saat masuk scene, suara langsung menyesuaikan status toggle
    private void SuaikanAudioInstan()
    {
        if (bgmMenuLokal != null)
        {
            bgmMenuLokal.mute = PlayerPrefs.GetInt("BGM_Status", 1) == 0;
        }
    }

    // --- FUNGSI UNTUK TOMBOL BACK ---
    public void KembaliKeMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}