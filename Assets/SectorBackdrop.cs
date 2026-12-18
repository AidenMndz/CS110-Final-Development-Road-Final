using UnityEngine;

internal sealed class SectorBackdrop
{
    private static readonly Color[] Nebula =
    {
        new Color(0.12f, 0.36f, 0.65f), new Color(0.55f, 0.19f, 0.51f),
        new Color(0.13f, 0.49f, 0.40f), new Color(0.63f, 0.22f, 0.11f)
    };
    private static readonly Color[] Planet =
    {
        new Color(0.24f, 0.52f, 0.78f), new Color(0.72f, 0.43f, 0.53f),
        new Color(0.37f, 0.67f, 0.59f), new Color(0.86f, 0.48f, 0.23f)
    };

    private readonly Mesh skyMesh;
    private readonly Transform panel;
    private readonly Material material;
    private readonly Texture2D[] textures = new Texture2D[4];
    private int section = -1;

    public SectorBackdrop(Camera camera)
    {
        var backdrop = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        backdrop.name = "Space through the station windows";
        Object.Destroy(backdrop.GetComponent<Collider>());
        panel = backdrop.transform;
        panel.localScale = Vector3.one * (camera.farClipPlane * 1.44f);
        var filter = backdrop.GetComponent<MeshFilter>();
        skyMesh = Object.Instantiate(filter.sharedMesh);
        int[] triangles = skyMesh.triangles;
        for (int i = 0; i < triangles.Length; i += 3)
            (triangles[i], triangles[i + 1]) = (triangles[i + 1], triangles[i]);
        skyMesh.triangles = triangles;
        filter.sharedMesh = skyMesh;
        var renderer = backdrop.GetComponent<MeshRenderer>();
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        Shader backdropShader = Resources.Load<Shader>("StationBackdrop");
        if (backdropShader == null)
            throw new System.InvalidOperationException("Missing Resources/StationBackdrop.shader");
        material = new Material(backdropShader);
        renderer.sharedMaterial = material;
    }

    public void Update(int level)
    {
        int next = (level - 1) / 5;
        if (section != next)
        {
            section = next;
            if (textures[section] == null)
                textures[section] = Draw(section);
            material.mainTexture = textures[section];
        }

    }

    public void Dispose()
    {
        Object.Destroy(panel.gameObject);
        Object.Destroy(material);
        Object.Destroy(skyMesh);
        foreach (Texture2D texture in textures)
        {
            if (texture != null)
                Object.Destroy(texture);
        }
    }

    private static Texture2D Draw(int theme)
    {
        const int width = 960;
        const int height = 540;
        var pixels = new Color32[width * height];
        var random = new System.Random(theme * 111 + 73);
        float planetX = theme % 2 == 0 ? 0.83f : 0.15f;
        float planetY = theme < 2 ? 0.48f : 0.39f;
        float radius = theme == 3 ? 0.23f : 0.16f;
        var baseline = new Color(0.024f, 0.04f, 0.078f);

        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            float u = (float)x / width;
            float v = (float)y / height;
            float cloud = Mathf.PerlinNoise(u * 3.1f + theme * 7, v * 4.3f);
            float band = Mathf.Exp(-9 * Mathf.Abs(v - (0.27f + u * 0.46f) + (cloud - 0.5f) * 0.38f));
            Color color = baseline + Nebula[theme] * (band * cloud * 0.54f);
            float dx = (u - planetX) * width / height / radius;
            float dy = (v - planetY) / radius;
            float rr = dx * dx + dy * dy;
            if (rr < 1)
            {
                float z = Mathf.Sqrt(1 - rr);
                float light = Mathf.Clamp01(-dx * 0.56f + dy * 0.42f + z * 0.69f);
                float bands = 0.83f + 0.17f * Mathf.Sin(dy * (theme == 2 ? 25 : 12) + cloud * 5);
                color = Planet[theme] * ((0.15f + light * 0.85f) * bands) + Nebula[theme] * (1 - z) * 0.23f;
            }
            else
            {
                color += Nebula[theme] * Mathf.Exp(-15 * (rr - 1)) * 0.36f;
            }

            if (theme == 2)
            {
                float ringY = (dy + dx * 0.25f) * 4.1f;
                float ring = dx * dx + ringY * ringY;
                if (ring > 1.39f && ring < 3.05f && (rr >= 1 || ringY < 0))
                    color = Color.Lerp(color, new Color(0.49f, 0.66f, 0.65f), 0.44f + 0.14f * Mathf.Sin(ring * 29));
            }

            pixels[y * width + x] = color;
        }

        for (int star = 0; star < 660; star++)
        {
            int x = random.Next(3, width - 3);
            int y = random.Next(3, height - 3);
            float dx = ((float)x / width - planetX) * width / height / radius;
            float dy = ((float)y / height - planetY) / radius;
            if (dx * dx + dy * dy < 1.09f)
                continue;
            float glow = 0.18f + (float)random.NextDouble() * 0.68f;
            var light = new Color(glow * 0.79f, glow * 0.88f, glow);
            int index = y * width + x;
            pixels[index] = (Color)pixels[index] + light;
            if (star % 21 == 0)
            {
                pixels[index - 1] = (Color)pixels[index - 1] + light * 0.24f;
                pixels[index + 1] = (Color)pixels[index + 1] + light * 0.24f;
                pixels[index - width] = (Color)pixels[index - width] + light * 0.24f;
                pixels[index + width] = (Color)pixels[index + width] + light * 0.24f;
            }
        }

        var texture = new Texture2D(width, height, TextureFormat.RGB24, false);
        texture.wrapModeU = TextureWrapMode.Repeat;
        texture.wrapModeV = TextureWrapMode.Clamp;
        texture.SetPixels32(pixels);
        texture.Apply(false, true);
        return texture;
    }
}
