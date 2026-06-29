using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu_Kod : MonoBehaviour
{
    // Direkt olarak oyunu 1. seviyeden baþlatýr
    public void OyunuBaslat()
    {
        SceneManager.LoadScene("Level1");
    }

    // "Seviyeler" butonuna basýnca seviye seçme paneline/sahnesine geçer
    public void SeviyelerEkraninaGec()
    {
        SceneManager.LoadScene("Seviyeler"); // Sahne adýnýz "Seviyeler" olmalý
    }

    // Seviye butonlarýna (1, 2, 3, 4, 5) atayacaðýmýz esnek fonksiyon
    // Unity Inspector'da butonun Event'ine bu fonksiyonu seçip içine "Level1", "Level2" yazacaksýnýz.
    public void SeviyeAc(string sahneAdi)
    {
        SceneManager.LoadScene(sahneAdi);
    }

    public void AnamenuyeDon()
    {
        SceneManager.LoadScene("Anamenu");
    }

    public void AyarlaraGec()
    {
        SceneManager.LoadScene("Ayarlar");
    }
}