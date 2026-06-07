/// AlertBannerController - Daniya Syed (Subsystem 3: VR/XR GUI)
/// Shows context-aware alert banners in the VR HUD.
using UnityEngine;
using TMPro;

public class AlertBannerController : MonoBehaviour
{
    [Header("Alert Panel")]
    public GameObject alertPanel;
    public TextMeshProUGUI alertText;

    void Start()
    {
        if (alertPanel != null)
            alertPanel.SetActive(false);
    }

    public void SetEStop(bool active)
    {
        if (alertPanel == null) return;
        if (active)
        {
            alertPanel.SetActive(true);
            var bg = alertPanel.GetComponent<UnityEngine.UI.Image>();
            if (bg != null) bg.color = new Color32(249, 184, 20, 230);
            if (alertText != null)
                alertText.text = "🛑 E-STOP ACTIVE — press Disable to resume";
        }
        else
        {
            alertPanel.SetActive(false);
        }
    }

    public void SetBoundaryWarning(bool nearBoundary)
    {
        if (alertPanel == null) return;
        if (nearBoundary)
        {
            alertPanel.SetActive(true);
            var bg = alertPanel.GetComponent<UnityEngine.UI.Image>();
            if (bg != null) bg.color = new Color32(249, 184, 20, 230); // yellow
            if (alertText != null)
                alertText.text = "⚠ Boundary Warning — move back to safe zone";
        }
        else
        {
            alertPanel.SetActive(false);
        }
    }
}