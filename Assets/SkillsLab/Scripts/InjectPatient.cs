using UnityEngine;

public class InjectPatient : MonoBehaviour
{
    [Header("Injection Settings")]
    public string injectionZoneTag = "InjectionZone";
    public float injectionRange = 1.5f;

    [Header("Status")]
    public bool syringeFilled = true;

    private GameObject nearestZone;
    private bool playerNearZone = false;

    void Update()
    {
        // Check if player is near an injection zone
        CheckNearbyZones();

        // Press I to inject
        if (Input.GetKeyDown(KeyCode.I))
        {
            if (syringeFilled && playerNearZone)
            {
                Inject();
            }
            else if (!syringeFilled)
            {
                Debug.Log("Syringe is empty! Fill it first.");
            }
            else if (!playerNearZone)
            {
                Debug.Log("Move closer to an injection zone!");
            }
        }
    }

    void CheckNearbyZones()
    {
        GameObject[] zones = GameObject.FindGameObjectsWithTag(injectionZoneTag);
        playerNearZone = false;
        nearestZone = null;

        foreach (GameObject zone in zones)
        {
            float distance = Vector3.Distance(
                transform.position,
                zone.transform.position
            );

            if (distance <= injectionRange)
            {
                playerNearZone = true;
                nearestZone = zone;
                Debug.Log("Near injection zone: " + zone.name);
                break;
            }
        }
    }

    void Inject()
    {
        Debug.Log("Injected successfully at: " + nearestZone.name);
        syringeFilled = false;

        // Turn zone green to show injection done
        Renderer r = nearestZone.GetComponent<Renderer>();
        if (r != null)
        {
            r.material.color = Color.green;
        }

        Debug.Log("Injection Complete! 10ml administered.");
    }

    // Call this from PullSyringe script when syringe is filled
    public void RefillSyringe()
    {
        syringeFilled = true;
        Debug.Log("Syringe refilled and ready.");
    }

    // Show hint on screen
    void OnGUI()
    {
        if (playerNearZone && syringeFilled)
        {
            GUI.color = Color.green;
            GUI.Label(new Rect(Screen.width / 2 - 100,
                Screen.height - 100, 300, 40),
                "Press [I] to Inject Patient");
        }
        else if (playerNearZone && !syringeFilled)
        {
            GUI.color = Color.red;
            GUI.Label(new Rect(Screen.width / 2 - 100,
                Screen.height - 100, 300, 40),
                "Syringe Empty! Fill it first.");
        }
    }
}
