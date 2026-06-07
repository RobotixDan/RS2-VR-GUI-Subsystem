/// WorkspaceBoundaryVisualiser - Daniya Syed (Subsystem 3: VR/XR GUI)
/// Visualises the robot workspace boundary as a wireframe box in VR.
/// Reads boundary dimensions from BoundaryChecker and draws visible lines.
/// The box pulses orange when the operator is near the boundary.
/// Alert banner pops up when boundary is breached.
using UnityEngine;

public class WorkspaceBoundaryVisualiser : MonoBehaviour
{
    [Header("Boundary Reference")]
    public BoundaryChecker boundaryChecker;

    [Header("Visualisation")]
    public Color normalColor = new Color(0f, 1f, 1f, 0.4f);     // cyan
    public Color warningColor = new Color(1f, 0.3f, 0f, 0.9f);  // orange
    public float lineWidth = 0.01f;
    public bool showOnStart = true;

    [Header("Warning Distance")]
    [Tooltip("How close to the boundary before pulsing orange (metres)")]
    public float warningDistance = 0.3f;

    [Header("Pulse Effect")]
    public float pulseSpeed = 3f;
    public float pulseMinAlpha = 0.2f;
    public float pulseMaxAlpha = 1f;

    [Header("Dashed Lines")]
    public bool dashedLines = true;
    [Tooltip("Length of each dash segment")]
    public float dashLength = 0.15f;
    [Tooltip("Length of gap between dashes")]
    public float gapLength = 0.08f;

    [Header("Alert")]
    public AlertBannerController alertBanner;

    private LineRenderer[] _lines;
    private Transform _xrCamera;
    private bool _initialised = false;
    private bool _nearBoundary = false;
    private float _pulseTimer = 0f;

    void Start()
    {
        if (boundaryChecker == null)
            boundaryChecker = FindObjectOfType<BoundaryChecker>();

        var cam = Camera.main;
        if (cam != null) _xrCamera = cam.transform;

        BuildWireframe();

        if (!showOnStart)
            SetVisible(false);
    }

    void Update()
    {
        if (!_initialised || _xrCamera == null || _lines == null) return;

        Vector3 pos = _xrCamera.position;
        Vector3 center = boundaryChecker != null ?
            new Vector3(boundaryChecker.boundaryCenter.x, 0, boundaryChecker.boundaryCenter.z) :
            transform.position;
        Vector2 size = boundaryChecker != null ?
            boundaryChecker.boundarySize :
            new Vector2(2f, 4f);

        float minX = center.x - size.x * 0.5f;
        float maxX = center.x + size.x * 0.5f;
        float minZ = center.z - size.y * 0.5f;
        float maxZ = center.z + size.y * 0.5f;

        bool wasNearBoundary = _nearBoundary;
        _nearBoundary =
            pos.x < minX + warningDistance || pos.x > maxX - warningDistance ||
            pos.z < minZ + warningDistance || pos.z > maxZ - warningDistance;

        // Only update alert when state changes
        //if (_nearBoundary != wasNearBoundary)
        //    alertBanner?.SetBoundaryWarning(_nearBoundary);
        if (_nearBoundary != wasNearBoundary)
        {
            alertBanner?.SetBoundaryWarning(_nearBoundary);
            if (_nearBoundary)
                HapticFeedbackController.Instance?.OnBoundaryBreach();
        }
        Color c;
        if (_nearBoundary)
        {
            _pulseTimer += Time.deltaTime * pulseSpeed;
            float alpha = Mathf.Lerp(pulseMinAlpha, pulseMaxAlpha, (Mathf.Sin(_pulseTimer) + 1f) * 0.5f);
            c = new Color(warningColor.r, warningColor.g, warningColor.b, alpha);
        }
        else
        {
            _pulseTimer = 0f;
            c = normalColor;
        }

        foreach (var line in _lines)
            if (line != null) line.startColor = line.endColor = c;
    }

    void BuildWireframe()
    {
        if (boundaryChecker == null)
        {
            Debug.LogWarning("[WorkspaceBoundaryVisualiser] No BoundaryChecker found!");
            return;
        }

        Vector3 center = boundaryChecker.boundaryCenter;
        Vector2 size = boundaryChecker.boundarySize;
        float minY = boundaryChecker.minY;
        float maxY = boundaryChecker.maxY;

        float halfX = size.x * 0.5f;
        float halfZ = size.y * 0.5f;

        Vector3[] corners = new Vector3[8]
        {
            new Vector3(center.x - halfX, minY, center.z - halfZ),
            new Vector3(center.x + halfX, minY, center.z - halfZ),
            new Vector3(center.x + halfX, minY, center.z + halfZ),
            new Vector3(center.x - halfX, minY, center.z + halfZ),
            new Vector3(center.x - halfX, maxY, center.z - halfZ),
            new Vector3(center.x + halfX, maxY, center.z - halfZ),
            new Vector3(center.x + halfX, maxY, center.z + halfZ),
            new Vector3(center.x - halfX, maxY, center.z + halfZ),
        };

        int[,] edges = new int[12, 2]
        {
            {0,1}, {1,2}, {2,3}, {3,0},
            {4,5}, {5,6}, {6,7}, {7,4},
            {0,4}, {1,5}, {2,6}, {3,7}
        };

        if (dashedLines)
        {
            var allLines = new System.Collections.Generic.List<LineRenderer>();
            for (int i = 0; i < 12; i++)
            {
                Vector3 start = corners[edges[i, 0]];
                Vector3 end = corners[edges[i, 1]];
                float edgeLength = Vector3.Distance(start, end);
                Vector3 dir = (end - start).normalized;

                float pos = 0f;
                bool drawing = true;
                while (pos < edgeLength)
                {
                    if (drawing)
                    {
                        float segEnd = Mathf.Min(pos + dashLength, edgeLength);
                        GameObject lineObj = new GameObject($"Dash_{i}_{allLines.Count}");
                        lineObj.transform.SetParent(transform);
                        LineRenderer lr = lineObj.AddComponent<LineRenderer>();
                        lr.material = new Material(Shader.Find("Sprites/Default"));
                        lr.startColor = lr.endColor = normalColor;
                        lr.startWidth = lr.endWidth = lineWidth;
                        lr.positionCount = 2;
                        lr.useWorldSpace = true;
                        lr.SetPosition(0, start + dir * pos);
                        lr.SetPosition(1, start + dir * segEnd);
                        allLines.Add(lr);
                        pos = segEnd;
                    }
                    else
                    {
                        pos += gapLength;
                    }
                    drawing = !drawing;
                }
            }
            _lines = allLines.ToArray();
        }
        else
        {
            _lines = new LineRenderer[12];
            for (int i = 0; i < 12; i++)
            {
                GameObject lineObj = new GameObject($"BoundaryEdge_{i}");
                lineObj.transform.SetParent(transform);
                LineRenderer lr = lineObj.AddComponent<LineRenderer>();
                lr.material = new Material(Shader.Find("Sprites/Default"));
                lr.startColor = lr.endColor = normalColor;
                lr.startWidth = lr.endWidth = lineWidth;
                lr.positionCount = 2;
                lr.useWorldSpace = true;
                lr.SetPosition(0, corners[edges[i, 0]]);
                lr.SetPosition(1, corners[edges[i, 1]]);
                _lines[i] = lr;
            }
        }

        _initialised = true;
        Debug.Log("[WorkspaceBoundaryVisualiser] Wireframe boundary built!");
    }

    public void SetVisible(bool visible)
    {
        if (_lines == null) return;
        foreach (var line in _lines)
            if (line != null) line.gameObject.SetActive(visible);
    }

    public void ToggleVisible()
    {
        if (_lines == null || _lines.Length == 0) return;
        bool current = _lines[0].gameObject.activeSelf;
        SetVisible(!current);
    }
}