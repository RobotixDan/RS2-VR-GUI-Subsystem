/// StatusBarController - Daniya Syed (Subsystem 3: VR/XR GUI)
/// Displays persistent status bar at top of HUD showing ROS connection, FPS, control mode, session, e-stop state.
/// Always visible regardless of panel expanded/minimised state.
using UnityEngine;
using TMPro;

public class StatusBarController : MonoBehaviour
{
    [Header("Status Bar Text Fields")]
    public TextMeshProUGUI rosStatusText;
    public TextMeshProUGUI fpsText;
    public TextMeshProUGUI modeText;
    public TextMeshProUGUI sessionText;
    public TextMeshProUGUI eStopText;

    [Header("Colors")]
    public Color connectedColor = Color.green;
    public Color disconnectedColor = Color.red;
    public Color eStopActiveColor = Color.red;
    public Color eStopReadyColor = Color.green;

    private float _deltaTime;
    private bool _eStopActive;
    private string _currentMode = "None";

    void Start()
    {
        if (ROSHandler.Instance != null)
            ROSHandler.Instance.OnConnectionStatusChanged += OnConnectionChanged;

        UpdateRosStatus(false);
        UpdateEStop(false);
        UpdateMode("None");
        UpdateSession("Teleoperation");
    }

    void OnDestroy()
    {
        if (ROSHandler.Instance != null)
            ROSHandler.Instance.OnConnectionStatusChanged -= OnConnectionChanged;
    }

    void Update()
    {
        // FPS calculation
        _deltaTime += (Time.unscaledDeltaTime - _deltaTime) * 0.1f;
        float fps = 1.0f / _deltaTime;
        if (fpsText != null)
            fpsText.text = $"FPS: {Mathf.Round(fps)}";
    }

    void OnConnectionChanged(bool connected)
    {
        UpdateRosStatus(connected);
    }

    // Public so VRGuiController can call it directly for keyboard mock toggle
    public void UpdateRosStatus(bool connected)
    {
        if (rosStatusText == null) return;
        rosStatusText.text = connected ? "● ROS: Connected" : "● ROS: Disconnected";
        rosStatusText.color = connected ? connectedColor : disconnectedColor;
    }

    public void UpdateMode(string mode)
    {
        _currentMode = mode;
        if (modeText != null)
            modeText.text = $"Mode: {mode}";
    }

    public void UpdateSession(string session)
    {
        if (sessionText != null)
            sessionText.text = $"Session: {session}";
    }

    public void UpdateEStop(bool active)
    {
        _eStopActive = active;
        if (eStopText == null) return;
        eStopText.text = active ? "E-Stop: ACTIVE" : "E-Stop: Ready";
        eStopText.color = active ? eStopActiveColor : eStopReadyColor;
    }
}