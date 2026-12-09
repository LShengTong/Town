using UnityEditor;
using UnityEngine;

namespace Town.Characters.Editor
{
    public static class PersonPrefabCreator
    {
        [MenuItem("Assets/Create/Town/Person Prefab")]
        private static void Create()
        {
            string folder = AssetDatabase.GetAssetPath(Selection.activeObject);
            if (string.IsNullOrEmpty(folder)) folder = "Assets";
            if (!AssetDatabase.IsValidFolder(folder))
                folder = System.IO.Path.GetDirectoryName(folder).Replace('\\', '/');
            if (folder != "Assets" && !folder.StartsWith("Assets/")) folder = "Assets";
            string path = AssetDatabase.GenerateUniqueAssetPath(folder + "/Person.prefab");
            string materialFolder = path.Substring(0, path.Length - ".prefab".Length) + "Materials";
            AssetDatabase.CreateFolder(folder, System.IO.Path.GetFileName(materialFolder));

            var root = new GameObject("Person");
            root.AddComponent<Character>();
            try
            {
                var skin = MakeMaterial(materialFolder, "Skin", new Color(0.82f, 0.58f, 0.39f));
                var shirt = MakeMaterial(materialFolder, "Shirt", new Color(0.16f, 0.44f, 0.65f));
                var pants = MakeMaterial(materialFolder, "Pants", new Color(0.19f, 0.23f, 0.3f));
                var shoes = MakeMaterial(materialFolder, "Shoes", new Color(0.13f, 0.09f, 0.07f));
                var hair = MakeMaterial(materialFolder, "Hair", new Color(0.18f, 0.1f, 0.055f));
                var eyes = MakeMaterial(materialFolder, "Eyes", new Color(0.035f, 0.025f, 0.02f));

                // One unit is one metre. Feet rest on Y=0; the character faces +Z.
                Part(root.transform, "Body", new Vector3(0, 1.05f, 0), new Vector3(0.48f, 0.58f, 0.28f), shirt);
                Part(root.transform, "Neck", new Vector3(0, 1.4f, 0), new Vector3(0.14f, 0.12f, 0.14f), skin);
                Part(root.transform, "Head", new Vector3(0, 1.61f, 0), new Vector3(0.34f, 0.36f, 0.32f), skin);
                Part(root.transform, "HairTop", new Vector3(0, 1.8f, -0.015f), new Vector3(0.37f, 0.12f, 0.35f), hair);
                Part(root.transform, "HairBack", new Vector3(0, 1.66f, -0.16f), new Vector3(0.36f, 0.27f, 0.06f), hair);
                Part(root.transform, "Nose", new Vector3(0, 1.6f, 0.18f), new Vector3(0.07f, 0.08f, 0.07f), skin);
                foreach (float side in new[] { -1f, 1f })
                {
                    string label = side < 0 ? "Left" : "Right";
                    Part(root.transform, label + "Eye", new Vector3(side * 0.085f, 1.66f, 0.166f), new Vector3(0.035f, 0.045f, 0.015f), eyes);
                    Part(root.transform, label + "Ear", new Vector3(side * 0.185f, 1.6f, 0), new Vector3(0.055f, 0.1f, 0.09f), skin);
                    var arm = new GameObject(label + "Arm").transform;
                    arm.SetParent(root.transform, false);
                    arm.localPosition = new Vector3(side * 0.31f, 1.28f, 0);
                    arm.localRotation = Quaternion.Euler(0, 0, side * 8);
                    Part(arm, "Sleeve", new Vector3(0, -0.14f, 0), new Vector3(0.17f, 0.3f, 0.24f), shirt);
                    Part(arm, "Forearm", new Vector3(0, -0.39f, 0), new Vector3(0.13f, 0.23f, 0.17f), skin);
                    Part(arm, "Hand", new Vector3(0, -0.54f, 0), new Vector3(0.14f, 0.13f, 0.18f), skin);
                    Part(root.transform, label + "Leg", new Vector3(side * 0.13f, 0.44f, 0), new Vector3(0.2f, 0.65f, 0.24f), pants);
                    Part(root.transform, label + "Shoe", new Vector3(side * 0.13f, 0.09f, 0.055f), new Vector3(0.22f, 0.18f, 0.36f), shoes);
                }
                var collider = root.AddComponent<CapsuleCollider>();
                collider.center = new Vector3(0, 0.93f, 0);
                collider.height = 1.86f;
                collider.radius = 0.3f;
                var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
                AssetDatabase.SaveAssets();
                Selection.activeObject = prefab;
                EditorGUIUtility.PingObject(prefab);
            }
            finally { Object.DestroyImmediate(root); }
        }

        private static Material MakeMaterial(string folder, string name, Color color)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var material = new Material(shader) { name = name, color = color };
            AssetDatabase.CreateAsset(material, folder + "/" + name + ".mat");
            return material;
        }

        private static void Part(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = material;
            Object.DestroyImmediate(go.GetComponent<Collider>());
        }
    }
}
