using UnityEngine;
using Vector2 = System.Numerics.Vector2;

internal sealed class OutpostFacility
{
    private readonly Transform root;
    private readonly Material floor, seam, metal, pale, dark, cyan, amber;
    private Transform sector;
    private Transform[] couriers;
    private Transform[] remoteDoors;
    private Transform relayLamp;
    private Transform exitLamp;
    private Transform exitDoor;
    private Transform securityDoor;
    private Transform[] cells;
    private Transform[] switches;
    private int level;

    public OutpostFacility(Camera camera)
    {
        root = new GameObject("Relay Outpost Facility").transform;
        floor = Surface(new Color32(32, 49, 68, 255));
        seam = Surface(new Color32(71, 95, 120, 255));
        metal = Surface(new Color32(111, 141, 163, 255));
        pale = Surface(new Color32(214, 233, 244, 255));
        dark = Surface(new Color32(13, 25, 43, 255));
        cyan = Surface(new Color32(81, 239, 237, 255), true);
        amber = Surface(new Color32(255, 179, 74, 255), true);

        camera.enabled = true;
        camera.rect = new Rect(0, 0, 1, 1);
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 100f;
        camera.cullingMask = ~0;
        camera.orthographic = true;
        camera.orthographicSize = 6.6f;
        camera.backgroundColor = new Color32(9, 16, 28, 255);
        camera.transform.position = new Vector3(0, 18, -9);
        camera.transform.LookAt(Vector3.zero);

        var lightObject = new GameObject("Facility lighting");
        lightObject.transform.SetParent(root, true);
        lightObject.transform.rotation = Quaternion.Euler(48, -30, 0);
        Light sunlight = lightObject.AddComponent<Light>();
        sunlight.type = LightType.Directional;
        sunlight.intensity = 1.2f;
        sunlight.shadows = LightShadows.Soft;
        RenderSettings.ambientLight = new Color(0.55f, 0.62f, 0.72f);
    }

    public void Update(Delivery game)
    {
        if (level != game.Level.Number)
            Build(game);

        for (int robot = 0; robot < couriers.Length; robot++)
            couriers[robot].position = At(game.RobotPosition(robot), game.RobotHeight(robot));
        for (int door = 0; door < remoteDoors.Length; door++)
            remoteDoors[door].gameObject.SetActive(!game.RemoteOpen(door));
        SetColor(relayLamp, game.GateOpen ? cyan : amber);
        SetColor(exitLamp, game.GateOpen ? cyan : amber);
        exitDoor.gameObject.SetActive(!game.GateOpen);
        if (securityDoor != null)
            securityDoor.gameObject.SetActive(!game.SecurityOpen);

        for (int index = 0; index < cells.Length; index++)
        {
            cells[index].gameObject.SetActive(!game.CellCollected(index));
            cells[index].position = At(game.CellPosition(index), 0.42f + Mathf.Sin(Time.time * 2.6f + index) * 0.12f);
            cells[index].rotation = Quaternion.Euler(0, Time.time * 65f + index * 37f, 0);
        }

        for (int index = 0; index < switches.Length; index++)
            SetColor(switches[index], (game.Lights & (1 << index)) != 0 ? cyan : amber);
    }

    public void Dispose()
    {
        Object.Destroy(root.gameObject);
        foreach (Material material in new[] { floor, seam, metal, pale, dark, cyan, amber })
            Object.Destroy(material);
    }

    private void Build(Delivery game)
    {
        if (sector != null)
        {
            sector.gameObject.SetActive(false);
            Object.Destroy(sector.gameObject);
        }
        sector = new GameObject("Sector " + game.Level.Number).transform;
        sector.SetParent(root, true);
        level = game.Level.Number;
        securityDoor = null;

        Cube(sector, At(new Vector2(400, 265), -0.25f), new Vector3(15.1f, 0.45f, 6.3f), floor);
        for (int x = 40; x < 775; x += 40)
            Cube(sector, At(new Vector2(x, 265), -0.018f), new Vector3(0.025f, 0.02f, 6.2f), seam);
        for (int y = 125; y < 421; y += 40)
            Cube(sector, At(new Vector2(400, y), -0.018f), new Vector3(15f, 0.02f, 0.025f), seam);

        Cube(sector, At(new Vector2(400, 110), 0.12f), new Vector3(15.1f, 0.24f, 0.14f), cyan);
        Cube(sector, At(new Vector2(400, 421), 0.12f), new Vector3(15.1f, 0.24f, 0.14f), cyan);

        foreach (Barrier wall in game.Level.Walls)
            Wall(wall, metal);
        if (game.Level.SecurityDoor.Length > 0)
        {
            if (game.Level.SecurityDoor[0].Height > 0)
                Wall(game.Level.SecurityDoor[0], metal);
            securityDoor = Wall(game.Level.SecurityDoor[1], amber);
            if (game.Level.SecurityDoor.Length > 2)
                Wall(game.Level.SecurityDoor[2], metal);
        }

        remoteDoors = new Transform[game.Level.RemoteDoors.Length];
        for (int index = 0; index < remoteDoors.Length; index++)
            remoteDoors[index] = Wall(game.Level.RemoteDoors[index], index == 0 ? cyan : amber);
        foreach (Barrier hurdle in game.Level.Hurdles)
        {
            Vector2 center = new Vector2(hurdle.X + hurdle.Width / 2, hurdle.Y + hurdle.Height / 2);
            Cube(sector, At(center, 0.13f), new Vector3(hurdle.Width * 0.02f, 0.26f, hurdle.Height * 0.02f), amber);
        }

        Wall(new Barrier(625, 110, 20, 104), pale);
        exitDoor = Wall(new Barrier(625, 214, 20, 92), amber);
        Wall(new Barrier(625, 306, 20, 115), pale);
        Cube(sector, At(new Vector2(714, 258), 0.025f), new Vector3(1.58f, 0.08f, 1.14f), dark);
        exitLamp = Cube(sector, At(new Vector2(714, 258), 0.08f), new Vector3(1.23f, 0.07f, 0.75f), amber);
        Cube(sector, At(game.RelayPoint, 0.2f), new Vector3(0.79f, 0.4f, 0.7f), dark);
        relayLamp = Cube(sector, At(game.RelayPoint, 0.44f), new Vector3(0.52f, 0.12f, 0.49f), amber);

        couriers = new Transform[game.Level.Twin ? 2 : 1];
        for (int robot = 0; robot < couriers.Length; robot++)
        {
            Material trim = robot == 0 ? cyan : amber;
            Transform courier = new GameObject(robot == 0 ? "Atlas" : "Ember").transform;
            courier.SetParent(sector, false);
            couriers[robot] = courier;
            Shape(PrimitiveType.Sphere, courier, new Vector3(0, 0.26f, 0), new Vector3(0.52f, 0.44f, 0.42f), pale);
            Shape(PrimitiveType.Sphere, courier, new Vector3(0, 0.50f, 0.025f), new Vector3(0.42f, 0.33f, 0.36f), dark);
            Shape(PrimitiveType.Sphere, courier, new Vector3(0, 0.53f, -0.13f), new Vector3(0.29f, 0.12f, 0.10f), trim);
            Shape(PrimitiveType.Capsule, courier, new Vector3(-0.23f, 0.18f, 0), new Vector3(0.13f, 0.16f, 0.13f), dark);
            Shape(PrimitiveType.Capsule, courier, new Vector3(0.23f, 0.18f, 0), new Vector3(0.13f, 0.16f, 0.13f), dark);
            Cube(courier, new Vector3(0, 0.22f, 0.22f), new Vector3(0.24f, 0.16f, 0.12f), trim);
        }

        cells = new Transform[game.TotalCells];
        for (int index = 0; index < cells.Length; index++)
        {
            Vector3 point = At(game.CellPosition(index), 0.03f);
            Cube(sector, point, new Vector3(0.54f, 0.08f, 0.54f), dark);
            cells[index] = Shape(PrimitiveType.Capsule, sector, point, new Vector3(0.24f, 0.19f, 0.24f), amber);
        }

        switches = new Transform[game.Level.SwitchCount];
        for (int index = 0; index < switches.Length; index++)
        {
            Vector2 point = game.Level.SwitchPosition(index);
            Cube(sector, At(point, 0.13f), new Vector3(0.55f, 0.26f, 0.54f), dark);
            switches[index] = Cube(sector, At(point, 0.29f), new Vector3(0.42f, 0.1f, 0.4f), amber);
        }
    }

    private Transform Wall(Barrier barrier, Material material)
    {
        Vector2 center = new Vector2(barrier.X + barrier.Width / 2, barrier.Y + barrier.Height / 2);
        Transform body = Cube(sector, At(center, 0.42f),
            new Vector3(barrier.Width * 0.02f, 0.84f, barrier.Height * 0.02f), material);
        Cube(body, At(center, 0.86f), new Vector3(barrier.Width * 0.02f, 0.06f, barrier.Height * 0.02f), material);
        return body;
    }

    public static Vector3 At(Vector2 p, float height)
    {
        return new Vector3((p.X - 400) * 0.02f, height, (265 - p.Y) * 0.02f);
    }

    private static Transform Cube(Transform parent, Vector3 position, Vector3 scale, Material material)
    {
        return Shape(PrimitiveType.Cube, parent, position, scale, material);
    }

    private static Transform Shape(PrimitiveType shape, Transform parent, Vector3 position, Vector3 scale, Material material)
    {
        var cube = GameObject.CreatePrimitive(shape);
        Object.Destroy(cube.GetComponent<Collider>());
        cube.transform.position = position;
        cube.transform.localScale = scale;
        cube.transform.SetParent(parent, true);
        SetColor(cube.transform, material);
        return cube.transform;
    }

    private static void SetColor(Transform item, Material material)
    {
        var renderer = item.GetComponent<MeshRenderer>();
        if (renderer.sharedMaterial != material)
            renderer.sharedMaterial = material;
    }

    private static Material Surface(Color color, bool emissive = false)
    {
        var material = new Material(Shader.Find("Standard")) { color = color };
        material.SetFloat("_Glossiness", 0.28f);
        if (emissive)
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * 0.62f);
        }

        return material;
    }
}
