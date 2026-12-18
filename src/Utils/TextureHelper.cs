using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace ProjectGenesis.Utils
{
    internal static class TextureHelper
    {
        private static readonly Assembly Assembly = Assembly.GetExecutingAssembly();

        private static readonly Dictionary<string, Texture2D> Cache = new Dictionary<string, Texture2D>();

        internal static Assembly ResourceAssembly { get; set; }

        internal static Texture2D GetTexture(string name, string type = "texture")
        {
            string cacheKey = $"{type}:{name}";
            if (Cache.TryGetValue(cacheKey, out var cached)) return cached;

            Assembly asm = ResourceAssembly ?? Assembly;
            string folder = type == "sprite" ? "Sprites" : "Textures";
            using (var stream = asm.GetManifestResourceStream($"ProjectGenesis.Resource.{folder}.{name}.png")
                             ?? Assembly.GetManifestResourceStream($"ProjectGenesis.assets.{type}.{name}.png"))
            {
                if (stream == null)
                {
                    ProjectGenesis.LogInfo($"Could not find texture for {name}");
                    return null;
                }

                using (var memoryStream = new MemoryStream())
                {
                    stream.CopyTo(memoryStream);
                    var bytes = memoryStream.ToArray();

                    var texture = new Texture2D(2, 2);
                    if (!texture.LoadImage(bytes)) return null;

                    texture.name = name;
                    Cache[cacheKey] = texture;
                    return texture;
                }
            }
        }

        internal static Sprite GetSprite(string name, int? width = null, int? height = null)
        {
            string cacheKey = $"sprite:{name}";
            if (!Cache.TryGetValue(cacheKey, out var texture)) texture = GetTexture(name, "sprite");

            return texture == null
                ? null
                : Sprite.Create(texture, new Rect(0, 0, width ?? texture.width, height ?? texture.height), new Vector2(0.5f, 0.5f));
        }
    }
}
