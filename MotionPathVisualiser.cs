/// MotionPathVisualiser - Daniya Syed (Subsystem 3: VR/XR GUI)
/// Draws a line between the robot end effector and the tracking puck in Direct Control mode.
/// Visual feedback showing the operator where the robot is trying to reach.
using UnityEngine;

public class MotionPathVisualiser : MonoBehaviour
{
    [Header("References")]
    public Transform endEffectorTransform;
    public Transform puckTransform;

    [Header("Line Appearance")]
    public Color lineColor = new Color(0f, 0.8f, 1f, 0.8f);  // cyan
    public float lineWidth = 0.01f;
    public Material lineMaterial;

    [Header("Dot Trail")]
    public bool showDotTrail = true;
    public GameObject dotPrefab;
    public float dotSpacing = 0.05f;   // min distance before spawning new dot
    public float dotLifetime = 3f;      // seconds before dot fades
    public int maxDots = 50;

    private LineRenderer _lineRenderer;
    private bool _active = false;
    private Vector3 _lastDotPosition;
    private System.Collections.Generic.Queue<GameObject> _dots = new System.Collections.Generic.Queue<GameObject>();

    void Start()
    {
        // Setup LineRenderer
        _lineRenderer = gameObject.AddComponent<LineRenderer>();
        _lineRenderer.positionCount = 2;
        _lineRenderer.startWidth = lineWidth;
        _lineRenderer.endWidth = lineWidth;
        _lineRenderer.useWorldSpace = true;

        if (lineMaterial != null)
            _lineRenderer.material = lineMaterial;
        else
            _lineRenderer.material = new Material(Shader.Find("Sprites/Default"));

        _lineRenderer.startColor = lineColor;
        _lineRenderer.endColor = new Color(lineColor.r, lineColor.g, lineColor.b, 0.2f);

        _lineRenderer.enabled = false;

        if (endEffectorTransform != null)
            _lastDotPosition = endEffectorTransform.position;
    }

    void Update()
    {
        if (!_active || endEffectorTransform == null || puckTransform == null)
        {
            _lineRenderer.enabled = false;
            return;
        }

        // Update line positions
        _lineRenderer.enabled = true;
        _lineRenderer.SetPosition(0, endEffectorTransform.position);
        _lineRenderer.SetPosition(1, puckTransform.position);

        // Dot trail
        if (showDotTrail)
        {
            float dist = Vector3.Distance(endEffectorTransform.position, _lastDotPosition);
            if (dist >= dotSpacing)
            {
                SpawnDot(endEffectorTransform.position);
                _lastDotPosition = endEffectorTransform.position;
            }
        }
    }

    void SpawnDot(Vector3 position)
    {
        GameObject dot;
        if (dotPrefab != null)
        {
            dot = Instantiate(dotPrefab, position, Quaternion.identity);
        }
        else
        {
            // Create a simple sphere dot if no prefab assigned
            dot = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            dot.transform.position = position;
            dot.transform.localScale = Vector3.one * 0.02f;
            Destroy(dot.GetComponent<Collider>());

            var renderer = dot.GetComponent<Renderer>();
            renderer.material = new Material(Shader.Find("Sprites/Default"));
            renderer.material.color = lineColor;
        }

        // Remove oldest dot if over limit
        if (_dots.Count >= maxDots)
        {
            var oldest = _dots.Dequeue();
            if (oldest != null) Destroy(oldest);
        }

        _dots.Enqueue(dot);
        Destroy(dot, dotLifetime);
    }

    /// Call from VRGuiController when Direct Control is selected
    public void SetActive(bool active)
    {
        _active = active;
        _lineRenderer.enabled = active;

        if (!active)
            ClearDots();
    }

    void ClearDots()
    {
        foreach (var dot in _dots)
            if (dot != null) Destroy(dot);
        _dots.Clear();
    }

    void OnDestroy()
    {
        ClearDots();
    }
}