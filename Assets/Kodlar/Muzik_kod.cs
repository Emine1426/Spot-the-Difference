using UnityEngine;

public class Muzik_kod : MonoBehaviour
{
    public static int mzksayisi;
    private void Awake()
    {
        if (mzksayisi > 0)
        {
            Destroy(gameObject);
        }
        mzksayisi++;

        DontDestroyOnLoad(this.gameObject);

        if (PlayerPrefs.GetString("Tik Þuan Ýþaretlimi?") == "Evet")
        {
            GetComponent<AudioSource>().mute = false;
        }
        if (PlayerPrefs.GetString("Tik Þuan Ýþaretlimi?") == "Hayýr")
        {
            GetComponent<AudioSource>().mute = true;
        }

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
