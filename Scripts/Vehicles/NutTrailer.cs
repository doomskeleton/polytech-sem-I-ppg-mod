using UnityEngine;

namespace DUMod
{
    public class NutTrailer : MonoBehaviour
    {
        // Центр кузова — початок координат. Розміри задаються в пікселях PNG.
        private const float WheelRadius = 17.5f;
        private readonly Transform[] wheels = new Transform[2];
        private Rigidbody2D body;
        private float pixel;

        public static void Register()
        {
            var frame = ModAPI.LoadSprite("Sprites/Vehicles/trailer.png");
            var wheel = ModAPI.LoadSprite("Sprites/Vehicles/trailer_wheel.png");
            var nut = ModAPI.LoadSprite("Sprites/Vehicles/walnut.png");
            var tire = new PhysicsMaterial2D("DU Trailer") { friction = 0.025f, bounciness = 0f };
            ModAPI.Register(new Modification
            {
                OriginalItem = ModAPI.FindSpawnable("Metal Cube"),
                NameOverride = "Причіп з горіхами",
                DescriptionOverride = "F — почати або зупинити отримання на горіхи ккном_жвв",
                CategoryOverride = ModAPI.FindCategory("Vehicles"),
                ThumbnailOverride = ModAPI.LoadSprite("Sprites/Vehicles/trailer_view.png"),
                AfterSpawn = instance => instance.AddComponent<NutTrailer>().Setup(frame, wheel, nut, tire)
            });
        }

        private void Setup(Sprite frame, Sprite wheel, Sprite nut, PhysicsMaterial2D tire)
        {
            var main = GetComponent<SpriteRenderer>();
            main.sprite = frame;
            pixel = 1f / frame.pixelsPerUnit;
            body = GetComponent<Rigidbody2D>();
            foreach (var old in GetComponents<Collider2D>()) DestroyImmediate(old);

            Box(-15f, 8f, 142f, 52f);  // кузов
            Box(72f, -10f, 38f, 8f);  // дишло
            Box(-84f, -10f, 12f, 6f); // лоток
            for (int i = 0; i < wheels.Length; i++)
            {
                var circle = gameObject.AddComponent<CircleCollider2D>();
                circle.offset = new Vector2(i == 0 ? -37f : 13f, -27f) * pixel;
                circle.radius = WheelRadius * pixel;
                circle.sharedMaterial = tire;
                var rim = new GameObject("Trailer Wheel").AddComponent<SpriteRenderer>();
                rim.transform.SetParent(transform, false);
                rim.transform.localPosition = circle.offset;
                rim.sprite = wheel;
                rim.sortingLayerID = main.sortingLayerID;
                rim.sortingOrder = main.sortingOrder + 1;
                wheels[i] = rim.transform;
            }

            var physical = GetComponent<PhysicalBehaviour>();
            physical.TrueInitialMass = physical.InitialMass = body.mass = 45f;
            body.centerOfMass = new Vector2(-13f, -6f) * pixel;
            body.inertia = body.mass * frame.bounds.size.sqrMagnitude / 12f;
            physical.ResetColliderArray();
            physical.BakeColliderGridPoints();
            physical.RefreshOutline();
            var stream = gameObject.AddComponent<NutStream>();
            stream.Setup(main, nut, new Vector2(-90f, -9f) * pixel);
            gameObject.AddComponent<UseEventTrigger>().Action = stream.Toggle;
        }

        private void Box(float x, float y, float width, float height)
        {
            var box = gameObject.AddComponent<BoxCollider2D>();
            box.offset = new Vector2(x, y) * pixel;
            box.size = new Vector2(width, height) * pixel;
        }

        private void LateUpdate()
        {
            // Колеса — круглі колайдери рами. Обертаємо лише їхні спрайти.
            if (!body || body.IsSleeping()) return;
            float radius = WheelRadius * pixel;
            float speed = transform.InverseTransformVector(body.velocity).x;
            float angle = -speed * Time.deltaTime * Mathf.Rad2Deg / radius;
            foreach (var wheel in wheels) wheel.Rotate(0f, 0f, angle);
        }
    }
}
