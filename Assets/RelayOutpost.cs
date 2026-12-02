using UnityEngine;
using Vector2 = System.Numerics.Vector2;

public sealed class RelayOutpost : MonoBehaviour
{
    private Delivery delivery = new Delivery();
    private bool showRange = true;
    private GUIStyle titleStyle;
    private GUIStyle textStyle;
    private GUIStyle markerStyle;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
            delivery = new Delivery();

        if (Input.GetKeyDown(KeyCode.H))
            showRange = !showRange;

        float horizontal = Axis(KeyCode.LeftArrow, KeyCode.RightArrow);
        float vertical = Axis(KeyCode.UpArrow, KeyCode.DownArrow);
        delivery.Move(new Vector2(horizontal, vertical), Mathf.Min(Time.deltaTime, 0.05f));

        if (Input.GetKeyDown(KeyCode.E))
            delivery.Activate();
    }

    private static float Axis(KeyCode negative, KeyCode positive)
    {
        return (Input.GetKey(positive) ? 1 : 0) - (Input.GetKey(negative) ? 1 : 0);
    }

    private void OnGUI()
    {
        if (Event.current.type != EventType.Repaint)
            return;

        PrepareStyles();
        float scale = Mathf.Min(Screen.width / 800f, Screen.height / 480f);
        var offset = new Vector3((Screen.width - 800 * scale) / 2, (Screen.height - 480 * scale) / 2);
        Matrix4x4 previousMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(offset, Quaternion.identity, new Vector3(scale, scale, 1));

        Fill(0, 0, 800, 480, new Color32(17, 25, 35, 255));
        Fill(24, 110, 752, 311, new Color32(25, 39, 51, 255));
        var grid = new Color32(38, 56, 69, 255);
        for (int x = 40; x < 776; x += 32)
            Fill(x, 111, 1, 309, grid);
        for (int y = 133; y < 421; y += 32)
            Fill(24, y, 752, 1, grid);

        var teal = new Color32(101, 242, 210, 255);
        var amber = new Color32(255, 200, 124, 255);
        var steel = new Color32(76, 104, 120, 255);
        Fill(625, 110, 20, 104, steel);
        Fill(625, 306, 20, 115, steel);
        if (!delivery.GateOpen)
            Fill(625, 214, 20, 92, amber);

        Fill(675, 230, 79, 57, delivery.GateOpen ? new Color32(43, 111, 93, 255) : steel);
        GUI.Label(new Rect(675, 230, 79, 57), "EXIT", markerStyle);

        if (showRange)
            DrawRange(delivery.InRange ? teal : steel);
        Fill(Delivery.Relay.X - 18, Delivery.Relay.Y - 18, 36, 36, steel);
        Fill(Delivery.Relay.X - 6, Delivery.Relay.Y - 6, 12, 12, delivery.GateOpen ? teal : amber);

        for (int index = 0; index < delivery.TotalCells; index++)
        {
            if (delivery.CellCollected(index))
                continue;
            Vector2 position = delivery.CellPosition(index);
            Fill(position.X - 8, position.Y - 10, 16, 20, steel);
            Fill(position.X - 4, position.Y - 7, 8, 14, amber);
        }

        Fill(delivery.Position.X - 11, delivery.Position.Y - 11, 22, 22, new Color32(182, 237, 255, 255));
        Fill(delivery.Position.X - 4, delivery.Position.Y - 4, 8, 8, steel);

        GUI.Label(new Rect(24, 13, 420, 40), "Relay Outpost", titleStyle);
        GUI.Label(new Rect(24, 59, 660, 25), "Arrows  Move     E  Activate     R  Restart     H  Range", textStyle);
        GUI.Label(new Rect(584, 20, 192, 25), $"Power cells  {delivery.CollectedCount} / {delivery.TotalCells}", markerStyle);
        GUI.Label(new Rect(24, 435, 752, 25), delivery.Status, textStyle);

        GUI.matrix = previousMatrix;
    }

    private void PrepareStyles()
    {
        if (titleStyle != null)
            return;

        textStyle = new GUIStyle(GUI.skin.label) { fontSize = 16 };
        textStyle.normal.textColor = Color.white;
        titleStyle = new GUIStyle(textStyle) { fontSize = 30, fontStyle = FontStyle.Bold };
        markerStyle = new GUIStyle(textStyle) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
    }

    private static void DrawRange(Color color)
    {
        const int dots = 64;
        for (int index = 0; index < dots; index++)
        {
            float angle = index * 2f * Mathf.PI / dots;
            float x = Delivery.Relay.X + Mathf.Cos(angle) * Delivery.RelayRange;
            float y = Delivery.Relay.Y + Mathf.Sin(angle) * Delivery.RelayRange;
            Fill(x - 1, y - 1, 2, 2, color);
        }
    }

    private static void Fill(float x, float y, float width, float height, Color color)
    {
        Color previousColor = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(new Rect(x, y, width, height), Texture2D.whiteTexture);
        GUI.color = previousColor;
    }
}
