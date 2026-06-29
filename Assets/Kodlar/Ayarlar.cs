using UnityEngine;
using UnityEngine.UI;

public class Ayarlar : MonoBehaviour
{

    public Toggle tg;
    private void Start()
    {
        if (PlayerPrefs.GetString("Tik Þuan Ýþaretlimi?") == "Evet")
        {
            tg.isOn = true;


        }
        if (PlayerPrefs.GetString("Tik Þuan Ýþaretlimi?") == "Hayýr")
        {
            tg.isOn = false;


        }


    }

    public void toogledegisti()
    {
        if (tg.isOn == true)
        {
            GameObject.Find("muzikcalar").GetComponent<AudioSource>().mute = false;
            PlayerPrefs.SetString("Tik Þuan Ýþaretlimi?","Evet");
        }
        else
        {
            GameObject.Find("muzikcalar").GetComponent<AudioSource>().mute = true;
            PlayerPrefs.SetString("Tik Þuan Ýþaretlimi?", "Hayýr");
        }

       

    }

}
