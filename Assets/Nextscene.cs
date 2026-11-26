using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;
using System.Collections;

public class Nextscene : MonoBehaviour
{
    public ARSession arSession;

    // pindah scene biasa
    public void pindahScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    // keluar aplikasi
    public void Keluar()
    {
        Application.Quit();
    }

    IEnumerator ResetARandLoad(string sceneName)
    {
        // reset AR Session
        if (arSession != null)
        {
            arSession.Reset();
        }

        // hapus Arrow jika ada
        GameObject arrow = GameObject.Find("ARROW");

        if (arrow != null)
        {
            Destroy(arrow);
        }

        GameObject nav = GameObject.Find("Navigation");

        if (nav != null)
        {
            Destroy(nav);
        }

        // reset timescale
        Time.timeScale = 1f;

        // bersihkan memori
        Resources.UnloadUnusedAssets();
        System.GC.Collect();

        // tunggu reset selesai
        yield return new WaitForSeconds(0.5f);

        // pindah scene
        SceneManager.LoadScene(sceneName);
    }

    public void ARmenu(string sceneName)
    {
        StartCoroutine(ResetARandLoad(sceneName));
    }
}