using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.TextCore.Text;

namespace DnD.EditorTools
{
    /// <summary>
    /// Generates the app's font assets (from the OFL fonts in App/Fonts) and its tileable paper and leather textures.
    /// Everything is procedural, so it can be regenerated at any time from the D&amp;D menu or in batch mode.
    /// </summary>
    public static class ArtGenerator
    {
        const string FontFolder = "Assets/DnD/App/Fonts";
        const string ArtFolder = "Assets/DnD/App/Art";

        [MenuItem("D&D/Generate Art (fonts + textures)")]
        public static void GenerateAll()
        {
            GenerateFontAssets();
            GenerateTextures();
            Debug.Log("D&D art generated.");
        }

        public static void GenerateFontAssets()
        {
            MakeFontAsset("Cinzel");
            MakeFontAsset("CrimsonPro");
            AssetDatabase.SaveAssets();
        }

        static void MakeFontAsset(string name)
        {
            string fontPath = $"{FontFolder}/{name}.ttf";
            var font = AssetDatabase.LoadAssetAtPath<Font>(fontPath);
            if (font == null)
            {
                Debug.LogError($"Font not found: {fontPath}");
                return;
            }
            string path = $"{FontFolder}/{name}SDF.asset";
            if (AssetDatabase.LoadAssetAtPath<FontAsset>(path) != null) AssetDatabase.DeleteAsset(path);

            // Dynamic: glyphs are added to the atlas as they're used, so any text the player types renders.
            var asset = FontAsset.CreateFontAsset(font, 72, 8, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
            asset.name = name + "SDF";
            AssetDatabase.CreateAsset(asset, path);
            asset.atlasTextures[0].name = name + " Atlas";
            AssetDatabase.AddObjectToAsset(asset.atlasTextures[0], asset);
            asset.material.name = name + " Material";
            AssetDatabase.AddObjectToAsset(asset.material, asset);
            EditorUtility.SetDirty(asset);
        }

        public static void GenerateTextures()
        {
            Directory.CreateDirectory(ArtFolder);
            WriteTexture("parchment", 512, Parchment);
            WriteTexture("leather", 256, Leather);
            AssetDatabase.Refresh();
            foreach (var name in new[] { "parchment", "leather" })
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath($"{ArtFolder}/{name}.png");
                importer.textureType = TextureImporterType.Default;
                importer.wrapMode = TextureWrapMode.Repeat;
                importer.mipmapEnabled = false;
                importer.textureCompression = TextureImporterCompression.CompressedHQ;
                importer.SaveAndReimport();
            }
        }

        static void WriteTexture(string name, int size, System.Func<float, float, int, Color> pixel)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGB24, false);
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                pixels[y * size + x] = pixel(x / (float)size, y / (float)size, size);
            tex.SetPixels(pixels);
            tex.Apply();
            File.WriteAllBytes($"{ArtFolder}/{name}.png", tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }

        // Aged paper: warm base, soft blotches, fine fibre grain. Light enough to be tinted darker in USS.
        static Color Parchment(float u, float v, int size)
        {
            float blotch = Fbm(u, v, 3, 4, 11);
            float grain = Fbm(u, v, 48, 3, 23);
            float fibre = Fbm(u * 1f, v * 0.15f + u * 0.02f, 96, 2, 37);
            float shade = 0.5f * blotch + 0.3f * grain + 0.2f * fibre;
            var light = new Color(0.99f, 0.95f, 0.85f);
            var dark = new Color(0.86f, 0.76f, 0.58f);
            var c = Color.Lerp(light, dark, Mathf.SmoothStep(0.15f, 0.95f, shade));
            // A few darker age spots.
            float spots = Fbm(u, v, 12, 2, 53);
            if (spots > 0.72f) c = Color.Lerp(c, dark * 0.92f, (spots - 0.72f) * 1.6f);
            return c;
        }

        // Dark tooled leather: pebbled grain with faint creases.
        static Color Leather(float u, float v, int size)
        {
            float grain = Fbm(u, v, 64, 3, 71);
            float pebble = Fbm(u, v, 24, 2, 83);
            float crease = Mathf.Abs(Fbm(u, v, 6, 3, 97) - 0.5f) < 0.02f ? 0.12f : 0f;
            float shade = 0.55f * grain + 0.45f * pebble - crease;
            var light = new Color(0.36f, 0.22f, 0.14f);
            var dark = new Color(0.17f, 0.10f, 0.06f);
            return Color.Lerp(dark, light, Mathf.Clamp01(shade));
        }

        /// <summary>Tileable fractal value noise: the lattice wraps every <paramref name="period"/> cells.</summary>
        static float Fbm(float u, float v, int period, int octaves, int seed)
        {
            float sum = 0, amp = 0.5f, norm = 0;
            for (int o = 0; o < octaves; o++)
            {
                sum += amp * ValueNoise(u * period, v * period, period, seed + o * 131);
                norm += amp;
                amp *= 0.5f;
                period *= 2;
            }
            return sum / norm;
        }

        static float ValueNoise(float x, float y, int period, int seed)
        {
            int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y);
            float fx = x - x0, fy = y - y0;
            fx = fx * fx * (3 - 2 * fx);
            fy = fy * fy * (3 - 2 * fy);
            float a = Hash(x0, y0, period, seed), b = Hash(x0 + 1, y0, period, seed);
            float c = Hash(x0, y0 + 1, period, seed), d = Hash(x0 + 1, y0 + 1, period, seed);
            return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fy);
        }

        static float Hash(int x, int y, int period, int seed)
        {
            x = ((x % period) + period) % period;
            y = ((y % period) + period) % period;
            uint h = (uint)(x * 374761393 + y * 668265263 + seed * 2246822519u);
            h = (h ^ (h >> 13)) * 1274126177u;
            h ^= h >> 16;
            return (h & 0xFFFFFF) / (float)0xFFFFFF;
        }
    }
}
