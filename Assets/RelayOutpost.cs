using UnityEngine;
using Vector2 = System.Numerics.Vector2;

public sealed class RelayOutpost : MonoBehaviour
{
    private Delivery delivery = new Delivery();
    private bool closeView = true;
    private bool menu = true;
    private bool workshop;
    private int editingRobot;
    private float heading;
    private Vector2 movement;
    private EscapeBotProfile profile;
    private Texture2D wheel;
    private RenderTexture workshopPreview;
    [SerializeField] private string openingLog = "Station log: Crew signal lost. Emergency power only.";
    private bool showHint;
    private Rect hintButton = new Rect(664, 91, 112, 25);
    private GUIStyle titleStyle;
    private GUIStyle textStyle;
    private GUIStyle markerStyle;
    private GUIStyle detailStyle;
    private OutpostFacility facility;
    private Camera view;
    private SectorBackdrop backdrop;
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
        profile = new EscapeBotProfile();
        facility = new OutpostFacility(view, profile);
        wheel = MakeWheel();
        backdrop = new SectorBackdrop(view);
        facility.Update(delivery);
    }

    private void OnDestroy()
    {
        facility?.Dispose();
        backdrop?.Dispose();
        if (wheel != null) Destroy(wheel);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            menu = !menu;
            workshop = false;
            movement = Vector2.Zero;
        }
        if (menu)
        {
            if (Input.GetKeyDown(KeyCode.T))
                workshop = !workshop;
            if (workshop && Input.GetKeyDown(KeyCode.Tab))
                editingRobot = 1 - editingRobot;
            facility.Update(delivery);
            if (workshop)
                workshopPreview = facility.Preview(editingRobot);
            PositionCamera();
            backdrop.Update(delivery.Level.Number);
            return;
        }

        if (delivery.Complete)
            profile.Clear(delivery.Level.Number);
        if (delivery.Complete && delivery.Level.Number < OutpostLevel.Count && Input.GetKeyDown(KeyCode.Return))
        {
            delivery = new Delivery(delivery.Level.Number + 1);
            movement = Vector2.Zero;
            showHint = false;
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            delivery = new Delivery(delivery.Complete && delivery.Level.Number == OutpostLevel.Count ? 1 : delivery.Level.Number);
            showHint = false;
            movement = Vector2.Zero;
        }

        if (Input.GetKeyDown(KeyCode.H))
            showHint = !showHint;
        if (Input.GetKeyDown(KeyCode.C))
            closeView = !closeView;
        if (Input.GetKeyDown(KeyCode.Tab))
            delivery.SwitchRobot();
        if (Input.GetKeyDown(KeyCode.M))
            delivery.ToggleMirror();
        if (Input.GetKeyDown(KeyCode.Space))
            delivery.Jump();

        if (closeView)
            heading += Axis(KeyCode.Q, KeyCode.E) * 105 * Time.deltaTime;
        float yaw = closeView ? heading * Mathf.Deg2Rad : 0;
        float horizontal = Axis(KeyCode.A, KeyCode.D);
        float vertical = Axis(KeyCode.W, KeyCode.S);
        var target = new Vector2(horizontal * Mathf.Cos(yaw) - vertical * Mathf.Sin(yaw),
            horizontal * Mathf.Sin(yaw) + vertical * Mathf.Cos(yaw));
        if (target.LengthSquared() > 1)
            target = Vector2.Normalize(target);
        movement = Vector2.Lerp(movement, target, 1 - Mathf.Exp(-22 * Time.deltaTime));
        if (movement.LengthSquared() < 0.0004f)
            movement = Vector2.Zero;
        delivery.Move(movement, Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.F))
            delivery.Activate();

        if (delivery.Complete)
            profile.Clear(delivery.Level.Number);
        facility.Update(delivery);
        PositionCamera();
        backdrop.Update(delivery.Level.Number);
    }

    private void PositionCamera()
    {
        view.orthographic = !closeView;
        if (closeView)
        {
            Vector3 player = OutpostFacility.At(delivery.Position, delivery.RobotHeight(delivery.ActiveRobot));
            Vector3 forward = Quaternion.Euler(0, heading, 0) * Vector3.forward;
            Vector3 target = player - forward * 3.4f + Vector3.up * 2.4f;
            view.transform.position = Vector3.Lerp(view.transform.position, target, 1 - Mathf.Exp(-Time.deltaTime * 12));
            view.transform.LookAt(player + forward * 0.8f + Vector3.up * 0.42f);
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

        if (menu)
        {
            DrawMenu();
            GUI.matrix = previousMatrix;
            return;
        }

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
        WorldLabel(delivery.RelayPoint, 0.6f, delivery.InRange ? "F  Relay" : "RELAY", delivery.GateOpen ? Teal : Amber);
        WorldLabel(new Vector2(714, 258), 0.3f, delivery.GateOpen ? "EXIT OPEN" : "EXIT LOCKED", delivery.GateOpen ? Teal : Amber);

        for (int index = 0; index < delivery.Level.SwitchCount; index++)
        {
            Vector2 point = delivery.Level.SwitchPosition(index);
            bool on = (delivery.Lights & (1 << index)) != 0;
            bool nearby = Vector2.DistanceSquared(delivery.Position, point) <= Delivery.SwitchRange * Delivery.SwitchRange;
            int effect = delivery.Level.Effect(index);
            string label = (nearby ? "F  " : "") + (char)('A' + index) + "  →";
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
        GUI.Label(new Rect(40, 14, 400, 40), "EscapeBot²", titleStyle);
        GUI.Label(new Rect(41, 48, 540, 24),
            $"LEVEL {delivery.Level.Number:00} / {OutpostLevel.Count}   {delivery.Level.Name}", textStyle);
        Frame(24, 76, 452, delivery.Level.Twin ? 52 : 34, Panel, Steel);
        GUI.Label(new Rect(33, 78, 436, 19), "WASD Move   Q/E Orbit   F Use   Space Jump   C View", detailStyle);
        if (delivery.Level.Twin)
        {
            string robot = delivery.ActiveRobot == 0 ? "ATLAS" : "EMBER";
            GUI.Label(new Rect(33, 96, 436, 20), $"Tab Swap   M Mirror {(delivery.Mirror ? "ON" : "OFF")}   •   {robot}", detailStyle);
        }

        Frame(593, 20, 183, 65, Panel, Steel);
        GUI.Label(new Rect(593, 22, 183, 22), $"POWER CELLS   {delivery.CollectedCount} / {delivery.TotalCells}", detailStyle);
        for (int index = 0; index < delivery.TotalCells; index++)
            Frame(608 + index * 51, 53, 44, 12, index < delivery.CollectedCount ? Amber : Night, Steel);

        GUI.Label(new Rect(597, 75, 177, 17), "R Restart   Esc Menu", detailStyle);
        Frame(24, 432, 752, 32, Panel, delivery.Complete ? Teal : Steel);
        GUI.Label(new Rect(36, 434, 728, 27), showHint ? delivery.Hint() : delivery.Status, textStyle);

        if (delivery.Complete)
        {
            Fill(24, 110, 752, 311, new Color(0.02f, 0.05f, 0.09f, 0.78f));
            Frame(233, 207, 334, 105, Panel, Teal);
            bool campaignComplete = delivery.Level.Number == OutpostLevel.Count;
            GUI.Label(new Rect(233, 224, 334, 32), campaignComplete ? "ALL DELIVERIES COMPLETE" : "SECTOR CLEAR", markerStyle);
            string reward = delivery.Level.Number % 3 == 1 ? "Hat" : delivery.Level.Number % 3 == 2 ? "Face" : "Mustache";
            GUI.Label(new Rect(233, 256, 334, 22), $"{reward} style {(delivery.Level.Number + 2) / 3} available in Workshop", detailStyle);
            GUI.Label(new Rect(233, 280, 334, 22), campaignComplete ? "Press R to replay the campaign" : "Press Enter for the next level", detailStyle);
        }
    }

    private void DrawMenu()
    {
        Fill(0, 0, 800, 480, new Color(0.03f, 0.07f, 0.11f, 0.89f));
        Frame(71, 43, 658, 391, Panel, Steel);
        GUI.Label(new Rect(105, 66, 440, 42), "EscapeBot²", titleStyle);

        if (!workshop)
        {
            GUI.Label(new Rect(105, 102, 570, 22), openingLog, textStyle);
            GUI.Label(new Rect(105, 126, 480, 28), $"{profile.Cleared} of {OutpostLevel.Count} sectors cleared", textStyle);
            if (GUI.Button(new Rect(105, 169, 171, 37), "Resume"))
                menu = false;
            if (GUI.Button(new Rect(289, 169, 171, 37), "Robot Workshop [T]"))
                workshop = true;

            GUI.Label(new Rect(105, 231, 260, 28), "Select a sector", textStyle);
            for (int index = 0; index < OutpostLevel.Count; index++)
            {
                GUI.enabled = index <= profile.Cleared;
                if (GUI.Button(new Rect(105 + index % 10 * 53, 269 + index / 10 * 49, 46, 36), (index + 1).ToString()))
                    BeginSector(index + 1);
            }
            GUI.enabled = true;
            GUI.Label(new Rect(105, 376, 560, 29), "Clear each sector to unlock a hat, face, or mustache.", textStyle);
            return;
        }

        if (GUI.Button(new Rect(561, 74, 130, 29), "Back"))
            workshop = false;
        if (GUI.Button(new Rect(105, 118, 95, 27), "Atlas"))
            editingRobot = 0;
        if (GUI.Button(new Rect(206, 118, 95, 27), "Ember"))
            editingRobot = 1;

        var colorRect = new Rect(112, 160, 199, 199);
        GUI.DrawTexture(colorRect, wheel);
        if (GUI.Button(colorRect, GUIContent.none, GUIStyle.none))
        {
            float x = (Input.mousePosition.x - uiOffset.x) / uiScale - colorRect.center.x;
            float y = (Screen.height - Input.mousePosition.y - uiOffset.y) / uiScale - colorRect.center.y;
            var point = new UnityEngine.Vector2(x, y) / (colorRect.width / 2);
            if (point.magnitude <= 1)
            {
                profile.Hue[editingRobot] = Mathf.Repeat(Mathf.Atan2(-point.y, point.x) / (2 * Mathf.PI), 1);
                profile.Saturation[editingRobot] = point.magnitude;
                profile.Save(editingRobot);
            }
        }

        Frame(326, 151, 348, 149, Night, Steel);
        if (workshopPreview != null)
            GUI.DrawTexture(new Rect(328, 153, 344, 145), workshopPreview, ScaleMode.ScaleToFit);
        GUI.Label(new Rect(334, 155, 112, 20), editingRobot == 0 ? "ATLAS" : "EMBER", detailStyle);
        Fill(644, 160, 20, 20, profile.Paint(editingRobot));
        string[] categories = { "Hat", "Face", "Mustache" };
        for (int slot = 0; slot < categories.Length; slot++)
        {
            int style = profile.Styles[editingRobot, slot];
            int count = profile.Options(slot);
            string choice = style == 0 ? "Default" : $"Style {style}";
            float y = 307 + slot * 33;
            GUI.Label(new Rect(331, y, 185, 28), $"{categories[slot]}   {choice}", textStyle);
            GUI.enabled = count > 0;
            if (GUI.Button(new Rect(526, y, 146, 29), count == 0 ? "Locked" : "Next style"))
            {
                profile.Styles[editingRobot, slot] = (style + 1) % (count + 1);
                profile.Save(editingRobot);
            }
            GUI.enabled = true;
        }
    }

    private void BeginSector(int level)
    {
        delivery = new Delivery(level);
        movement = Vector2.Zero;
        heading = 0;
        showHint = false;
        menu = false;
    }

    private static Texture2D MakeWheel()
    {
        const int diameter = 128;
        var texture = new Texture2D(diameter, diameter, TextureFormat.RGBA32, false);
        for (int y = 0; y < diameter; y++)
        for (int x = 0; x < diameter; x++)
        {
            float dx = (2f * x + 1) / diameter - 1;
            float dy = (2f * y + 1) / diameter - 1;
            float saturation = Mathf.Sqrt(dx * dx + dy * dy);
            var color = saturation > 1 ? Color.clear :
                Color.HSVToRGB(Mathf.Repeat(Mathf.Atan2(dy, dx) / (2 * Mathf.PI), 1), saturation, 0.92f);
            texture.SetPixel(x, y, color);
        }
        texture.Apply(false, true);
        return texture;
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
