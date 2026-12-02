using UnityEngine;
using Vector2 = System.Numerics.Vector2;

public sealed class RelayOutpost : MonoBehaviour
{
    private Delivery delivery = new Delivery();
    private bool closeView;
    private bool showHint;
    private Rect hintButton = new Rect(664, 91, 112, 25);
    private GUIStyle titleStyle;
    private GUIStyle textStyle;
    private GUIStyle markerStyle;
    private GUIStyle detailStyle;
    private OutpostFacility facility;
    private Camera view;
    private float uiScale;
    private Vector3 uiOffset;

    private static readonly Color Night = new Color32(7, 16, 26, 255);
    private static readonly Color Panel = new Color32(15, 31, 47, 255);
    private static readonly Color Steel = new Color32(42, 68, 89, 255);
    private static readonly Color Teal = new Color32(94, 242, 209, 255);
    private static readonly Color Amber = new Color32(255, 194, 100, 255);

    private void Start()
    {
        view = GetComponent<Camera>();
        Application.targetFrameRate = 60;
        facility = new OutpostFacility(view);
        facility.Update(delivery);
    }

    private void OnDestroy()
    {
        facility?.Dispose();
    }

    private void Update()
    {
        if (delivery.Complete && delivery.Level.Number < OutpostLevel.Count && Input.GetKeyDown(KeyCode.Return))
            delivery = new Delivery(delivery.Level.Number + 1);

        if (Input.GetKeyDown(KeyCode.R))
        {
            delivery = new Delivery(delivery.Complete && delivery.Level.Number == OutpostLevel.Count ? 1 : delivery.Level.Number);
            showHint = false;
        }

        if (Input.GetKeyDown(KeyCode.H))
            showHint = !showHint;
        if (Input.GetKeyDown(KeyCode.C))
            closeView = !closeView;
        if (Input.GetKeyDown(KeyCode.Tab))
            delivery.SwitchRobot();
        if (Input.GetKeyDown(KeyCode.Space))
            delivery.Jump();

        float horizontal = Axis(KeyCode.LeftArrow, KeyCode.RightArrow);
        float vertical = Axis(KeyCode.UpArrow, KeyCode.DownArrow);
        delivery.Move(new Vector2(horizontal, vertical), Mathf.Min(Time.deltaTime, 0.05f));

        if (Input.GetKeyDown(KeyCode.E))
            delivery.Activate();

        facility.Update(delivery);
        PositionCamera();
    }

    private void PositionCamera()
    {
        view.orthographic = !closeView;
        if (closeView)
        {
            Vector3 player = OutpostFacility.At(delivery.Position, delivery.RobotHeight(delivery.ActiveRobot));
            Vector3 target = player + new Vector3(0, 3.0f, -4.0f);
            view.transform.position = Vector3.Lerp(view.transform.position, target, 1 - Mathf.Exp(-Time.deltaTime * 12));
            view.transform.LookAt(player + new Vector3(0, 0.45f, 1.1f));
            view.fieldOfView = 62;
            return;
        }

        view.transform.position = new Vector3(0, 20, -0.01f);
        view.transform.LookAt(Vector3.zero);
        view.orthographicSize = Mathf.Max(5.1f, 8.25f / view.aspect);
    }

    private static float Axis(KeyCode negative, KeyCode positive)
    {
        return (Input.GetKey(positive) ? 1 : 0) - (Input.GetKey(negative) ? 1 : 0);
    }

    private void OnGUI()
    {
        if (view == null)
            return;

        PrepareStyles();
        uiScale = Mathf.Min(Screen.width / 800f, Screen.height / 480f);
        uiOffset = new Vector3((Screen.width - 800 * uiScale) / 2, (Screen.height - 480 * uiScale) / 2);
        Matrix4x4 previousMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(uiOffset, Quaternion.identity, new Vector3(uiScale, uiScale, 1));

        if (Event.current.type == EventType.Repaint)
        {
            DrawWorldLabels();
            DrawInterface();
        }

        if (GUI.Button(hintButton, showHint ? "Hide hint" : "Hint  [H]"))
            showHint = !showHint;

        GUI.matrix = previousMatrix;
    }

    private void DrawWorldLabels()
    {
        WorldLabel(delivery.RelayPoint, 0.6f, delivery.InRange ? "E  Relay" : "RELAY", delivery.GateOpen ? Teal : Amber);
        WorldLabel(new Vector2(714, 258), 0.3f, delivery.GateOpen ? "EXIT OPEN" : "EXIT LOCKED", delivery.GateOpen ? Teal : Amber);

        for (int index = 0; index < delivery.Level.SwitchCount; index++)
        {
            Vector2 point = delivery.Level.SwitchPosition(index);
            bool on = (delivery.Lights & (1 << index)) != 0;
            bool nearby = Vector2.DistanceSquared(delivery.Position, point) <= Delivery.SwitchRange * Delivery.SwitchRange;
            int effect = delivery.Level.Effect(index);
            string label = (nearby ? "E  " : "") + (char)('A' + index) + "  →";
            for (int light = 0; light < delivery.Level.SwitchCount; light++)
            {
                if ((effect & (1 << light)) != 0)
                    label += " " + (char)('A' + light);
            }
            WorldLabel(point, 0.55f, label, on ? Teal : Amber);
        }
    }

    private void WorldLabel(Vector2 point, float height, string label, Color edge)
    {
        Vector3 screen = view.WorldToScreenPoint(OutpostFacility.At(point, height));
        if (screen.z <= 0 || screen.x < 0 || screen.x > Screen.width || screen.y < 0 || screen.y > Screen.height)
            return;
        float x = (screen.x - uiOffset.x) / uiScale;
        float y = (Screen.height - screen.y - uiOffset.y) / uiScale;
        float width = Mathf.Max(48, detailStyle.CalcSize(new GUIContent(label)).x + 10);
        Frame(x - width / 2, y - 23, width, 18, Night, edge);
        GUI.Label(new Rect(x - width / 2, y - 23, width, 18), label, detailStyle);
    }

    private void DrawInterface()
    {
        Fill(24, 21, 4, 76, Teal);
        GUI.Label(new Rect(40, 14, 400, 40), "Relay Outpost", titleStyle);
        GUI.Label(new Rect(41, 48, 540, 24),
            $"LEVEL {delivery.Level.Number:00} / {OutpostLevel.Count}   {delivery.Level.Name}", textStyle);
        string robot = delivery.ActiveRobot == 0 ? "ATLAS" : "EMBER";
        string controls = "Arrows  Move    E  Interact    Space  Jump    C  Camera    R  Restart";
        GUI.Label(new Rect(41, 73, 610, 24), controls, textStyle);
        if (delivery.Level.Twin)
            GUI.Label(new Rect(41, 99, 320, 23), $"TAB  Switch robot    •    {robot} active", textStyle);

        Frame(593, 20, 183, 65, Panel, Steel);
        GUI.Label(new Rect(593, 22, 183, 22), $"POWER CELLS   {delivery.CollectedCount} / {delivery.TotalCells}", detailStyle);
        for (int index = 0; index < delivery.TotalCells; index++)
            Frame(608 + index * 51, 53, 44, 12, index < delivery.CollectedCount ? Amber : Night, Steel);

        Frame(24, 432, 752, 32, Panel, delivery.Complete ? Teal : Steel);
        GUI.Label(new Rect(36, 434, 728, 27), showHint ? delivery.Hint() : delivery.Status, textStyle);

        if (delivery.Complete)
        {
            Fill(24, 110, 752, 311, new Color(0.02f, 0.05f, 0.09f, 0.78f));
            Frame(233, 207, 334, 105, Panel, Teal);
            bool campaignComplete = delivery.Level.Number == OutpostLevel.Count;
            GUI.Label(new Rect(233, 224, 334, 32), campaignComplete ? "ALL DELIVERIES COMPLETE" : "SECTOR CLEAR", markerStyle);
            GUI.Label(new Rect(233, 263, 334, 24), campaignComplete ? "Press R to replay the campaign" : "Press Enter for the next level", detailStyle);
        }
    }

    private static void Frame(float x, float y, float width, float height, Color body, Color edge)
    {
        Fill(x, y, width, height, edge);
        Fill(x + 1, y + 1, width - 2, height - 2, body);
    }

    private void PrepareStyles()
    {
        if (titleStyle != null)
            return;

        textStyle = new GUIStyle(GUI.skin.label) { fontSize = 16 };
        textStyle.normal.textColor = Color.white;
        titleStyle = new GUIStyle(textStyle) { fontSize = 30, fontStyle = FontStyle.Bold };
        markerStyle = new GUIStyle(textStyle) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
        detailStyle = new GUIStyle(markerStyle) { fontSize = 12 };
        detailStyle.normal.textColor = new Color32(172, 205, 220, 255);
    }

    private static void Fill(float x, float y, float width, float height, Color color)
    {
        Color previousColor = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(new Rect(x, y, width, height), Texture2D.whiteTexture);
        GUI.color = previousColor;
    }
}
