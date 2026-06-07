/// SlidersJointControl - (Subsystem 3: VR/XR GUI)
/// Controls UR3e arm joints via sliders in the VR GUI.
/// Directly drives ArticulationBody targets — no ROS dependency.
using UnityEngine;
using UnityEngine.UI;

public class SlidersJointControl : MonoBehaviour
{
    [Header("UI References")]
    public Slider[] jointSliders = new Slider[6];
    public Button publishButton;

    [Header("Robot Reference")]
    public Transform robotRoot;

    private const int JointCount = 6;
    private ArticulationBody[] _armJoints = new ArticulationBody[JointCount];
    private float[] desiredJointAnglesDeg = new float[JointCount];
    private bool initialized = false;

    private readonly string[] jointNames = {
        "shoulder_link",
        "upper_arm_link",
        "forearm_link",
        "wrist_1_link",
        "wrist_2_link",
        "wrist_3_link"
    };

    void Start()
    {
        if (initialized) return;

        // Auto-find arm joints by name
        for (int i = 0; i < 6; i++)
        {
            Transform found = FindChildByName(robotRoot, jointNames[i]);
            if (found != null)
            {
                _armJoints[i] = found.GetComponent<ArticulationBody>();
                Debug.Log($"Found joint {jointNames[i]}: {(_armJoints[i] != null ? "OK" : "No ArticulationBody")}");
            }
            else
            {
                Debug.LogWarning($"Could not find joint: {jointNames[i]}");
            }
        }

        // Setup sliders and capture desired angles from UI
        for (int i = 0; i < JointCount; i++)
        {
            if (jointSliders[i] != null)
            {
                desiredJointAnglesDeg[i] = jointSliders[i].value;
                jointSliders[i].onValueChanged.RemoveAllListeners();
                int index = i;
                jointSliders[i].onValueChanged.AddListener((value) => OnSliderChanged(index, value));
                Debug.Log($"Slider {i} initialized");
            }
            else
            {
                Debug.LogWarning($"Slider {i} is NULL!");
            }
        }

        if (publishButton != null)
            publishButton.onClick.AddListener(PublishJointPositions);

        initialized = true;
        Debug.Log("SlidersJointControl initialized - direct ArticulationBody control");
    }

    void OnSliderChanged(int jointIndex, float value)
    {
        desiredJointAnglesDeg[jointIndex] = value;

        if (_armJoints[jointIndex] != null)
        {
            var drive = _armJoints[jointIndex].xDrive;
            drive.target = value;
            _armJoints[jointIndex].xDrive = drive;
            Debug.Log($"Joint {jointIndex} ({jointNames[jointIndex]}) set to {value} degrees");
        }
    }

    public void PublishJointPositions()
    {
        Debug.Log($"Published joint jog velocities");
    }

    private Transform FindChildByName(Transform parent, string name)
    {
        if (parent == null) return null;
        if (parent.name == name) return parent;
        foreach (Transform child in parent)
        {
            Transform result = FindChildByName(child, name);
            if (result != null) return result;
        }
        return null;
    }
}