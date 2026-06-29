using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class Button_Kod : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public void gorunurYap()
    {
        GetComponent<Image>().enabled = true;
        Skor_Kod.bulunan++;
        GetComponent<Button>().enabled = false;
    }
    void Start()
    {
        GetComponent<Image>().enabled = false;
       
    }

    // Update is called once per frame
    void Update()
    {

    }
}
