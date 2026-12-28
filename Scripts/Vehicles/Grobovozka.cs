using UnityEngine;

namespace DUMod
{
    public static class Grobovozka
    {
        public static void Register()
        {
            var sprite = ModAPI.LoadSprite("Sprites/Vehicles/bus.png");
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Bus"),
                    NameOverride = "15 Grobovozka",
                    DescriptionOverride = "Житомирський тролейбус №15. Активуй, щоб поїхав або зупинився.",
                    CategoryOverride = ModAPI.FindCategory("Vehicles"),
                    ThumbnailOverride = ModAPI.LoadSprite("Sprites/Vehicles/bus_view.png"),
                    AfterSpawn = bus => ApplySkin(bus, sprite)
                }
            );
        }

        private static void ApplySkin(GameObject bus, Sprite sprite)
        {
            if (bus == null || sprite == null || sprite.bounds.size.x <= 0f) return;

            SpriteRenderer main = null;
            Bounds area = new Bounds();
            float largest = 0f;
            int wheelOrder = int.MaxValue;

            foreach (var part in bus.GetComponentsInChildren<SpriteRenderer>())
            {
                if (part.sprite == null) continue;

                if (part.GetComponent<CircleCollider2D>() != null || part.name.IndexOf("wheel", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    wheelOrder = Mathf.Min(wheelOrder, part.sortingOrder);
                    continue;
                }

                if (main == null) area = part.bounds;
                else area.Encapsulate(part.bounds);

                float size = part.bounds.size.x * part.bounds.size.y;
                if (main == null || size > largest)
                {
                    main = part;
                    largest = size;
                }
                part.enabled = false;
            }

            if (main == null) return;

            var skin = new GameObject("TrolleySkin");
            var renderer = skin.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingLayerID = main.sortingLayerID;
            renderer.sortingOrder = wheelOrder == int.MaxValue ? main.sortingOrder : wheelOrder - 1;

            float scale = area.size.x / sprite.bounds.size.x;
            skin.transform.position = new Vector3(area.center.x, area.min.y + sprite.bounds.extents.y * scale, main.transform.position.z);
            skin.transform.localScale = new Vector3(scale, scale, 1f);
            skin.transform.SetParent(main.transform, true);
        }
    }
}
