using System.IO;
using UnityEditor;
using UnityEngine;

public static class TrailblazerCharacterCreator
{
    private const string CharacterFolder = "Assets/Characters";
    private const string MaterialsFolder = CharacterFolder + "/Trailblazer Materials";
    private const string PrefabPath = CharacterFolder + "/Trailblazer Character.prefab";

    [MenuItem("Tools/Character Creator/Create Trailblazer Character")]
    private static void CreateTrailblazerCharacter()
    {
        if (File.Exists(PrefabPath) &&
            !EditorUtility.DisplayDialog(
                "Replace character prefab?",
                "Trailblazer Character.prefab already exists. Replace it?",
                "Replace",
                "Cancel"))
        {
            return;
        }

        EnsureFolder(CharacterFolder);
        EnsureFolder(MaterialsFolder);
        var materials = CreateMaterials();

        var character = new GameObject("Trailblazer Character");
        Undo.RegisterCreatedObjectUndo(character, "Create Trailblazer Character");

        try
        {
            BuildCharacter(character.transform, materials);
            var prefab = PrefabUtility.SaveAsPrefabAsset(character, PrefabPath);
            if (prefab == null)
            {
                throw new IOException("Unity could not save the character prefab at " + PrefabPath);
            }

            Selection.activeGameObject = character;
            EditorGUIUtility.PingObject(prefab);
            Debug.Log("Created Trailblazer Character prefab at " + PrefabPath, prefab);
        }
        catch
        {
            Undo.DestroyObjectImmediate(character);
            throw;
        }
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path))
        {
            return;
        }

        var parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
        var folderName = Path.GetFileName(path);
        if (string.IsNullOrEmpty(parent) || !AssetDatabase.IsValidFolder(parent))
        {
            throw new DirectoryNotFoundException("Unity asset folder does not exist: " + parent);
        }

        AssetDatabase.CreateFolder(parent, folderName);
    }

    private static CharacterMaterials CreateMaterials()
    {
        return new CharacterMaterials
        {
            Skin = CreateMaterial("Skin", new Color(0.82f, 0.59f, 0.43f)),
            Hair = CreateMaterial("Chestnut Hair", new Color(0.19f, 0.075f, 0.045f)),
            HairHighlight = CreateMaterial("Hair Highlights", new Color(0.34f, 0.15f, 0.085f)),
            Hoodie = CreateMaterial("Terracotta Hoodie", new Color(0.48f, 0.16f, 0.12f)),
            HoodieDark = CreateMaterial("Hoodie Shadows", new Color(0.30f, 0.09f, 0.075f)),
            Shirt = CreateMaterial("Light Gray Shirt", new Color(0.72f, 0.75f, 0.74f)),
            Jeans = CreateMaterial("Gray Jeans", new Color(0.36f, 0.40f, 0.43f)),
            JeansStitch = CreateMaterial("Jeans Stitching", new Color(0.60f, 0.63f, 0.62f)),
            Belt = CreateMaterial("Leather Belt", new Color(0.24f, 0.12f, 0.07f)),
            Buckle = CreateMaterial("Belt Buckle", new Color(0.74f, 0.57f, 0.29f)),
            Boots = CreateMaterial("Brown Boots", new Color(0.22f, 0.12f, 0.085f)),
            BootDetail = CreateMaterial("Boot Details", new Color(0.42f, 0.25f, 0.16f)),
            Eye = CreateMaterial("Eyes", new Color(0.10f, 0.075f, 0.06f)),
            Mouth = CreateMaterial("Mouth", new Color(0.40f, 0.13f, 0.12f))
        };
    }

    private static Material CreateMaterial(string name, Color color)
    {
        var path = MaterialsFolder + "/" + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }

            if (shader == null)
            {
                throw new System.InvalidOperationException("No supported Unity material shader was found.");
            }

            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }

        material.name = name;
        if (material.HasProperty("_BaseColor"))
        {
            material.SetColor("_BaseColor", color);
        }

        if (material.HasProperty("_Color"))
        {
            material.SetColor("_Color", color);
        }

        EditorUtility.SetDirty(material);
        return material;
    }

    private static void BuildCharacter(Transform root, CharacterMaterials m)
    {
        var body = Group("Body", root);
        var head = Group("Head", root);
        var clothes = Group("Clothes", root);
        var details = Group("Details", root);

        // Core torso and neck.
        AddPrimitive(PrimitiveType.Capsule, "Torso", body, new Vector3(0f, 1.18f, 0f),
            new Vector3(0.25f, 0.34f, 0.17f), m.Hoodie);
        AddPrimitive(PrimitiveType.Capsule, "Neck", body, new Vector3(0f, 1.47f, 0.015f),
            new Vector3(0.085f, 0.12f, 0.08f), m.Skin);

        // Face and layered hair.
        AddPrimitive(PrimitiveType.Sphere, "Face", head, new Vector3(0f, 1.64f, 0.035f),
            new Vector3(0.19f, 0.245f, 0.17f), m.Skin);
        AddPrimitive(PrimitiveType.Sphere, "Hair Cap", head, new Vector3(0f, 1.76f, -0.035f),
            new Vector3(0.205f, 0.17f, 0.18f), m.Hair);
        AddPrimitive(PrimitiveType.Sphere, "Back Hair", head, new Vector3(0f, 1.55f, -0.11f),
            new Vector3(0.205f, 0.29f, 0.13f), m.Hair);
        AddSegment("Left Long Hair", head, new Vector3(-0.15f, 1.73f, -0.015f),
            new Vector3(-0.20f, 1.43f, -0.075f), 0.052f, m.Hair);
        AddSegment("Right Long Hair", head, new Vector3(0.15f, 1.73f, -0.015f),
            new Vector3(0.19f, 1.46f, -0.07f), 0.05f, m.Hair);
        AddPrimitive(PrimitiveType.Sphere, "Side Part", head, new Vector3(-0.075f, 1.78f, 0.103f),
            new Vector3(0.12f, 0.09f, 0.035f), m.HairHighlight);
        AddPrimitive(PrimitiveType.Sphere, "Left Eye", head, new Vector3(-0.068f, 1.66f, 0.193f),
            new Vector3(0.022f, 0.018f, 0.012f), m.Eye);
        AddPrimitive(PrimitiveType.Sphere, "Right Eye", head, new Vector3(0.068f, 1.66f, 0.193f),
            new Vector3(0.022f, 0.018f, 0.012f), m.Eye);
        AddPrimitive(PrimitiveType.Sphere, "Nose", head, new Vector3(0f, 1.615f, 0.205f),
            new Vector3(0.027f, 0.04f, 0.028f), m.Skin);
        AddPrimitive(PrimitiveType.Sphere, "Mouth", head, new Vector3(0f, 1.565f, 0.194f),
            new Vector3(0.035f, 0.009f, 0.009f), m.Mouth);
        AddPrimitive(PrimitiveType.Sphere, "Left Ear", head, new Vector3(-0.19f, 1.62f, 0.02f),
            new Vector3(0.035f, 0.055f, 0.04f), m.Skin);
        AddPrimitive(PrimitiveType.Sphere, "Right Ear", head, new Vector3(0.19f, 1.62f, 0.02f),
            new Vector3(0.035f, 0.055f, 0.04f), m.Skin);

        // Hood sits behind the head; the darker inset suggests its opening.
        AddPrimitive(PrimitiveType.Sphere, "Hood", clothes, new Vector3(0f, 1.43f, -0.14f),
            new Vector3(0.245f, 0.245f, 0.13f), m.Hoodie);
        AddPrimitive(PrimitiveType.Sphere, "Hood Opening", clothes, new Vector3(0f, 1.44f, -0.245f),
            new Vector3(0.17f, 0.16f, 0.035f), m.HoodieDark);

        // T-shirt and two front hoodie panels.
        AddPrimitive(PrimitiveType.Sphere, "T-Shirt", clothes, new Vector3(0f, 1.245f, 0.145f),
            new Vector3(0.15f, 0.235f, 0.035f), m.Shirt);
        AddPrimitive(PrimitiveType.Sphere, "Left Hoodie Panel", clothes, new Vector3(-0.17f, 1.19f, 0.13f),
            new Vector3(0.105f, 0.29f, 0.07f), m.Hoodie);
        AddPrimitive(PrimitiveType.Sphere, "Right Hoodie Panel", clothes, new Vector3(0.17f, 1.19f, 0.13f),
            new Vector3(0.105f, 0.29f, 0.07f), m.Hoodie);
        AddSegment("Left Drawstring", details, new Vector3(-0.055f, 1.39f, 0.18f),
            new Vector3(-0.075f, 1.23f, 0.19f), 0.009f, m.Shirt);
        AddSegment("Right Drawstring", details, new Vector3(0.055f, 1.39f, 0.18f),
            new Vector3(0.075f, 1.23f, 0.19f), 0.009f, m.Shirt);

        // Sleeves, cuffs, and hands.
        AddArm(-1f, body, clothes, details, m);
        AddArm(1f, body, clothes, details, m);

        // Waistband, jeans, and tall boots.
        AddPrimitive(PrimitiveType.Sphere, "Jeans Waist", clothes, new Vector3(0f, 0.89f, 0f),
            new Vector3(0.255f, 0.16f, 0.17f), m.Jeans);
        AddPrimitive(PrimitiveType.Cylinder, "Belt", clothes, new Vector3(0f, 0.93f, 0f),
            new Vector3(0.26f, 0.025f, 0.18f), m.Belt);
        AddPrimitive(PrimitiveType.Cube, "Belt Buckle", details, new Vector3(0f, 0.93f, 0.184f),
            new Vector3(0.075f, 0.065f, 0.025f), m.Buckle);

        for (var side = -1; side <= 1; side += 2)
        {
            var x = side * 0.135f;
            AddSegment(side < 0 ? "Left Jeans Leg" : "Right Jeans Leg",
                clothes, new Vector3(x, 0.82f, 0f), new Vector3(x, 0.24f, 0.015f),
                0.115f, m.Jeans);
            AddPrimitive(PrimitiveType.Sphere, side < 0 ? "Left Knee" : "Right Knee",
                clothes, new Vector3(x, 0.47f, 0.018f),
                new Vector3(0.113f, 0.13f, 0.11f), m.Jeans);
            AddPrimitive(PrimitiveType.Sphere, side < 0 ? "Left Boot Shaft" : "Right Boot Shaft",
                clothes, new Vector3(x, 0.245f, 0f),
                new Vector3(0.13f, 0.235f, 0.13f), m.Boots);
            AddPrimitive(PrimitiveType.Sphere, side < 0 ? "Left Boot Foot" : "Right Boot Foot",
                clothes, new Vector3(x, 0.085f, 0.09f),
                new Vector3(0.135f, 0.09f, 0.22f), m.Boots);

            var pocketX = side * 0.15f;
            AddSegment(side < 0 ? "Left Pocket Stitch" : "Right Pocket Stitch",
                details, new Vector3(pocketX, 0.84f, 0.16f),
                new Vector3(pocketX + side * 0.055f, 0.77f, 0.16f),
                0.006f, m.JeansStitch);
            AddSegment(side < 0 ? "Left Boot Strap" : "Right Boot Strap",
                details, new Vector3(x - 0.085f, 0.28f, 0.105f),
                new Vector3(x + 0.085f, 0.28f, 0.105f), 0.012f, m.BootDetail);

            for (var lace = 0; lace < 3; lace++)
            {
                var laceY = 0.15f + lace * 0.045f;
                AddSegment((side < 0 ? "Left" : "Right") + " Boot Lace " + (lace + 1),
                    details, new Vector3(x - 0.045f, laceY, 0.275f),
                    new Vector3(x + 0.045f, laceY, 0.275f), 0.007f, m.BootDetail);
            }
        }
    }

    private static void AddArm(
        float side,
        Transform body,
        Transform clothes,
        Transform details,
        CharacterMaterials m)
    {
        var shoulder = new Vector3(side * 0.22f, 1.36f, 0f);
        var elbow = new Vector3(side * 0.34f, 1.04f, 0.015f);
        var wrist = new Vector3(side * 0.39f, 0.78f, 0.035f);
        var label = side < 0 ? "Left" : "Right";

        AddSegment(label + " Sleeve Upper", clothes, shoulder, elbow, 0.105f, m.Hoodie);
        AddPrimitive(PrimitiveType.Sphere, label + " Elbow", clothes, elbow,
            new Vector3(0.105f, 0.11f, 0.105f), m.Hoodie);
        AddSegment(label + " Sleeve Lower", clothes, elbow, wrist, 0.082f, m.Hoodie);
        AddSegment(label + " Cuff", details,
            Vector3.Lerp(elbow, wrist, 0.88f) + new Vector3(0f, -0.012f, 0f),
            wrist + new Vector3(0f, 0.018f, 0f), 0.087f, m.HoodieDark);
        AddPrimitive(PrimitiveType.Sphere, label + " Hand", body,
            wrist + new Vector3(0f, -0.075f, 0.008f),
            new Vector3(0.073f, 0.10f, 0.055f), m.Skin);
    }

    private static Transform Group(string name, Transform parent)
    {
        var group = new GameObject(name);
        group.transform.SetParent(parent, false);
        return group.transform;
    }

    private static GameObject AddPrimitive(
        PrimitiveType type,
        string name,
        Transform parent,
        Vector3 position,
        Vector3 scale,
        Material material)
    {
        var part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;

        var collider = part.GetComponent<Collider>();
        if (collider != null)
        {
            Object.DestroyImmediate(collider);
        }

        part.GetComponent<Renderer>().sharedMaterial = material;
        return part;
    }

    private static GameObject AddSegment(
        string name,
        Transform parent,
        Vector3 start,
        Vector3 end,
        float radius,
        Material material)
    {
        var direction = end - start;
        var segment = AddPrimitive(
            PrimitiveType.Capsule,
            name,
            parent,
            (start + end) * 0.5f,
            new Vector3(radius, direction.magnitude * 0.5f + radius * 0.5f, radius),
            material);
        segment.transform.localRotation = Quaternion.FromToRotation(Vector3.up, direction.normalized);
        return segment;
    }

    private sealed class CharacterMaterials
    {
        public Material Skin;
        public Material Hair;
        public Material HairHighlight;
        public Material Hoodie;
        public Material HoodieDark;
        public Material Shirt;
        public Material Jeans;
        public Material JeansStitch;
        public Material Belt;
        public Material Buckle;
        public Material Boots;
        public Material BootDetail;
        public Material Eye;
        public Material Mouth;
    }
}
