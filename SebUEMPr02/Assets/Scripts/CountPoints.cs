using TMPro;
using UnityEngine;

public class CountPoints : MonoBehaviour
{
    public AudioClip coinSound;
    public int point = 0;
    GameObject pointText;
    void Start()
    {
        pointText = GameObject.FindWithTag("textPoints");
    }

    
    void Update()
    {
        pointText.GetComponent<TMP_Text>().text = "Monedas: " + point;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Points")
        {
            Destroy(other.gameObject);
            AudioSource.PlayClipAtPoint(coinSound, transform.position);
            point++;
        }
    }
}
