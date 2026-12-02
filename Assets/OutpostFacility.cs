using UnityEngine;
using Vector2 = System.Numerics.Vector2;

internal sealed class OutpostFacility
{
    private readonly Transform root;
    private readonly Material floor, seam, metal, pale, dark, cyan, amber;
    private Transform sector;
    private const int PreviewLayer = 30;
    private Camera previewCamera;
    private RenderTexture previewTexture;
    private Transform[] previewBots;
    private readonly Transform[,] previewWheels = new Transform[2, 2];
    private readonly Transform[,] previewCosmetics = new Transform[2, 3];
    private Transform[] couriers;
    private Transform[,] wheels;
    private Transform[,] cosmetics;
    private Vector3[] lastPosition;
    private float[] wheelAngle;
    private readonly EscapeBotProfile profile;
    private readonly Material[] paint = new Material[2];
    private readonly Texture2D plateTexture;
    private Transform[] remoteDoors;
    private Transform relayLamp;
    private Transform exitLamp;
    private Transform exitDoor;
    private Transform securityDoor;
    private Transform[] cells;
    private Transform[] switches;
    private int level;

    public OutpostFacility(Camera camera, EscapeBotProfile profile)
    {
        this.profile = profile;
        root = new GameObject("Relay Outpost Facility").transform;
        floor = Surface(new Color32(32, 49, 68, 255));
        seam = Surface(new Color32(71, 95, 120, 255));
        metal = Surface(new Color32(111, 141, 163, 255));
        pale = Surface(new Color32(214, 233, 244, 255));
        dark = Surface(new Color32(13, 25, 43, 255));
        cyan = Surface(new Color32(81, 239, 237, 255), true);
        amber = Surface(new Color32(255, 179, 74, 255), true);

        plateTexture = MakePlate();
        floor.mainTexture = plateTexture;
        floor.mainTextureScale = new UnityEngine.Vector2(15, 6);
        metal.mainTexture = plateTexture;
        for (int robot = 0; robot < 2; robot++)
            paint[robot] = Surface(profile.Paint(robot));

        camera.enabled = true;
        camera.rect = new Rect(0, 0, 1, 1);
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 100f;
        camera.cullingMask = ~(1 << PreviewLayer);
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
        {
            Transform courier = couriers[robot];
            Vector3 position = At(game.RobotPosition(robot), game.RobotHeight(robot));
            Vector3 travel = position - lastPosition[robot];
            travel.y = 0;
            if (travel.sqrMagnitude > 0.000001f && travel.sqrMagnitude < 0.2f)
            {
                Quaternion desired = Quaternion.LookRotation(travel);
                courier.rotation = Quaternion.RotateTowards(courier.rotation, desired, 540 * Time.deltaTime);
                wheelAngle[robot] += travel.magnitude * 410;
            }
            courier.position = position;
            lastPosition[robot] = position;
            paint[robot].color = profile.Paint(robot);
            for (int side = 0; side < 2; side++)
                wheels[robot, side].localRotation = Quaternion.Euler(wheelAngle[robot], 0, 90);
            ApplyLook(robot, cosmetics);
        }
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
        if (previewTexture != null)
            Object.Destroy(previewTexture);
        Object.Destroy(root.gameObject);
        Object.Destroy(plateTexture);
        foreach (Material material in paint) Object.Destroy(material);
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
        for (int x = 40; x < 775; x += 80)
            Cube(sector, At(new Vector2(x, 265), -0.018f), new Vector3(0.025f, 0.02f, 6.2f), seam);
        for (int y = 125; y < 421; y += 80)
            Cube(sector, At(new Vector2(400, y), -0.018f), new Vector3(15f, 0.02f, 0.025f), seam);

        AddStationShell(game.Level.Number);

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
        wheels = new Transform[couriers.Length, 2];
        cosmetics = new Transform[couriers.Length, 3];
        lastPosition = new Vector3[couriers.Length];
        wheelAngle = new float[couriers.Length];
        for (int robot = 0; robot < couriers.Length; robot++)
        {
            couriers[robot] = MakeRobot(sector, robot, wheels, cosmetics);
            lastPosition[robot] = At(game.RobotPosition(robot), 0);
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

    private void AddStationShell(int sectorNumber)
    {
        Cube(sector, new Vector3(0, -0.65f, 0), new Vector3(15.45f, 0.43f, 6.55f), dark);
        foreach (int edge in new[] { 109, 422 })
        {
            float z = At(new Vector2(400, edge), 0).z;
            Cube(sector, new Vector3(0, 0.09f, z), new Vector3(15.5f, 0.23f, 0.18f), metal);
            for (int bay = 0; bay < 8; bay++)
            {
                float x = -7.3f + bay * 2.08f;
                Cube(sector, new Vector3(x, 0.30f, z), new Vector3(0.22f, 0.71f, 0.31f), dark);
                Cube(sector, new Vector3(x + 0.43f, 0.14f, z), new Vector3(0.58f, 0.10f, 0.18f),
                    (bay + sectorNumber) % 4 == 0 ? amber : metal);
                Cube(sector, new Vector3(x, -0.62f, z), new Vector3(0.49f, 0.70f, 0.43f), metal);
            }
        }

        for (int vent = 0; vent < 3; vent++)
        {
            float x = -5.8f + vent * 5.4f;
            Cube(sector, new Vector3(x, 0.003f, -2.73f), new Vector3(1.04f, 0.025f, 0.35f), dark);
            for (int slit = 0; slit < 6; slit++)
                Cube(sector, new Vector3(x - 0.43f + slit * 0.17f, 0.021f, -2.73f),
                    new Vector3(0.044f, 0.019f, 0.27f), metal);
        }

        for (int panel = 0; panel < 3; panel++)
        {
            Transform debris = Cube(sector, new Vector3(-6.8f + panel * 6.6f, 0.037f, 2.86f),
                new Vector3(0.46f, 0.07f, 0.27f), panel == 1 ? metal : dark);
            debris.Rotate(0, 17 + panel * 32, 0);
        }
    }

    private Transform MakeRobot(Transform parent, int robot, Transform[,] axles, Transform[,] items)
    {
        Material trim = robot == 0 ? cyan : amber;
        Transform courier = new GameObject(robot == 0 ? "Atlas" : "Ember").transform;
        courier.SetParent(parent, false);
        Shape(PrimitiveType.Sphere, courier, new Vector3(0, 0.26f, 0), new Vector3(0.52f, 0.44f, 0.42f), paint[robot]);
        Shape(PrimitiveType.Sphere, courier, new Vector3(0, 0.50f, 0.025f), new Vector3(0.42f, 0.33f, 0.36f), dark);
        Shape(PrimitiveType.Sphere, courier, new Vector3(0, 0.53f, 0.17f), new Vector3(0.29f, 0.12f, 0.10f), trim);
        for (int side = 0; side < 2; side++)
        {
            Transform axle = new GameObject("Wheel").transform;
            axle.SetParent(courier, false);
            axle.localPosition = new Vector3(side == 0 ? -0.25f : 0.25f, 0.15f, 0);
            axles[robot, side] = axle;
            Shape(PrimitiveType.Cylinder, axle, axle.position, new Vector3(0.30f, 0.065f, 0.30f), dark);
            Cube(axle, axle.position + Vector3.forward * 0.08f, new Vector3(0.08f, 0.14f, 0.055f), trim);
        }

        Cube(courier, new Vector3(0, 0.22f, -0.22f), new Vector3(0.24f, 0.16f, 0.12f), trim);
        for (int slot = 0; slot < 3; slot++)
        {
            Transform item = new GameObject("Accessory " + slot).transform;
            item.SetParent(courier, false);
            items[robot, slot] = item;
            if (slot == 0)
            {
                Shape(PrimitiveType.Cylinder, item, new Vector3(0, 0.66f, 0.02f), new Vector3(0.31f, 0.025f, 0.31f), cyan);
                Shape(PrimitiveType.Sphere, item, new Vector3(0, 0.71f, 0.02f), new Vector3(0.23f, 0.17f, 0.23f), cyan);
            }
            else
            {
                float y = slot == 1 ? 0.55f : 0.44f;
                float width = slot == 1 ? 0.07f : 0.15f;
                Shape(PrimitiveType.Sphere, item, new Vector3(-0.065f, y, 0.22f), new Vector3(width, 0.055f, 0.05f), cyan);
                Shape(PrimitiveType.Sphere, item, new Vector3(0.065f, y, 0.22f), new Vector3(width, 0.055f, 0.05f), cyan);
            }
        }
        return courier;
    }

    private void ApplyLook(int robot, Transform[,] items)
    {
        paint[robot].color = profile.Paint(robot);
        for (int slot = 0; slot < 3; slot++)
        {
            int style = profile.Styles[robot, slot];
            Transform item = items[robot, slot];
            item.gameObject.SetActive(style > 0);
            item.localScale = new Vector3(1 + 0.10f * (style % 3), 1 + 0.14f * (style / 2), 1);
            Material tone = style % 3 == 1 ? cyan : style % 3 == 2 ? amber : pale;
            foreach (Transform child in item)
                SetColor(child, slot == 2 && style % 3 == 1 ? dark : tone);
        }
    }

    public RenderTexture Preview(int robot)
    {
        if (previewCamera == null)
        {
            var studio = new GameObject("Robot Workshop preview").transform;
            studio.SetParent(root, false);
            previewTexture = new RenderTexture(384, 288, 24) { antiAliasing = 2 };
            var cameraObject = new GameObject("Workshop camera");
            cameraObject.transform.SetParent(studio, false);
            previewCamera = cameraObject.AddComponent<Camera>();
            previewCamera.enabled = false;
            previewCamera.clearFlags = CameraClearFlags.SolidColor;
            previewCamera.backgroundColor = new Color32(18, 34, 50, 255);
            previewCamera.cullingMask = 1 << PreviewLayer;
            previewCamera.orthographic = true;
            previewCamera.orthographicSize = 0.61f;
            previewCamera.targetTexture = previewTexture;
            previewCamera.transform.position = new Vector3(0.1f, 0.82f, 2.1f);
            previewCamera.transform.LookAt(new Vector3(0, 0.45f, 0));
            previewBots = new Transform[2];
            for (int index = 0; index < previewBots.Length; index++)
            {
                previewBots[index] = MakeRobot(studio, index, previewWheels, previewCosmetics);
                foreach (Transform part in previewBots[index].GetComponentsInChildren<Transform>(true))
                    part.gameObject.layer = PreviewLayer;
                foreach (Renderer part in previewBots[index].GetComponentsInChildren<Renderer>(true))
                    part.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                for (int side = 0; side < 2; side++)
                    previewWheels[index, side].localRotation = Quaternion.Euler(0, 0, 90);
            }
        }

        for (int index = 0; index < previewBots.Length; index++)
            previewBots[index].gameObject.SetActive(index == robot);
        ApplyLook(robot, previewCosmetics);
        previewBots[robot].rotation = Quaternion.Euler(0, Mathf.Sin(Time.unscaledTime * 0.8f) * 27, 0);
        previewCamera.Render();
        return previewTexture;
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

    private static Texture2D MakePlate()
    {
        const int size = 64;
        var texture = new Texture2D(size, size, TextureFormat.RGB24, true);
        texture.wrapMode = TextureWrapMode.Repeat;
        texture.filterMode = FilterMode.Trilinear;
        texture.anisoLevel = 4;
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            int edge = Mathf.Min(Mathf.Min(x, size - 1 - x), Mathf.Min(y, size - 1 - y));
            float noise = Mathf.PerlinNoise(x * 0.31f, y * 0.04f) * 0.14f;
            float value = edge < 2 ? 0.30f : edge == 2 ? 0.94f : 0.64f + noise;
            bool bolt = (x < 8 || x >= size - 8) && (y < 8 || y >= size - 8) && edge >= 4 && edge <= 6;
            if (bolt)
                value = 0.37f;
            texture.SetPixel(x, y, new Color(value, value, value));
        }
        texture.Apply(true, true);
        return texture;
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
