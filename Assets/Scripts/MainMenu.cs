using UnityEngine;
using UnityEngine.SceneManagement; // Wajib diimpor untuk berpindah scene game

public class MainMenu : MonoBehaviour
{
    private void Start()
    {
        // --- LOGIKA MENYALAKAN/MEMATIKAN AUDIO DI AWAL MENURUT SETTING ---
        // Mengambil komponen AudioSource (BGM Menu) yang menempel di objek ini
        AudioSource bgmMenu = GetComponent<AudioSource>();

        if (bgmMenu != null)
        {
            // Ambil status BGM dari PlayerPrefs (1 = ON, 0 = OFF)
            if (PlayerPrefs.GetInt("BGM_Status", 1) == 0)
            {
                bgmMenu.mute = true; // Bisukan lagu jika diatur OFF
            }
            else
            {
                bgmMenu.mute = false; // Aktifkan suara jika ON
                if (!bgmMenu.isPlaying) bgmMenu.Play(); // Jalankan jika belum berputar
            }
        }
    }

    // --- FUNGSI UNTUK TOMBOL PLAY GAME ---
    public void PlayGame()
    {
        // Memastikan waktu game berjalan normal (1) sebelum masuk track balapan
        Time.timeScale = 1f; 

        // Memuat scene balapan kamu. Pastikan namanya sama persis dengan yang ada di folder Project!
        SceneManager.LoadScene("PlayGames"); 
    }

    // --- FUNGSI BARU: UNTUK TOMBOL MAIN ULANG / RESTART ---
    public void MainUlang()
    {
        // PENTING: Cairkan waktu game yang sempat membeku (0f) akibat Game Over agar mobil bisa bergerak lagi!
        Time.timeScale = 1f;

        // Memuat ulang scene yang sedang aktif saat ini secara dinamis dan aman
        string namaSceneAktif = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(namaSceneAktif);
    }

    // --- FUNGSI BARU: UNTUK TOMBOL EXIT / KEMBALI KE MAIN MENU ---
    public void KembaliKeMenuUtama()
    {
        // Pastikan waktu dicairkan kembali normal agar animasi/tombol di MainMenu tidak ikut macet
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    // --- FUNGSI UNTUK TOMBOL SETTING (PINDAH SCENE) ---
    public void BukaSetting()
    {
        Time.timeScale = 1f;

        // Memuat scene khusus setting yang berisi SettingManager dan Toggle kamu
        // Nama disesuaikan persis dengan yang ada di Build Settings
        SceneManager.LoadScene("SettingMenu"); 
    }

    // --- FUNGSI UNTUK TOMBOL EXIT ---
    public void QuitGame()
    {
        Debug.Log("🚪 Game Berhasil Keluar! (Fungsi ini aktif penuh saat game sudah di-build ke .exe)");
        Application.Quit(); // Menutup aplikasi game keseluruhan
    }
}