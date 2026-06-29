using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Skor_Kod : MonoBehaviour
{
    public TextMeshProUGUI sureGostergesi;
    public TextMeshProUGUI sayacGostergesi;

    public static int bulunan;

    int level1 = 9;
    int level2 = 11;
    int level3 = 11;
    int level4 = 10;
    int level5 = 6;

    void Update()
    {
        sureGostergesi.text = Convert.ToInt32(Time.timeSinceLevelLoad).ToString();

        // --- SEVÝYE GEÇÝÞ KONTROLLERÝ ---
        if (SceneManager.GetActiveScene().name == "Level1" && bulunan == level1)
        {
            print("Level1 " + sureGostergesi.text + " Sürede Geçildi");
            bulunan = 0;
            SceneManager.LoadScene("Level2");
        }
        else if (SceneManager.GetActiveScene().name == "Level2" && bulunan == level2)
        {
            print("Level2 " + sureGostergesi.text + " Sürede Geçildi");
            bulunan = 0;
            SceneManager.LoadScene("Level3"); // EKLENDÝ
        }
        else if (SceneManager.GetActiveScene().name == "Level3" && bulunan == level3)
        {
            print("Level3 " + sureGostergesi.text + " Sürede Geçildi");
            bulunan = 0;
            SceneManager.LoadScene("Level4"); // EKLENDÝ
        }
        else if (SceneManager.GetActiveScene().name == "Level4" && bulunan == level4)
        {
            print("Level4 " + sureGostergesi.text + " Sürede Geçildi");
            bulunan = 0;
            SceneManager.LoadScene("Level5"); // EKLENDÝ
        }
        else if (SceneManager.GetActiveScene().name == "Level5" && bulunan == level5)
        {
            print("Level5 " + sureGostergesi.text + " Sürede Geçildi - OYUN BÝTTÝ");
            bulunan = 0;
            SceneManager.LoadScene("Anamenu"); // Son seviye bitince ana menüye döner
        }

        // --- ARAYÜZ (UI) GÖSTERGELERÝ ---
        string aktifSahne = SceneManager.GetActiveScene().name;
        if (aktifSahne == "Level1") sayacGostergesi.text = bulunan.ToString() + "/" + level1;
        else if (aktifSahne == "Level2") sayacGostergesi.text = bulunan.ToString() + "/" + level2;
        else if (aktifSahne == "Level3") sayacGostergesi.text = bulunan.ToString() + "/" + level3;
        else if (aktifSahne == "Level4") sayacGostergesi.text = bulunan.ToString() + "/" + level4;
        else if (aktifSahne == "Level5") sayacGostergesi.text = bulunan.ToString() + "/" + level5;
    }
}