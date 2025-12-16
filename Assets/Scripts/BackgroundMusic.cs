using UnityEngine;

public class BackgroundMusic : MonoBehaviour
{
    // Variabel statis untuk menyimpan instance dari class ini
    private static BackgroundMusic instance;

    void Awake()
    {
        // Cek apakah sudah ada instance musik yang berjalan?
        if (instance == null)
        {
            // Jika belum ada, set instance ini sebagai yang utama
            instance = this;
            
            // JANGAN hancurkan object ini saat load scene baru
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // Jika SUDAH ada instance lain (misal saat kembali ke menu),
            // hancurkan object duplikat ini agar musik tidak bertumpuk
            Destroy(gameObject);
        }
    }
}