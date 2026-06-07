/// HapticFeedbackController - Daniya Syed (Subsystem 3: VR/XR GUI)
/// Manages haptic feedback for VR controllers.
/// Triggers vibrations on e-stop, boundary breach, mode selection, and reset.
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;

public class HapticFeedbackController : MonoBehaviour
{
    [Header("Controllers")]
    public HapticImpulsePlayer leftHaptics;
    public HapticImpulsePlayer rightHaptics;

    [Header("Haptic Profiles")]
    [Range(0f, 1f)] public float eStopAmplitude = 1.0f;
    public float eStopDuration = 0.5f;

    [Range(0f, 1f)] public float boundaryAmplitude = 0.6f;
    public float boundaryDuration = 0.2f;

    [Range(0f, 1f)] public float modeSelectAmplitude = 0.3f;
    public float modeSelectDuration = 0.1f;

    [Range(0f, 1f)] public float resetAmplitude = 0.5f;
    public float resetDuration = 0.15f;

    [Range(0f, 1f)] public float gripperAmplitude = 0.4f;
    public float gripperDuration = 0.1f;

    public static HapticFeedbackController Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void VibrateAll(float amplitude, float duration)
    {
        VibrateLeft(amplitude, duration);
        VibrateRight(amplitude, duration);
    }

    public void VibrateLeft(float amplitude, float duration)
    {
        leftHaptics?.SendHapticImpulse(amplitude, duration);
    }

    public void VibrateRight(float amplitude, float duration)
    {
        rightHaptics?.SendHapticImpulse(amplitude, duration);
    }

    /// Strong long buzz — e-stop activated
    public void OnEStop()
    {
        VibrateAll(eStopAmplitude, eStopDuration);
    }

    /// Short click — mode selected
    public void OnModeSelected()
    {
        VibrateAll(modeSelectAmplitude, modeSelectDuration);
    }

    /// Short confirmation — e-stop reset
    public void OnReset()
    {
        VibrateAll(resetAmplitude, resetDuration);
    }

    /// Medium pulse — boundary breach
    public void OnBoundaryBreach()
    {
        VibrateAll(boundaryAmplitude, boundaryDuration);
    }

    /// Short click — gripper toggled
    public void OnGripperToggle()
    {
        VibrateAll(gripperAmplitude, gripperDuration);
    }
}