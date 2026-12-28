using System.Collections.Generic;
using UnityEngine;

namespace DUMod
{
    public sealed class ChernyakSkin
    {
        // Старий скин 18×79 починається з (0, 0). У новому 29×86
        // додано 1 стовпець зліва і 6 рядків зверху. Розширювати можна вправо.
        private const int BodyWidth = 18;
        private const int BodyHeight = 79;
        private const int ChestTop = 12;
        // Межа між сорочкою і бородою в кожному рядку від початку грудей.
        private static readonly int[] OldBeard = { 15, 15, 15 };
        private static readonly int[] NewBeard = { 15, 16, 17, 17, 18 };
        private int[] beard;
        private int leftMargin, bottomMargin;

        public Texture2D Body { get; private set; }
        private Texture2D source;
        private readonly Dictionary<Rect, Sprite> details = new Dictionary<Rect, Sprite>();

        public static ChernyakSkin Load(string path)
        {
            var skin = new ChernyakSkin();
            var image = ModAPI.LoadTexture(path);
            if (image == null) return skin;
            bool expanded = image.height >= 85;
            int left = expanded ? 1 : 0;
            int top = expanded ? 6 : 0;
            if (image.width < BodyWidth + left || image.height < BodyHeight)
            {
                Debug.LogWarning("Chernyak: skin too small " + image.width + "x" + image.height + " " + path);
                return skin;
            }

            skin.source = image;
            skin.leftMargin = left;
            skin.bottomMargin = image.height - top - BodyHeight;
            skin.beard = expanded ? NewBeard : OldBeard;

            // Unity рахує рядки знизу. Не масштабуємо пікселі вихідного PNG.
            var pixels = image.GetPixels(left, skin.bottomMargin, BodyWidth, BodyHeight);
            for (int i = 0; i < skin.beard.Length; i++)
            {
                int start = (BodyHeight - 1 - ChestTop - i) * BodyWidth;
                int edge = skin.beard[i];
                for (int x = edge; x < BodyWidth; x++)
                    pixels[start + x] = x == edge ? pixels[start + edge - 1] : Color.clear;
            }
            skin.Body = MakeTexture(BodyWidth, BodyHeight, pixels);
            return skin;
        }

        public void ApplyDetails(PersonBehaviour person)
        {
            foreach (var limb in person.Limbs)
            {
                if (limb == null || limb.SkinMaterialHandler == null) continue;
                var main = limb.SkinMaterialHandler.renderer;
                if (main == null || main.sprite == null) continue;
                var rect = main.sprite.rect;
                if (rect.xMin < 5) continue; // Руки займають окрему колонку.

                Sprite extra;
                if (!details.TryGetValue(rect, out extra))
                {
                    extra = CutDetails(main.sprite);
                    details.Add(rect, extra);
                }

                var child = main.transform.Find("DU Skin Detail");
                if (child == null && extra == null) continue;
                if (child == null)
                {
                    child = new GameObject("DU Skin Detail").transform;
                    child.SetParent(main.transform, false);
                    child.gameObject.AddComponent<SpriteRenderer>();
                }
                var overlay = child.GetComponent<SpriteRenderer>();
                overlay.sprite = extra;
                overlay.sortingLayerID = main.sortingLayerID;
                overlay.sortingOrder = main.sortingOrder + 1;
            }
        }

        private Sprite CutDetails(Sprite original)
        {
            var rect = original.rect;
            bool head = rect.yMax == BodyHeight;
            bool leg = rect.yMax <= BodyHeight - 45;
            int left = head ? 0 : (int)rect.xMin + leftMargin - (leg ? 1 : 0);
            int bottom = bottomMargin + (head ? BodyHeight - ChestTop - beard.Length : (int)rect.yMin);
            int top = head ? source.height : bottomMargin + (int)rect.yMax;
            int width = source.width - left;
            int height = top - bottom;
            var pixels = source.GetPixels(left, bottom, width, height);
            bool visible = false;
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                int column = left + x - leftMargin;
                int row = BodyHeight - 1 - (bottom + y - bottomMargin);
                int i = y * width + x;
                int chestRow = row - ChestTop;
                bool isBeard = chestRow >= 0 && chestRow < beard.Length && column >= beard[chestRow];
                bool outside = column < rect.xMin || column >= rect.xMax;
                bool keep = head
                    ? (row >= ChestTop ? isBeard : outside || row < 0 || row == 11)
                    : outside && !isBeard;
                if (!keep) pixels[i] = Color.clear;
                if (pixels[i].a > 0f) visible = true;
            }
            if (!visible) return null;

            var pivot = new Vector2(
                (original.pivot.x + rect.xMin + leftMargin - left) / width,
                (original.pivot.y + rect.yMin + bottomMargin - bottom) / height);
            return Sprite.Create(MakeTexture(width, height, pixels), new Rect(0, 0, width, height),
                pivot, original.pixelsPerUnit, 0, SpriteMeshType.FullRect);
        }

        private static Texture2D MakeTexture(int width, int height, Color[] pixels)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.SetPixels(pixels);
            texture.Apply();
            return texture;
        }
    }
}
