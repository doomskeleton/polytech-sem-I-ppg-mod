using UnityEngine;

namespace DUMod
{
    public static class Tychka
    {
        public static void Register()
        {
            var weight = ModAPI.FindSpawnable("1000kg Weight") ?? ModAPI.FindSpawnable("1000 kg weight");
            var sprite = ModAPI.LoadSprite("Sprites/Items/stick.png");

            ModAPI.Register(new Modification
            {
                OriginalItem = weight ?? ModAPI.FindSpawnable("Brick"),
                NameOverride = "Сирна тичка",
                DescriptionOverride = "Сирна паличка на зріст людини, важить як гиря на 1 тонну.",
                CategoryOverride = ModAPI.FindCategory("Misc."),
                ThumbnailOverride = ModAPI.LoadSprite("Sprites/Items/stick_view.png"),
                AfterSpawn = instance => Setup(instance, sprite, weight != null)
            });
        }

        private static void Setup(GameObject instance, Sprite sprite, bool usesWeight)
        {
            if (instance == null || sprite == null || sprite.bounds.size.y <= 0f) return;

            var physical = instance.GetComponent<PhysicalBehaviour>();
            float mass = usesWeight && physical != null ? physical.TrueInitialMass : 1000f;
            var original = instance.GetComponentInChildren<SpriteRenderer>();
            foreach (var part in instance.GetComponentsInChildren<SpriteRenderer>(true))
                part.enabled = false;

            const float height = 2.6f;
            float scale = height / sprite.bounds.size.y;
            var visual = new GameObject("CheeseStickVisual");
            visual.transform.SetParent(instance.transform, false);
            visual.transform.localScale = new Vector3(scale, scale, 1f);
            var renderer = visual.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            if (original != null)
            {
                renderer.sortingLayerID = original.sortingLayerID;
                renderer.sortingOrder = original.sortingOrder + 1;
            }

            foreach (var collider in instance.GetComponentsInChildren<Collider2D>(true))
                Object.DestroyImmediate(collider);

            var box = instance.AddComponent<BoxCollider2D>();
            box.size = new Vector2(sprite.bounds.size.x * scale * 0.92f, height * 0.98f);
            if (physical != null)
            {
                physical.RefreshOutline();
                physical.TrueInitialMass = mass;
                physical.InitialMass = mass;
            }

            var body = instance.GetComponent<Rigidbody2D>();
            if (body != null) body.mass = mass;
        }
    }
}
