using UnityEngine;
using UnityEngine.SceneManagement;
public class WinandRestart : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject player;
    public GameObject winUI;

    public float shakeDistance = 2f;
    public float dangerDistance = 1f;
    public float finishDistance = 1f;

    void Start()
    {
        if (winUI != null)
            winUI.SetActive(false);
    }

    void Update()
    {
        if (player == null) return;

        CheckNoGoZones();
        CheckFinishZone();
    }

    void CheckNoGoZones()
    {
        GameObject[] zones = GameObject.FindGameObjectsWithTag("NoZone");

        for (int i = 0; i < zones.Length; i++)
        {
            GameObject zone = zones[i];

            float dx = player.transform.position.x - zone.transform.position.x;
            float dy = player.transform.position.y - zone.transform.position.y;

            // Manual distance calculation
            float distance = (float)System.Math.Sqrt(dx * dx + dy * dy);

            SpriteRenderer sr = zone.GetComponent<SpriteRenderer>();

            if (distance < shakeDistance)
            {
                if (sr != null)
                    sr.color = Color.red;

                float offsetX = Random.Range(-0.05f, 0.05f);
                float offsetY = Random.Range(-0.05f, 0.05f);

                zone.transform.position = new UnityEngine.Vector3(
                    zone.transform.position.x + offsetX,
                    zone.transform.position.y + offsetY,
                    zone.transform.position.z
                );
            }
            else
            {
                if (sr != null)
                    sr.color = Color.white;
            }

            if (distance < dangerDistance)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
    }

    void CheckFinishZone()
    {
        GameObject finish = GameObject.FindGameObjectWithTag("Finish");
        if (finish == null) return;

        float dx = player.transform.position.x - finish.transform.position.x;
        float dy = player.transform.position.y - finish.transform.position.y;
        float distance = (float)System.Math.Sqrt(dx * dx + dy * dy);

        if (distance < finishDistance)
        {
            if (winUI != null)
            {
                winUI.SetActive(true);
                player.GetComponent<PlayerMovement>().enabled = false;
                enabled = false;
            }
        }
    }
}
