/// JointStateDisplay - Daniya Syed (Subsystem 3: VR/XR GUI)
/// Reads live joint angles from ROSHandler and updates TextMeshPro fields in the HUD.
/// Works with or without ROS — shows 0° when disconnected.
using UnityEngine;
using TMPro;

public class JointStateDisplay : MonoBehaviour
{
    [Header("Joint Angle Text Fields")]
    public TextMeshProUGUI[] jointTexts = new TextMeshProUGUI[6];

    [Header("Debug")]
    public bool useFakeData = true; // disable when ROS is running

    private static readonly string[] JointNames = { "J1", "J2", "J3", "J4", "J5", "J6" };
    private float _timer;

    void Update()
    {
        if (useFakeData)
        {
            // Animate fake joint angles so you can see them changing
            _timer += Time.deltaTime;
            for (int i = 0; i < 6 && i < jointTexts.Length; i++)
            {
                if (jointTexts[i] == null) continue;
                float deg = Mathf.Sin(_timer + i) * 90f;
                jointTexts[i].text = $"{JointNames[i]}: {Mathf.Round(deg)}°";
            }
            return;
        }

        if (ROSHandler.Instance == null) return;
        float[] angles = ROSHandler.Instance.GetUR3eJointPositions();
        for (int i = 0; i < 6 && i < jointTexts.Length; i++)
        {
            if (jointTexts[i] == null) continue;
            float deg = angles[i] * Mathf.Rad2Deg;
            jointTexts[i].text = $"{JointNames[i]}: {Mathf.Round(deg)}°";
        }
    }
}