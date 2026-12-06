using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScene : MonoBehaviour
{
    public AudioClip winSound;
    public GameObject winText;

    private void OnTriggerEnter(Collider other)
    {
        StartCoroutine(WaitForSec());
        AudioSource.PlayClipAtPoint(winSound, transform.position);
        winText.SetActive(true);
    }

    private IEnumerator WaitForSec()
    {
        yield return new WaitForSeconds(2);
        SceneManager.LoadScene(1);
    }
}
