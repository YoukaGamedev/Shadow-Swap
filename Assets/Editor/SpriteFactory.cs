using UnityEngine;
using UnityEditor;
using System.IO;

namespace ShadowSwap.EditorTools
{
    public static class SpriteFactory
    {
        private const string OutputFolder = "Assets/Sprites/Generated";

        public static Sprite CreateSquare(string name, Color color, int size = 64)
        {
            return CreateAndSave(name, size, size, (x, y) => color);
        }

        public static Sprite CreateCircle(string name, Color color, int size = 64)
        {
            float radius = size * 0.5f;
            Vector2 center = new Vector2(radius, radius);

            return CreateAndSave(name, size, size, (x, y) =>
            {
                float dist = Vector2.Distance(new Vector2(x, y), center);
                return dist <= radius ? color : new Color(0f, 0f, 0f, 0f);
            });
        }

        public static Sprite CreateGradientCircle(string name, Color inner, Color outer, int size = 64)
        {
            float radius = size * 0.5f;
            Vector2 center = new Vector2(radius, radius);

            return CreateAndSave(name, size, size, (x, y) =>
            {
                float dist = Vector2.Distance(new Vector2(x, y), center) / radius;
                if (dist > 1f) return new Color(0f, 0f, 0f, 0f);
                return Color.Lerp(inner, outer, dist);
            });
        }

        private static Sprite CreateAndSave(string name, int width, int height, System.Func<int, int, Color> pixelFunc)
        {
            Directory.CreateDirectory(OutputFolder);
            string path = $"{OutputFolder}/{name}.png";

            Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    tex.SetPixel(x, y, pixelFunc(x, y));
            tex.Apply();

            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

            TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = 64;
            importer.filterMode = FilterMode.Bilinear;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();

            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }
}
