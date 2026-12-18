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
    private readonly Texture2D plateNormal;
    private readonly Cubemap cabinReflection;
    private Transform[] remoteDoors;
    private Transform relayLamp;
    private Transform exitLamp;
    private Transform exitDoor;
    private Transform securityDoor;
    private Transform[] cells;
    private Transform[] switches;
    private Transform[] annex;
    private Transform[] pistons;
    private Material glass;
    private readonly Material pressureField;
    private readonly Material[] broadcasts = new Material[12];
    public static Vector3 DeckOffset(int deck) => deck == 0 ? Vector3.zero : new Vector3(0, deck * 2.15f, 3.25f);
    private int level;
    private Material sectorGlow;
    private Material sectorTrim;

    public OutpostFacility(Camera camera, EscapeBotProfile profile)
    {
        this.profile = profile;
        root = new GameObject("Relay Outpost Facility").transform;
        sectorGlow = Surface(Color.white, true);
        sectorTrim = Surface(Color.white);
        floor = Surface(new Color32(32, 49, 68, 255));
        seam = Surface(new Color32(71, 95, 120, 255));
        metal = Surface(new Color32(111, 141, 163, 255));
        pale = Surface(new Color32(214, 233, 244, 255));
        dark = Surface(new Color32(13, 25, 43, 255));
        cyan = Surface(new Color32(81, 239, 237, 255), true);
        amber = Surface(new Color32(255, 179, 74, 255), true);

        glass = new Material(Resources.Load<Shader>("StationGlazing"));
        for (int print = 0; print < broadcasts.Length; print++)
        {
            Texture2D ink = Resources.Load<Texture2D>("StationPosters/Broadcast" + print);
            Material poster = Surface(Color.white);
            poster.mainTexture = ink;
            poster.EnableKeyword("_EMISSION");
            poster.SetTexture("_EmissionMap", ink);
            poster.SetColor("_EmissionColor", Color.white * 0.45f);
            broadcasts[print] = poster;
        }

        // One continuous pressure envelope encloses both the berth and the elevated annex.
        pressureField = new Material(Resources.Load<Shader>("PressureEnvelope"));
        Transform dome = Shape(PrimitiveType.Sphere, root, new Vector3(0,-0.50f,1.6f),
            new Vector3(26,21,23),pressureField);
        dome.name = "Station atmospheric envelope";
        var membrane = dome.GetComponent<MeshRenderer>();
        membrane.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        membrane.receiveShadows = false;

        plateTexture = MakePlate(out plateNormal);
        floor.mainTexture = plateTexture;
        floor.mainTextureScale = new UnityEngine.Vector2(15, 6);
        metal.mainTexture = plateTexture;
        foreach (Material panel in new[] { floor, metal })
        {
            panel.SetTexture("_BumpMap",plateNormal);
            panel.EnableKeyword("_NORMALMAP");
        }
        floor.SetTextureScale("_BumpMap",floor.mainTextureScale);
        floor.SetFloat("_Metallic",0.36f);
        metal.SetFloat("_Metallic",0.72f);
        metal.SetFloat("_Glossiness",0.52f);
        seam.SetFloat("_Metallic",0.62f);
        for (int robot = 0; robot < 2; robot++)
        {
            paint[robot] = Surface(profile.Paint(robot));
            paint[robot].SetFloat("_Metallic",0.35f);
            paint[robot].SetFloat("_Glossiness",0.72f);
        }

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
        sunlight.intensity = 0.94f;
        sunlight.color = new Color(0.87f,0.93f,1f);
        sunlight.shadowStrength = 0.64f;
        sunlight.shadows = LightShadows.Soft;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.54f,0.62f,0.74f);
        RenderSettings.ambientEquatorColor = new Color(0.34f,0.39f,0.44f);
        RenderSettings.ambientGroundColor = new Color(0.17f,0.19f,0.23f);
        cabinReflection = CabinReflection();
        RenderSettings.defaultReflectionMode = UnityEngine.Rendering.DefaultReflectionMode.Custom;
        RenderSettings.customReflectionTexture = cabinReflection;
        for (int bay=0;bay<3;bay++)
        {
            var lamp = new GameObject("Service luminaire").AddComponent<Light>();
            lamp.transform.SetParent(root,false);
            lamp.transform.localPosition = new Vector3(-5.4f+bay*5.4f,2.65f,0.4f);
            lamp.type = LightType.Point;
            lamp.range = 5.6f;
            lamp.intensity = 1.6f;
            lamp.color = bay==1 ? new Color(0.76f,0.89f,1) : new Color(1,0.84f,0.67f);
            Cube(root,lamp.transform.position+Vector3.up*0.12f,new Vector3(1.35f,0.07f,0.22f),pale);
        }
    }

    public static Vector3 LiftOffset(Delivery game)
    {
        float t = game.LiftProgress;
        float arc = Mathf.Sin(t * Mathf.PI);
        return Vector3.Lerp(DeckOffset(game.LiftFrom),DeckOffset(game.Deck),Mathf.SmoothStep(0,1,t))
            + Vector3.up * (arc*arc*0.85f);
    }

    private Transform[] podButtons;
    public void Update(Delivery game)
    {
        if (level != game.Level.Number)
            Build(game);

        for (int deck = 1; deck < annex.Length; deck++) annex[deck].gameObject.SetActive(game.Deck == 0 || deck <= game.Deck);
        for (int robot = 0; robot < couriers.Length; robot++)
        {
            Transform courier = couriers[robot];
            Vector3 position = At(game.RobotPosition(robot), game.RobotHeight(robot));
            if (robot == 0) position += LiftOffset(game);
            pistons[robot].localPosition = new Vector3(0, 0.11f - Mathf.Min(game.RobotHeight(robot) + (robot == 0 ? Mathf.Sin(game.LiftProgress*Mathf.PI)*0.32f : 0), 0.34f), 0);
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
        for (int i=0;i<podButtons.Length;i++)
            SetColor(podButtons[i],game.PodOnline || i==game.NextButton ? cyan : dark);
        for (int door = 0; door < remoteDoors.Length; door++)
            remoteDoors[door].gameObject.SetActive(!game.RemoteOpen(door));
        SetColor(relayLamp, game.GateOpen ? cyan : amber);
        SetColor(exitLamp, game.GateOpen ? cyan : amber);
        exitDoor.gameObject.SetActive(!game.GateOpen);
        if (securityDoor != null)
            securityDoor.gameObject.SetActive(!game.SecurityOpen);

        for (int index = 0; index < cells.Length; index++)
        {
            cells[index].gameObject.SetActive(!game.CellCollected(index) && (!game.SatelliteCell(index) || game.PodOnline));
            cells[index].position = At(game.CellPosition(index), 0.42f + Mathf.Sin(Time.time * 2.6f + index) * 0.12f) + (game.SatelliteCell(index) ? DeckOffset(1) : Vector3.zero);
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
        Object.Destroy(plateNormal);
        Object.Destroy(cabinReflection);
        Object.Destroy(glass);
        Object.Destroy(pressureField);
        foreach (Material poster in broadcasts) Object.Destroy(poster);
        Object.Destroy(sectorGlow);
        Object.Destroy(sectorTrim);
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
        float hue = Mathf.Repeat(0.57f + level * 0.382f, 1f);
        Color accent = Color.HSVToRGB(hue, 0.62f, 1f);
        sectorGlow.color = accent;
        sectorGlow.SetColor("_EmissionColor", accent * 0.72f);
        sectorTrim.color = Color.HSVToRGB(hue, 0.52f, 0.42f);
        floor.color = Color.Lerp(new Color32(33, 47, 64, 255), accent, 0.12f);

        Cube(sector, At(new Vector2(400, 265), -0.25f), new Vector3(15.1f, 0.45f, 6.3f), floor);
        for (int x = 40; x < 775; x += 80)
            Cube(sector, At(new Vector2(x, 265), -0.018f), new Vector3(0.025f, 0.02f, 6.2f), seam);
        for (int y = 125; y < 421; y += 80)
            Cube(sector, At(new Vector2(400, y), -0.018f), new Vector3(15f, 0.02f, 0.025f), seam);

        AddStationShell(game.Level.Number);
        AddSectorScenery(game.Level.Number);
        BuildHabitat(game);
        BuildOrbitalGardens(game);
        pistons = new Transform[game.Level.Twin ? 2 : 1];

        foreach (Barrier wall in game.Level.Walls)
            if (game.Level.Twin)
            {
                Vector3 center = At(new Vector2(400,260), 0.69f);
                Cube(sector, center, new Vector3(15,1.38f,0.06f),glass);
                for (int post = -7; post <= 7; post += 2)
                    Cube(sector, new Vector3(post,0.71f,center.z),new Vector3(0.06f,1.42f,0.09f),metal);
                Cube(sector, center + Vector3.up * 0.71f,new Vector3(15,0.06f,0.09f),metal);
            }
            else Wall(wall, metal);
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
            Vector3 point = At(game.CellPosition(index), 0.03f) + (game.SatelliteCell(index) ? DeckOffset(1) : Vector3.zero);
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

    private void AddSectorScenery(int number)
    {
        // Structures sit beyond the play area. The level model handles collision inside it.
        int chapter = (number - 1) / 5;
        int layout = (number - 1) % 5;
        float side = number % 2 == 0 ? -1 : 1;
        for (int bay = 0; bay < 5; bay++)
        {
            float x = -6.35f + bay * 3.02f + layout * 0.14f;
            float z = side * (3.6f + 0.17f * ((bay + layout) % 3));
            float height = 0.66f + 0.19f * ((bay * 2 + layout) % 5);
            Vector3 basePoint = new Vector3(x, 0, z);
            Cube(sector, basePoint + Vector3.up * 0.05f, new Vector3(0.92f, 0.24f, 0.62f), dark);
            switch (chapter)
            {
                case 0:
                    for (int row = 0; row < 2 + (bay + layout) % 3; row++)
                    {
                        Vector3 shelf = basePoint + Vector3.up * (0.28f + row * 0.31f);
                        Cube(sector, shelf, new Vector3(0.84f, 0.27f, 0.54f), sectorTrim);
                        Cube(sector, shelf - Vector3.forward * side * 0.28f, new Vector3(0.65f, 0.045f, 0.025f), sectorGlow);
                    }
                    break;
                case 1:
                    Shape(PrimitiveType.Cylinder, sector, basePoint + Vector3.up * (height * 0.5f),
                        new Vector3(0.56f, height * 0.5f, 0.56f), sectorTrim);
                    Shape(PrimitiveType.Sphere, sector, basePoint + Vector3.up * (height + 0.12f),
                        new Vector3(0.42f, 0.38f, 0.42f), sectorGlow);
                    break;
                case 2:
                    for (int post = -1; post <= 1; post += 2)
                        Cube(sector, basePoint + new Vector3(post * 0.34f, height * 0.5f, 0),
                            new Vector3(0.16f, height, 0.22f), sectorTrim);
                    Cube(sector, basePoint + Vector3.up * height, new Vector3(0.88f, 0.18f, 0.34f), sectorGlow);
                    break;
                default:
                    Transform antenna = Cube(sector, basePoint + Vector3.up * height,
                        new Vector3(0.19f, height * 2, 0.19f), sectorTrim);
                    antenna.Rotate(0, 0, (bay % 2 == 0 ? -1 : 1) * (8 + layout * 5));
                    Cube(sector, basePoint + Vector3.up * (height * 1.6f), new Vector3(0.55f, 0.13f, 0.28f), sectorGlow);
                    break;
            }
            for (int stripe = 0; stripe <= layout; stripe++)
                Cube(sector, new Vector3(x - 0.44f + stripe * 0.19f, 0.005f, side * 2.96f),
                    new Vector3(0.12f, 0.035f, 0.16f), sectorGlow);
        }
        for (int run = 0; run < chapter + 1; run++)
            Cube(sector, new Vector3(0, -0.31f - run * 0.19f, -side * 3.43f),
                new Vector3(13.4f - layout * 0.62f, 0.085f, 0.14f), run == 0 ? sectorGlow : sectorTrim);
    }

    private void Letter(Transform parent, Vector3 point, string words, float size)
    {
        var label = new GameObject("Printed lettering").AddComponent<TextMesh>();
        label.transform.SetParent(parent, false);
        label.transform.localPosition = point;
        label.anchor = TextAnchor.MiddleCenter;
        label.alignment = TextAlignment.Center;
        label.fontSize = 64;
        label.characterSize = size;
        label.text = words;
        label.color = new Color32(248,230,191,255);
    }

    // Inward-facing hull panels let the orbit and overhead cameras see through
    // the near exterior while showing the sealed cabin from inside.
    private Transform HullPanel(Transform parent, Vector3 center, float width, float height,
        Quaternion rotation, Material surface)
    {
        Transform panel = Shape(PrimitiveType.Quad, parent, center,
            new Vector3(width, height, 1), surface);
        panel.rotation = rotation;
        return panel;
    }

    private void EncloseCabin(Transform room, Vector3 center, float width, float depth, float height, bool westHatch = false)
    {
        HullPanel(room, center + Vector3.up * height, width, depth,
            Quaternion.Euler(-90, 0, 0), metal);
        HullPanel(room, center + new Vector3(0, height / 2, -depth / 2),
            width, height, Quaternion.Euler(0, 180, 0), dark);
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 end = center + Vector3.right * (side * width / 2);
            Quaternion facing = Quaternion.Euler(0, side * 90, 0);
            if (side < 0 && westHatch)
            {
                float flank = (depth - 1.4f) / 2;
                for (int jamb = -1; jamb <= 1; jamb += 2)
                    HullPanel(room,end + new Vector3(0,height/2,jamb*(depth-flank)/2),
                        flank,height,facing,metal);
                HullPanel(room,end + Vector3.up*(height-0.11f),1.4f,0.22f,facing,cyan);
                continue;
            }
            float sill = height * 0.26f;
            HullPanel(room, end + Vector3.up * sill / 2, depth, sill, facing, metal);
            HullPanel(room, end + Vector3.up * (height - sill / 2), depth, sill, facing, metal);
            HullPanel(room, end + Vector3.up * height / 2, depth, height - 2 * sill, facing, glass);
            for (int frame = -2; frame <= 2; frame++)
                HullPanel(room, end + new Vector3(-side * 0.014f, height / 2, depth * frame / 4),
                    0.085f, height, facing, metal);
        }
        for (int rib = -2; rib <= 2; rib++)
        {
            float x = width * rib / 5;
            HullPanel(room, center + new Vector3(x,height - 0.025f,0),0.15f,depth,
                Quaternion.Euler(-90,0,0),dark);
            HullPanel(room, center + new Vector3(x,height - 0.038f,0),0.055f,depth * 0.77f,
                Quaternion.Euler(-90,0,0),pale);
        }
    }

    private void BuildHabitat(Delivery game)
    {
        EncloseCabin(sector,Vector3.zero,15.45f,6.65f,2.90f);
        Cube(sector,new Vector3(0,1.45f,3.32f),new Vector3(15.4f,2.9f,0.12f),dark);
        for (int bay = 0; bay < 6; bay++)
        {
            float x = -6.35f + bay * 2.5f;
            Cube(sector,new Vector3(x,1.52f,3.23f),new Vector3(2.12f,1.45f,0.08f),sectorTrim);
            Cube(sector,new Vector3(x,2.17f,3.16f),new Vector3(1.93f,0.045f,0.04f),sectorGlow);
            Shape(PrimitiveType.Quad, sector, new Vector3(x,1.49f,3.175f),
                new Vector3(1.89f,1.29f,1), broadcasts[(bay * 5 + level * 7) % broadcasts.Length]);
            Quaternion inward = Quaternion.Euler(0,180,0);
            HullPanel(sector,new Vector3(x,1.52f,-3.30f),2.12f,1.45f,inward,sectorTrim);
            HullPanel(sector,new Vector3(x,1.52f,-3.28f),1.89f,1.29f,inward,
                broadcasts[((bay + 6) * 5 + level * 7) % broadcasts.Length]);
        }
        annex = new Transform[game.TopDeck + 1];
        Cube(sector,At(game.Lift,0.035f),new Vector3(0.92f,0.07f,0.92f),sectorGlow);
        for (int deck = 1; deck <= game.TopDeck; deck++)
        {
            Transform room = new GameObject(deck == 1 ? "Crew mess" : "Observation office").transform;
            room.SetParent(sector,false);
            annex[deck] = room;
            Vector3 center = At(new Vector2(212,180),-0.11f);
            EncloseCabin(room, center + Vector3.up * 0.11f,7.65f,2.75f,1.9f,deck == 1);
            Cube(room,center,new Vector3(7.65f,0.22f,2.75f),floor);
            Cube(room,center + new Vector3(0,0.94f,1.38f),new Vector3(7.65f,1.9f,0.14f),sectorTrim);
            Cube(room,At(game.Lift,0.04f),new Vector3(0.92f,0.08f,0.92f),sectorGlow);
            for(int seat=0;seat<3;seat++)
            {
                Vector3 at = center + new Vector3(-1.4f+seat*1.2f,0.36f,0.91f);
                Cube(room,at,new Vector3(0.67f,0.17f,0.44f),metal);
                Cube(room,at+Vector3.up*0.17f+Vector3.forward*0.18f,new Vector3(0.67f,0.34f,0.08f),dark);
            }
            Vector3 desk = At(game.Desk,0.34f);
            Cube(room,desk,new Vector3(0.95f,0.12f,0.56f),metal);
            Cube(room,desk-Vector3.up*0.17f,new Vector3(0.22f,0.34f,0.32f),dark);
            Cube(room,desk+Vector3.up*0.072f,new Vector3(0.34f,0.015f,0.22f),pale).Rotate(0,17,0);
            Shape(PrimitiveType.Cylinder,room,desk+new Vector3(0.31f,0.15f,0),new Vector3(0.13f,0.09f,0.13f),amber);
            Letter(room,center+new Vector3(0,1.31f,1.28f),deck==1?"MESS  /  SHIFT BREAK":"OBSERVATION  /  HUMAN FACTORS",0.055f);
            room.position = DeckOffset(deck);
        }
    }

    private void Skybridge(Vector3 start, Vector3 end, bool sealedRoute)
    {
        Vector3 span = end - start;
        Quaternion along = Quaternion.LookRotation(span);
        Vector3 across = along * Vector3.right;
        Vector3 middle = (start + end) / 2;
        Cube(sector,middle - Vector3.up * 0.11f,new Vector3(1.42f,0.22f,span.magnitude),floor).rotation = along;
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 edge = middle + across * side * 0.70f;
            Cube(sector,edge + Vector3.up*0.83f,new Vector3(0.04f,1.66f,span.magnitude),glass).rotation = along;
            Cube(sector,edge + Vector3.up*0.14f,new Vector3(0.06f,0.05f,span.magnitude),sealedRoute ? amber : cyan).rotation = along;
        }
        Cube(sector,middle + Vector3.up*1.68f,new Vector3(1.44f,0.04f,span.magnitude),glass).rotation = along;
        if (sealedRoute)
        {
            Vector3 hatch = start + span.normalized * 0.18f;
            Cube(sector,hatch + Vector3.up*0.77f,new Vector3(1.44f,1.54f,0.16f),metal).rotation = along;
            for (int stripe = -1; stripe <= 1; stripe++)
                Cube(sector,hatch + Vector3.up*(0.8f+stripe*0.28f)-span.normalized*0.10f,
                    new Vector3(1.24f,0.09f,0.04f),amber).rotation = along;
        }
    }

    private void BuildOrbitalGardens(Delivery game)
    {
        Vector3 garden = At(game.SatelliteCenter,0) + DeckOffset(1);
        podButtons = new Transform[game.ButtonCount];
        for (int i=0;i<podButtons.Length;i++)
        {
            Vector3 pad = At(game.PodPoint(i),0.12f) + DeckOffset(1);
            Cube(sector,pad,new Vector3(0.42f,0.24f,0.38f),metal);
            podButtons[i] = Cube(sector,pad+Vector3.up*0.15f,new Vector3(0.32f,0.08f,0.28f),cyan);
        }
        Letter(sector,garden+new Vector3(0,1.12f,1.52f),game.Satellite.ToUpperInvariant(),0.043f);
        Vector3[] centers = {garden, garden + new Vector3(-6,0,9), garden + new Vector3(7,0,14),
            garden + new Vector3(-12,0,-5)};
        for (int i = 0; i < centers.Length; i++)
        {
            Vector3 c = centers[i];
            float radius = i == 0 ? 2.36f : 2.6f + i*0.33f;
            Shape(PrimitiveType.Cylinder,sector,c-Vector3.up*0.22f,new Vector3(radius*2,0.22f,radius*2),metal);
            Shape(PrimitiveType.Sphere,sector,c,new Vector3(radius*2,radius*2,radius*2),pressureField);
            Shape(PrimitiveType.Cylinder,sector,c-Vector3.up*0.5f,new Vector3(radius*1.68f,0.10f,radius*1.68f),i%2 == 0 ? cyan : amber);
            if (i == 0)
            {
                Cube(sector,c+Vector3.up*0.32f,new Vector3(0.58f,0.64f,0.33f),dark);
                Cube(sector,c+Vector3.up*0.66f,new Vector3(0.51f,0.05f,0.29f),cyan);
            }
            for (int bed = 0; bed < 5; bed++)
            {
                float a = 1.1f + bed*0.76f;
                Vector3 plot = c + new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*(radius-0.35f);
                Cube(sector,plot+Vector3.up*0.10f,new Vector3(0.48f,0.2f,0.48f),dark);
                if (i == 0)
                {
                    // The fittings identify the pod even when its register is out of view.
                    float height = 0.42f + ((level+bed)%4)*0.13f;
                    switch ((level-1)%5)
                    {
                        case 0:
                            for (int leaf=0;leaf<3;leaf++)
                                Shape(PrimitiveType.Sphere,sector,plot+new Vector3((leaf-1)*0.12f,height/2+0.12f,0),new Vector3(0.18f,height,0.24f),sectorTrim).Rotate(0,0,(leaf-1)*24);
                            break;
                        case 1:
                            Shape(PrimitiveType.Capsule,sector,plot+Vector3.up*0.48f,new Vector3(0.32f,height,0.32f),glass);
                            Shape(PrimitiveType.Sphere,sector,plot+Vector3.up*0.48f,Vector3.one*0.21f,cyan);
                            break;
                        case 2:
                            Cube(sector,plot+Vector3.up*height,new Vector3(0.075f,height*2,0.075f),metal);
                            Cube(sector,plot+Vector3.up*height*2,new Vector3(0.65f,0.07f,0.12f),sectorGlow).Rotate(0,level*17,0);
                            break;
                        case 3:
                            for (int ring=0;ring<4;ring++)
                                Shape(PrimitiveType.Cylinder,sector,plot+Vector3.up*(0.22f+ring*0.15f),new Vector3(0.45f,0.06f,0.45f),ring%2==0?metal:amber);
                            break;
                        default:
                            Shape(PrimitiveType.Sphere,sector,plot+Vector3.up*height,new Vector3(0.64f,0.15f,0.64f),pale).Rotate(34,0,0);
                            Cube(sector,plot+Vector3.up*height/2,new Vector3(0.09f,height,0.09f),metal);
                            break;
                    }
                }
                else if (i <= 1)
                    Shape(PrimitiveType.Sphere,sector,plot+Vector3.up*0.38f,new Vector3(0.29f,0.66f,0.33f),sectorGlow);
                else
                    Cube(sector,plot+Vector3.up*0.57f,new Vector3(0.18f,1.14f,0.22f),pale);
            }
            if (i > 0)
            {
                Vector3 dir = (c-garden).normalized;
                Skybridge(garden+dir*2.18f,c-dir*(radius-0.12f),true);
            }
        }
        Skybridge(At(new Vector2(21,180),0)+DeckOffset(1),garden+Vector3.right*2.14f,false);
    }

    private Transform MakeRobot(Transform parent, int robot, Transform[,] axles, Transform[,] items)
    {
        Material trim = robot == 0 ? cyan : amber;
        Transform courier = new GameObject(robot == 0 ? "Atlas" : "Ember").transform;
        courier.SetParent(parent, false);
        Shape(PrimitiveType.Sphere, courier, new Vector3(0, 0.26f, 0), new Vector3(0.52f, 0.44f, 0.42f), paint[robot]);
        Shape(PrimitiveType.Sphere, courier, new Vector3(0, 0.50f, 0.025f), new Vector3(0.42f, 0.33f, 0.36f), dark);
        Shape(PrimitiveType.Sphere, courier, new Vector3(0, 0.53f, 0.17f), new Vector3(0.29f, 0.12f, 0.10f), trim);
        Transform piston = Shape(PrimitiveType.Cylinder,courier,new Vector3(0,0.11f,0),new Vector3(0.10f,0.10f,0.10f),metal);
        Shape(PrimitiveType.Cylinder,piston,new Vector3(0,0.035f,0),new Vector3(0.20f,0.025f,0.20f),trim);
        if (parent == sector) pistons[robot] = piston;
        for (int side = -1; side <= 1; side += 2)
        {
            Cube(courier,new Vector3(side*0.21f,0.35f,0),new Vector3(0.13f,0.16f,0.32f),metal);
            Cube(courier,new Vector3(side*0.082f,0.53f,0.219f),new Vector3(robot==0?0.055f:0.085f,0.055f,0.016f),pale);
        }
        Cube(courier,new Vector3(robot==0?-0.17f:0.17f,0.64f,-0.06f),new Vector3(0.032f,robot==0?0.21f:0.14f,0.033f),metal);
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
            for (int design=0;design<3;design++)
            {
                Transform kit = new GameObject("Fitting " + design).transform;
                kit.SetParent(item,false);
                if (slot == 0)
                {
                    Shape(PrimitiveType.Sphere,kit,new Vector3(0,0.602f,0.018f),new Vector3(0.40f,0.15f,0.34f),metal);
                    if (design == 0)
                        Cube(kit,new Vector3(0,0.618f,0.175f),new Vector3(0.38f,0.031f,0.19f),trim);
                    else if (design == 1)
                        Shape(PrimitiveType.Sphere,kit,new Vector3(0,0.644f,0.145f),new Vector3(0.12f,0.12f,0.09f),pale);
                    else
                        Cube(kit,new Vector3(0,0.677f,0),new Vector3(0.05f,0.12f,0.29f),trim);
                }
                else if (slot == 1)
                {
                    Cube(kit,new Vector3(0,0.522f,0.167f),new Vector3(0.35f,0.058f,0.088f),metal);
                    for(int eye=0;eye<(design==1?1:2);eye++)
                        Shape(design==2?PrimitiveType.Cube:PrimitiveType.Sphere,kit,
                            new Vector3(design==1?0:eye*0.16f-0.08f,0.53f,0.212f),
                            new Vector3(design==1?0.22f:0.134f,design==2?0.056f:0.11f,0.058f),trim);
                }
                else
                {
                    Cube(kit,new Vector3(0,0.435f,0.174f),new Vector3(0.23f,0.064f,0.08f),dark);
                    for(int vent=0;vent<design+2;vent++)
                        Cube(kit,new Vector3((vent-(design+1)*0.5f)*0.054f,0.435f,0.204f),
                            new Vector3(0.035f,0.056f+design*0.012f,0.036f),pale);
                }
            }
        }
        for(int side=-1;side<=1;side+=2)
        {
            Shape(PrimitiveType.Sphere,courier,new Vector3(side*0.247f,0.33f,0.04f),
                new Vector3(0.12f,robot==0?0.19f:0.14f,0.26f),paint[robot]);
            for(int vent=0;vent<3;vent++)
                Cube(courier,new Vector3(side*0.14f,0.245f+vent*0.042f,-0.163f),new Vector3(0.104f,0.018f,0.066f),metal);
            Shape(PrimitiveType.Cylinder,courier,new Vector3(side*0.318f,0.15f,0),
                new Vector3(0.15f,0.016f,0.15f),metal).Rotate(0,0,90);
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
            if (style == 0) continue;
            int selected = (style-1)%3;
            for(int variant=0;variant<item.childCount;variant++)
            {
                Transform kit = item.GetChild(variant);
                kit.gameObject.SetActive(variant==selected);
                if (variant==selected)
                    SetColor(kit.GetChild(0), style<=3 ? metal : style<=6 ? sectorTrim : pale);
            }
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

    private Transform rescueBay, visitor, shutter;
    private readonly Transform[] rescueBots = new Transform[2];
    private readonly Transform[] survivors = new Transform[4];
    private readonly Transform[] pulses = new Transform[2];

    public void StartRescue()
    {
        rescueBay = new GameObject("Finale - isolation bay").transform;
        rescueBay.SetParent(root,false);
        Cube(rescueBay,new Vector3(0,-0.12f,0),new Vector3(9,0.24f,6),floor);
        Cube(rescueBay,new Vector3(0,1.3f,2.9f),new Vector3(9,2.6f,0.12f),metal);
        for (int i=0;i<2;i++)
        {
            rescueBots[i]=Object.Instantiate(couriers[i],rescueBay);
            rescueBots[i].localScale=Vector3.one;
            pulses[i]=Shape(PrimitiveType.Sphere,rescueBay,Vector3.zero,Vector3.one*0.16f,i==0?cyan:amber);
        }
        visitor=new GameObject("Visitor").transform;
        visitor.SetParent(rescueBay,false);
        Shape(PrimitiveType.Capsule,visitor,new Vector3(0,0.62f,0),new Vector3(0.33f,0.64f,0.31f),sectorTrim);
        Shape(PrimitiveType.Sphere,visitor,new Vector3(0,1.22f,0),new Vector3(0.65f,0.41f,0.46f),sectorTrim);
        for (int side=-1;side<=1;side+=2)
        {
            Shape(PrimitiveType.Sphere,visitor,new Vector3(side*0.18f,1.23f,-0.18f),new Vector3(0.16f,0.11f,0.07f),cyan);
            Shape(PrimitiveType.Capsule,visitor,new Vector3(side*0.24f,0.58f,0),new Vector3(0.09f,0.35f,0.09f),dark).Rotate(0,0,side*16);
        }
        shutter=Cube(rescueBay,new Vector3(2.2f,0.8f,0.6f),new Vector3(2.8f,1.6f,0.08f),glass);
        for (int i=0;i<survivors.Length;i++)
        {
            Transform person=new GameObject("Rescued crew").transform;
            person.SetParent(rescueBay,false);
            survivors[i]=person;
            Shape(PrimitiveType.Capsule,person,new Vector3(0,0.62f,0),new Vector3(0.31f,0.38f,0.22f),i%2==0?pale:metal);
            Shape(PrimitiveType.Sphere,person,new Vector3(0,1.14f,0),Vector3.one*0.31f,pale);
            Cube(person,new Vector3(0,1.15f,-0.135f),new Vector3(0.22f,0.09f,0.05f),dark);
            for (int side=-1;side<=1;side+=2)
                Shape(PrimitiveType.Capsule,person,new Vector3(side*0.085f,0.25f,0),new Vector3(0.12f,0.24f,0.14f),dark);
        }
        Letter(rescueBay,new Vector3(2.15f,1.86f,2.79f),"ISOLATION  /  HUMAN TRIALS",0.045f);
        rescueBay.position=new Vector3(0,32,0);
    }

    public void ShowRescue(Camera camera,float age)
    {
        float fall=Mathf.SmoothStep(0,1,Mathf.InverseLerp(4.45f,5.65f,age));
        visitor.localPosition=new Vector3(-0.1f,0,0.24f);
        visitor.localRotation=Quaternion.Euler(0,0,fall*88);
        for (int i=0;i<2;i++)
        {
            Vector3 start=new Vector3(-3.6f,0,-1.1f+i*1.65f);
            Vector3 stop=start+Vector3.right*1.65f;
            rescueBots[i].localPosition=Vector3.Lerp(start,stop,Mathf.SmoothStep(0,1,age/2.8f));
            rescueBots[i].localRotation=Quaternion.LookRotation(visitor.localPosition-rescueBots[i].localPosition);
            float shot=(age-3.75f-i*0.16f)/0.55f;
            pulses[i].gameObject.SetActive(shot>=0 && shot<=1);
            pulses[i].localPosition=Vector3.Lerp(stop+Vector3.up*0.48f,visitor.localPosition+Vector3.up*0.6f,shot);
        }
        shutter.localPosition=new Vector3(2.2f,0.8f+1.75f*Mathf.SmoothStep(0,1,Mathf.InverseLerp(6,7,age)),0.6f);
        for(int i=0;i<survivors.Length;i++)
        {
            float walk=Mathf.InverseLerp(7+i*0.35f,10.7f+i*0.35f,age);
            survivors[i].localPosition=new Vector3(1.22f+i*0.61f,0.035f*Mathf.Abs(Mathf.Sin(walk*Mathf.PI*6)),1.37f-2.68f*walk);
        }
        camera.orthographic=false;
        Vector3 focus=age<3.5f?new Vector3(0.15f,0.68f,0):age<6?new Vector3(-0.55f,0.65f,0.2f):new Vector3(1.5f,0.72f,0);
        camera.transform.position=rescueBay.position+focus+new Vector3(-0.65f,age<3.5f?2.0f:1.05f,age<3.5f?-5.1f:-3.5f);
        camera.transform.LookAt(rescueBay.position+focus);
    }

    public void EndRescue()
    {
        if (rescueBay!=null) Object.Destroy(rescueBay.gameObject);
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

    private static Cubemap CabinReflection()
    {
        const int size=64;
        var cube=new Cubemap(size,TextureFormat.RGBA32,true);
        Vector3[] look={Vector3.right,Vector3.left,Vector3.up,Vector3.down,Vector3.forward,Vector3.back};
        Vector3[] horizontal={Vector3.back,Vector3.forward,Vector3.right,Vector3.right,Vector3.right,Vector3.left};
        for(int face=0;face<6;face++)
        {
            var colors=new Color[size*size];
            Vector3 vertical=Vector3.Cross(look[face],horizontal[face]);
            for(int y=0;y<size;y++)
            for(int x=0;x<size;x++)
            {
                Vector3 d=(look[face]+horizontal[face]*((2*x+1f)/size-1)+vertical*((2*y+1f)/size-1)).normalized;
                Color c=Color.Lerp(new Color(0.08f,0.10f,0.12f),new Color(0.37f,0.46f,0.56f),d.y*0.5f+0.5f);
                float strip=Mathf.Exp(-Mathf.Pow((d.y-0.70f)*13,2))*Mathf.Clamp01(2*Mathf.Abs(d.x));
                colors[y*size+x]=Color.Lerp(c,new Color(1f,0.93f,0.77f),strip);
            }
            cube.SetPixels(colors,(CubemapFace)face);
        }
        cube.Apply(true,true);
        return cube;
    }

    private static Texture2D MakePlate(out Texture2D normal)
    {
        const int size=256;
        var texture=new Texture2D(size,size,TextureFormat.RGB24,true);
        normal=new Texture2D(size,size,TextureFormat.RGBA32,true,true);
        foreach(var map in new[]{texture,normal})
        {
            map.wrapMode=TextureWrapMode.Repeat;
            map.filterMode=FilterMode.Trilinear;
            map.anisoLevel=8;
        }
        var height=new float[size*size];
        for(int y=0;y<size;y++)
        for(int x=0;x<size;x++)
        {
            int dx=Mathf.Min(x,size-1-x),dy=Mathf.Min(y,size-1-y);
            float rim=Mathf.SmoothStep(0,1,Mathf.Min(dx,dy)/4f);
            float screw=Mathf.Sqrt((dx-13)*(dx-13)+(dy-13)*(dy-13));
            float socket=1-Mathf.Clamp01(Mathf.Abs(screw-3.8f));
            float grain=Mathf.PerlinNoise(x*0.032f,y*0.87f);
            float groove=(screw<3.4f && Mathf.Abs(dx-dy)<1.6f)?1:0;
            height[y*size+x]=rim*0.75f-socket*0.4f-groove*0.63f+grain*0.06f;
            float shade=0.50f+rim*0.28f+grain*0.12f-socket*0.18f-groove*0.28f;
            texture.SetPixel(x,y,new Color(shade*0.96f,shade*0.98f,shade));
        }
        for(int y=0;y<size;y++)
        for(int x=0;x<size;x++)
        {
            float a=height[y*size+(x+size-1)%size]-height[y*size+(x+1)%size];
            float b=height[((y+size-1)%size)*size+x]-height[((y+1)%size)*size+x];
            Vector3 n=new Vector3(a,b,0.85f).normalized;
            normal.SetPixel(x,y,new Color(n.x*0.5f+0.5f,n.y*0.5f+0.5f,n.z*0.5f+0.5f,1));
        }
        texture.Apply(true,true);
        normal.Apply(true,true);
        return texture;
    }

    private static Material Surface(Color color, bool emissive = false)
    {
        // Shader.Find("Standard") can return null in a stripped standalone player.
        // Keeping this shader under Resources guarantees the runtime-created materials
        // can load it in both the editor and the built app.
        Shader shader = Resources.Load<Shader>("StationSurface");
        if (shader == null)
            throw new System.InvalidOperationException("Missing Resources/StationSurface.shader");
        var material = new Material(shader) { color = color };
        material.SetFloat("_Glossiness", 0.28f);
        if (emissive)
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * 0.62f);
        }

        return material;
    }
}
