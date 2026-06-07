/// VRGuiController - Daniya Syed (Subsystem 3: VR/XR GUI)
/// Controls the VR GUI panels for the UR3 robot interface.
/// Panel 1 (HUD): E-stop, reset, connection status, IK/FK mode selection, HUD toggle.
/// Panel 2 (World): Joint sliders and camera feed placeholder.
/// Keyboard shortcuts: 2=Direct Control, 3=Slider Control, 4=E-Stop, 5=Connection Toggle, 6=Reset, M=HUD Toggle.
/// Hooks into ROSHandler for live connection status and EndEffectorTracker for IK control.
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;

public class VRGuiController : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI connectionStatusText;
    public Button emergencyStopButton;
    public Button resetStopButton;

    [Header("Control Mode")]
    public Button directControlButton;
    public Button sliderControlButton;
    public TextMeshProUGUI modeStatusText;
    public TextMeshProUGUI messageDisplayText;
    public Color activeColor = Color.green;
    public Color inactiveColor = Color.grey;

    [Header("Joint Sliders")]
    public Slider[] jointSliders;

    [Header("Joint Control Panel")]
    public GameObject jointControlPanel;

    [Header("HUD Toggle")]
    public GameObject expandedContent;
    public GameObject minimisedBar;
    public Button expandButton;
    public InputActionReference hudToggleButton;

    [Header("IK Reference")]
    public EndEffectorTracker endEffectorTracker;
    public UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable trackingPuckGrab;

    [Header("Robot Publisher")]
    public UR3SourceDestinationPublisher robotPublisher;

    [Header("Joint Control")]
    public SlidersJointControl slidersJointControl;

    [Header("Status Bar")]
    public StatusBarController statusBar;

    [Header("Training Mode")]
    public Button trainingModeButton;
    public TextMeshProUGUI trainingModeHintText;

    [Header("Alert Banner")]
    public AlertBannerController alertBanner;

    [Header("Gripper")]
    public Button gripperButton;
    public JointStateMirror jointStateMirror;
    private bool _gripperOpen = true;

    [Header("Motion Path")]
    public MotionPathVisualiser motionPathVisualiser;

    [Header("Camera Feed 2")]
    public GameObject cameraFeed2Canvas;
    public Button cameraFeed2Button;
    private bool _cameraFeed2Visible = false;

    private bool emergencyStopped = false;
    private bool isConnected = false;
    private bool isExpanded = false;
    private bool _trainingMode = false;
    private bool _directControlActive = false;

    void Start()
    {
        if (emergencyStopButton != null)
            emergencyStopButton.onClick.AddListener(OnEmergencyStop);

        if (resetStopButton != null)
        {
            resetStopButton.onClick.AddListener(OnResetStop);
            resetStopButton.gameObject.SetActive(false);
        }

        if (directControlButton != null)
            directControlButton.onClick.AddListener(OnDirectControlPressed);

        if (sliderControlButton != null)
            sliderControlButton.onClick.AddListener(OnSliderControlPressed);

        if (expandButton != null)
            expandButton.onClick.AddListener(TogglePanel);

        if (trainingModeButton != null)
            trainingModeButton.onClick.AddListener(OnTrainingModeToggle);

        if (gripperButton != null)
            gripperButton.onClick.AddListener(OnGripperToggle);

        if (cameraFeed2Button != null)
            cameraFeed2Button.onClick.AddListener(OnCameraFeed2Toggle);

        if (cameraFeed2Canvas != null)
            cameraFeed2Canvas.SetActive(false);

        if (trackingPuckGrab != null)
            trackingPuckGrab.enabled = false;

        if (ROSHandler.Instance != null)
            ROSHandler.Instance.OnConnectionStatusChanged += UpdateStatus;

        if (hudToggleButton != null)
            hudToggleButton.action.Enable();

        WireSliders();
        SetSlidersInteractable(false);

        if (jointControlPanel != null)
            jointControlPanel.SetActive(false);

        UpdateStatus(false);
        ResetModeButtons();
        SetPanelState(false);
    }

    void OnDestroy()
    {
        if (ROSHandler.Instance != null)
            ROSHandler.Instance.OnConnectionStatusChanged -= UpdateStatus;

        if (hudToggleButton != null)
            hudToggleButton.action.Disable();
    }

    void WireSliders()
    {
        if (jointSliders == null || robotPublisher == null) return;

        for (int i = 0; i < jointSliders.Length; i++)
        {
            if (jointSliders[i] == null) continue;
            int jointIndex = i;
            jointSliders[i].onValueChanged.RemoveAllListeners();
            jointSliders[i].onValueChanged.AddListener((value) =>
            {
                robotPublisher.SetJointAngleLocally(jointIndex, value);
            });
        }
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.digit2Key.wasPressedThisFrame) OnDirectControlPressed();
        if (Keyboard.current.digit3Key.wasPressedThisFrame) OnSliderControlPressed();
        if (Keyboard.current.digit4Key.wasPressedThisFrame) OnEmergencyStop();
        if (Keyboard.current.digit5Key.wasPressedThisFrame && !emergencyStopped)
        {
            isConnected = !isConnected;
            UpdateStatus(isConnected);
        }
        if (Keyboard.current.digit6Key.wasPressedThisFrame && emergencyStopped) OnResetStop();
        if (Keyboard.current.mKey.wasPressedThisFrame) TogglePanel();
        if (hudToggleButton != null && hudToggleButton.action.WasPressedThisFrame()) TogglePanel();
    }

    public void TogglePanel()
    {
        isExpanded = !isExpanded;
        SetPanelState(isExpanded);
    }

    void SetPanelState(bool expanded)
    {
        if (expandedContent != null)
            expandedContent.SetActive(expanded);

        if (minimisedBar != null)
            minimisedBar.SetActive(true);

        if (expandButton != null)
        {
            TextMeshProUGUI btnText = expandButton.GetComponentInChildren<TextMeshProUGUI>();
            if (btnText != null)
                btnText.text = expanded ? "▲" : "▼";
        }
    }

    void SetSlidersInteractable(bool interactable)
    {
        if (jointSliders == null) return;
        foreach (var s in jointSliders)
            if (s != null) s.interactable = interactable;
    }

    public void OnDirectControlPressed()
    {
        _directControlActive = true;
        directControlButton.GetComponent<Image>().color = activeColor;
        sliderControlButton.GetComponent<Image>().color = inactiveColor;

        if (modeStatusText != null)
            modeStatusText.text = "Mode: Direct Control";

        if (messageDisplayText != null)
            messageDisplayText.text = "Move the puck at the end of the robot to guide it to your target position.";

        if (endEffectorTracker != null)
            endEffectorTracker.trackingEnabled = true;

        if (trackingPuckGrab != null)
            trackingPuckGrab.enabled = true;

        SetSlidersInteractable(false);

        if (jointControlPanel != null)
            jointControlPanel.SetActive(false);

        if (ROSHandler.Instance != null)
            ROSHandler.Instance.StartServo();

        statusBar?.UpdateMode("Direct (IK)");
        HapticFeedbackController.Instance?.OnModeSelected();
        motionPathVisualiser?.SetActive(true);

        Debug.Log("Direct Control (IK) selected — puck enabled, sliders locked");
    }

    public void OnSliderControlPressed()
    {
        _directControlActive = false;
        sliderControlButton.GetComponent<Image>().color = activeColor;
        directControlButton.GetComponent<Image>().color = inactiveColor;

        if (modeStatusText != null)
            modeStatusText.text = "Mode: Slider Control";

        if (messageDisplayText != null)
            messageDisplayText.text = "Use the joint sliders to control each joint individually.";

        if (endEffectorTracker != null)
            endEffectorTracker.trackingEnabled = false;

        if (trackingPuckGrab != null)
            trackingPuckGrab.enabled = false;

        SetSlidersInteractable(true);

        if (jointControlPanel != null)
            jointControlPanel.SetActive(true);

        if (ROSHandler.Instance != null)
        {
            ROSHandler.Instance.StopMotion();
            ROSHandler.Instance.PauseServo();
        }

        statusBar?.UpdateMode("Slider (FK)");
        HapticFeedbackController.Instance?.OnModeSelected();
        motionPathVisualiser?.SetActive(false);

        Debug.Log("Slider Control (FK) selected — sliders enabled, puck locked");
    }

    void ResetModeButtons()
    {
        _directControlActive = false;
        if (directControlButton != null)
            directControlButton.GetComponent<Image>().color = inactiveColor;
        if (sliderControlButton != null)
            sliderControlButton.GetComponent<Image>().color = inactiveColor;

        if (modeStatusText != null)
            modeStatusText.text = "Select a control mode to begin.";

        if (messageDisplayText != null)
            messageDisplayText.text = "";
    }

    public void UpdateStatus(bool connected)
    {
        isConnected = connected;
        if (connectionStatusText == null) return;
        connectionStatusText.text = connected ? "Status: Connected" : "Status: Disconnected";
        connectionStatusText.color = connected ? Color.green : Color.red;
        statusBar?.UpdateRosStatus(connected);
    }

    public void OnEmergencyStop()
    {
        emergencyStopped = true;

        if (endEffectorTracker != null)
            endEffectorTracker.trackingEnabled = false;

        if (trackingPuckGrab != null)
            trackingPuckGrab.enabled = false;

        SetSlidersInteractable(false);

        if (jointControlPanel != null)
            jointControlPanel.SetActive(false);

        if (ROSHandler.Instance != null)
        {
            ROSHandler.Instance.StopMotion();
            ROSHandler.Instance.PauseServo();
        }

        if (connectionStatusText != null)
        {
            connectionStatusText.text = "EMERGENCY STOP ACTIVATED";
            connectionStatusText.color = Color.yellow;
        }

        if (emergencyStopButton != null)
            emergencyStopButton.gameObject.SetActive(false);
        if (resetStopButton != null)
            resetStopButton.gameObject.SetActive(true);

        if (messageDisplayText != null)
            messageDisplayText.text = "WARNING: Emergency stop activated! Robot disabled.";

        statusBar?.UpdateEStop(true);
        alertBanner?.SetEStop(true);
        HapticFeedbackController.Instance?.OnEStop();
        motionPathVisualiser?.SetActive(false);

        Debug.Log("EMERGENCY STOP TRIGGERED - Robot disabled");
    }

    public void OnResetStop()
    {
        emergencyStopped = false;

        UpdateStatus(isConnected);

        if (emergencyStopButton != null)
            emergencyStopButton.gameObject.SetActive(true);
        if (resetStopButton != null)
            resetStopButton.gameObject.SetActive(false);

        ResetModeButtons();
        SetSlidersInteractable(false);

        if (jointControlPanel != null)
            jointControlPanel.SetActive(false);

        if (trackingPuckGrab != null)
            trackingPuckGrab.enabled = false;

        statusBar?.UpdateEStop(false);
        statusBar?.UpdateMode("None");
        alertBanner?.SetEStop(false);
        HapticFeedbackController.Instance?.OnReset();
        motionPathVisualiser?.SetActive(false);

        Debug.Log("Emergency stop reset - Robot re-enabled, awaiting mode selection");
    }

    public void OnTrainingModeToggle()
    {
        _trainingMode = !_trainingMode;

        TextMeshProUGUI btnText = trainingModeButton.GetComponentInChildren<TextMeshProUGUI>();
        if (btnText != null)
            btnText.text = _trainingMode ? "Training Mode: ON" : "Training Mode: OFF";

        ColorBlock colors = trainingModeButton.colors;
        colors.normalColor = _trainingMode ?
            new Color32(0, 1, 255, 255) :
            new Color32(115, 254, 150, 255);
        trainingModeButton.colors = colors;

        if (trainingModeHintText != null)
        {
            trainingModeHintText.text = _trainingMode ?
                "Training simulation active" :
                "Press to enter training simulation";
            trainingModeHintText.color = _trainingMode ? Color.green : Color.grey;
        }

        statusBar?.UpdateSession(_trainingMode ? "Training" : "Teleoperation");
        UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);

        Debug.Log($"Training mode: {(_trainingMode ? "ON" : "OFF")}");
    }

    public void OnGripperToggle()
    {
        _gripperOpen = !_gripperOpen;

        TextMeshProUGUI btnText = gripperButton.GetComponentInChildren<TextMeshProUGUI>();
        if (btnText != null)
            btnText.text = _gripperOpen ? "OPEN" : "CLOSED";

        ColorBlock colors = gripperButton.colors;
        colors.normalColor = _gripperOpen ?
            new Color32(115, 254, 150, 255) :
            new Color32(255, 100, 100, 255);
        gripperButton.colors = colors;

        UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);

        if (jointStateMirror != null)
            jointStateMirror.openAmount = _gripperOpen ? 0.11f : 0f;

        // TODO: wire to Ace's gripper control when ready
        // ROSHandler.Instance?.PublishGripperCommand(_gripperOpen ? 0.11f : 0f);

        HapticFeedbackController.Instance?.OnGripperToggle();
        Debug.Log($"Gripper: {(_gripperOpen ? "OPEN" : "CLOSED")}");
    }

    public void OnCameraFeed2Toggle()
    {
        _cameraFeed2Visible = !_cameraFeed2Visible;

        if (cameraFeed2Canvas != null)
            cameraFeed2Canvas.SetActive(_cameraFeed2Visible);

        TextMeshProUGUI btnText = cameraFeed2Button.GetComponentInChildren<TextMeshProUGUI>();
        if (btnText != null)
            btnText.text = _cameraFeed2Visible ? "Camera Feed 2 [HIDE]" : "Camera Feed 2 [SHOW]";

        Debug.Log($"Camera Feed 2: {(_cameraFeed2Visible ? "visible" : "hidden")}");
    }
}