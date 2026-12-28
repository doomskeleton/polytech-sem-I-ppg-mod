using UnityEngine;

namespace DUMod
{
    public static class LaserSphere
    {
        // Шаблон 160 x 232 px. Верхня куля заходить у нижню на 16 px.
        private const float Diameter = 6.5f;      // Діаметр нижньої кулі в одиницях гри.
        private const float Ratio = 88f / 160f;   // 0.55³ ≈ 1/6 об'єму.
        private const float Overlap = 16f / 160f;

        public static void Register()
        {
            var cannon = ModAPI.FindSpawnable("Detached Beam Cannon");
            var texture = ModAPI.LoadTexture("Sprites/Items/petrosyan.png");
            if (cannon == null || texture == null) return;

            var rect = new Rect(0, 0, texture.width, texture.height);
            float pixelsPerUnit = texture.width / Diameter;
            // Початок координат у центрі верхньої кулі, на осі променя.
            float pivotY = 1f - Ratio * 0.5f / (1f + Ratio - Overlap);
            var sprite = Sprite.Create(texture, rect, new Vector2(0.5f, pivotY), pixelsPerUnit, 0, SpriteMeshType.FullRect);
            var icon = Sprite.Create(texture, rect, new Vector2(0.5f, 0.5f), pixelsPerUnit);

            ModAPI.Register(new Modification
            {
                OriginalItem = cannon,
                NameOverride = "Петросян",
                DescriptionOverride = "Шмаляє лазерами у слабших студентів, які написали мкр1 з ей айем",
                CategoryOverride = ModAPI.FindCategory("Firearms"),
                ThumbnailOverride = icon,
                AfterSpawn = instance => Setup(instance, sprite)
            });
        }

        private static void Setup(GameObject instance, Sprite sprite)
        {
            var beam = instance.GetComponent<BeamCannonBehaviour>();
            var physical = instance.GetComponent<PhysicalBehaviour>();
            var renderer = instance.GetComponent<SpriteRenderer>();
            if (beam == null || physical == null || renderer == null) return;

            renderer.sprite = sprite;
            foreach (var old in instance.GetComponents<Collider2D>())
                Object.DestroyImmediate(old);

            float radius = Diameter / 2f;
            float topRadius = radius * Ratio;
            float separation = radius + topRadius - Diameter * Overlap;
            var lower = instance.AddComponent<CircleCollider2D>();
            lower.radius = radius;
            lower.offset = Vector2.down * separation;
            var upper = instance.AddComponent<CircleCollider2D>();
            upper.radius = topRadius;
            upper.offset = Vector2.zero;

            // Низький центр мас допомагає кулі повертатися у вертикальне положення.
            var body = instance.GetComponent<Rigidbody2D>();
            body.centerOfMass = lower.offset + Vector2.down * (radius * 0.4f);
            physical.ResetColliderArray();
            physical.BakeColliderGridPoints();


            // Штатна гармата сама обробляє F, віддзеркалення та влучання.
            beam.barrelDirection = Vector2.right;
            beam.barrelPosition = Vector2.right * (topRadius + 0.01f);
            var line = beam.LineRenderer;
            if (line.transform != instance.transform)
            {
                line.transform.SetParent(instance.transform, false);
                line.transform.localPosition = Vector3.zero;
                line.transform.localRotation = Quaternion.identity;
                line.transform.localScale = Vector3.one;
            }
            line.SetPosition(0, Vector3.right * topRadius);
            beam.Recoil = 0f;
        }
    }
}
