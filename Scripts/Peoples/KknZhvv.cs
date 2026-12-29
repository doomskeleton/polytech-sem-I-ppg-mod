using UnityEngine;

namespace DUMod
{
    public static class KknZhvv
    {
        private const string SkinFile = "kkn_zhvv.png";
        private const string TomatoSkinFile = "kkn_zhvv_tomated.png";
        private const string IconFile = "thumb_zhvv.png";
        private const string Folder = "Sprites/Peoples/";

        public static void Register()
        {
            var human = ModAPI.FindSpawnable("Human");
            var skin = string.IsNullOrEmpty(SkinFile) ? null : ModAPI.LoadTexture(Folder + SkinFile);
            var tomatoes = string.IsNullOrEmpty(TomatoSkinFile)
                ? MakeTomatoSkin(skin) : ModAPI.LoadTexture(Folder + TomatoSkinFile);
            ModAPI.Register(new Modification
            {
                OriginalItem = human,
                NameOverride = "ккн_жвв",
                DescriptionOverride = "ккн_жвв. може отримати на горіхи і бути закиданим помідорами.",
                CategoryOverride = human.Category,
                ThumbnailOverride = string.IsNullOrEmpty(IconFile)
                    ? human.ViewSprite : ModAPI.LoadSprite(Folder + IconFile),
                AfterSpawn = instance =>
                {
                    var person = instance.GetComponent<PersonBehaviour>();
                    if (person == null) return;
                    SkinToggle.Setup(person, skin, tomatoes,
                        "DUMod.KknZhvv.ToggleSkin", "закидати помідорами");
                }
            });
        }

        private static Texture2D MakeTomatoSkin(Texture2D skin)
        {
            if (skin == null) return null;
            var pixels = skin.GetPixels32();
            // Координати бризок від верхнього лівого кута скіна 18 × 79.
            Splash(pixels, skin.width, skin.height, 10, 6);
            Splash(pixels, skin.width, skin.height, 13, 17);
            Splash(pixels, skin.width, skin.height, 2, 21);
            Splash(pixels, skin.width, skin.height, 9, 28);
            Splash(pixels, skin.width, skin.height, 12, 37);
            Splash(pixels, skin.width, skin.height, 11, 53);

            var result = new Texture2D(skin.width, skin.height, TextureFormat.RGBA32, false);
            result.filterMode = FilterMode.Point;
            result.wrapMode = TextureWrapMode.Clamp;
            result.SetPixels32(pixels);
            result.Apply();
            return result;
        }

        private static void Splash(Color32[] pixels, int width, int height, int x, int y)
        {
            string[] pattern = { ".r..r..", "..rr..r", ".rorr..", "rrrdr..", "..dr.r.", "..r....", "..d...." };
            for (int row = 0; row < pattern.Length; row++)
            for (int col = 0; col < pattern[row].Length; col++)
            {
                char mark = pattern[row][col];
                int px = x + col - 3, py = y + row - 3;
                if (mark == '.' || px < 0 || px >= width || py < 0 || py >= height) continue;
                int i = (height - 1 - py) * width + px;
                byte alpha = pixels[i].a;
                if (alpha == 0) continue;
                pixels[i] = mark == 'o' ? new Color32(255, 158, 49, alpha)
                    : mark == 'd' ? new Color32(161, 32, 12, alpha)
                    : new Color32(235, 56, 20, alpha);
            }
        }
    }
}
