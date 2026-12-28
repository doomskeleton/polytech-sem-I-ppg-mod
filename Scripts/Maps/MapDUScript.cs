using UnityEngine;

namespace DUMod
{
    public static class MapDU
    {
        // Налаштування карти. Відстані в метрах, десятковий роздільник — крапка.
        private const string ImagePath = "Sprites/Maps/mapDU.png";
        private const float Width = 36f;          // Відстань між стінами.
        private const float Height = 0f;          // 0 = до верхнього краю фото, інакше висота від підлоги.
        private const float FloorPercent = 21f;   // Рівень підлоги у % від нижнього краю фото.
        private const float Zoom = 1f;            // 1 = фото на всю ширину, 1.2 = збільшити на 20%.
        private const float StretchY = 1f;        // 1 = зберігати пропорції, 0.9 = стиснути по вертикалі.
        private const float OffsetX = 0f;         // Додатне значення зсуває фото вправо.
        private const float OffsetY = 0f;         // Додатне значення зсуває фото вгору.

        private const float ViewHeight = 2.6f;   // Висота центру стартового кадру над підлогою.
        private const float Daylight = 1f;       // Яскравість денного освітлення.
        private const string MapId = "a702a2e6-9a6b-4a3f-afc8-abc94d876cec";
        private const float MetresPerUnit = 0.82397f;

        public static void Register()
        {
            var photo = ModAPI.LoadSprite(ImagePath, 1f, true);
            if (photo == null) return;

            var map = MapRegistry.GetMap(MapId);
            bool isNew = map == null;
            if (isNew) map = ScriptableObject.CreateInstance<Map>();

            map.UniqueIdentity = MapId;
            map.name = "Житомирська політехніка";
            map.Description = "Майданчик перед головним входом до університету.";
            map.Thumbnail = photo;
            map.Preview = photo;
            map.InstantiateOverride = parent => Build(parent, photo);
            if (isNew) MapRegistry.Register(map);
        }

        private static void Build(Transform parent, Sprite photo)
        {
            float width = Mathf.Max(1f, Width) / MetresPerUnit;
            float imageWidth = width * Mathf.Max(0.01f, Zoom);
            float imageHeight = imageWidth * photo.rect.height / photo.rect.width * Mathf.Max(0.01f, StretchY);
            float bottom = OffsetY / MetresPerUnit - imageHeight * Mathf.Clamp01(FloorPercent / 100f);
            float height = Mathf.Max(1f, Height > 0f ? Height / MetresPerUnit : bottom + imageHeight);

            // Камера стартує в (0, 0). Суміщаємо з нею точку над підлогою.
            var root = new GameObject("DU Campus");
            root.transform.SetParent(parent, false);
            float focus = Mathf.Clamp(ViewHeight / MetresPerUnit, 0f, height / 2f);
            root.transform.position = new Vector3(0f, height / 2f - focus, 0f);
            var bounds = root.AddComponent<BoundingBoxBehaviour>();
            bounds.BoundingBox = new Bounds(root.transform.position, new Vector3(width, height, 1f));
            bounds.Extend = 5f;
            var config = root.AddComponent<MapConfig>();
            CopyWeather(config);

            var background = new GameObject("University photo");
            background.transform.SetParent(root.transform, false);
            var renderer = background.AddComponent<SpriteRenderer>();
            renderer.sprite = photo;
            // Фото має бути позаду навіть предметів на задніх шарах (шприци).
            renderer.sortingLayerName = "Bottom";
            renderer.sortingOrder = -30000;
            background.transform.localScale = new Vector3(
                imageWidth / photo.bounds.size.x, imageHeight / photo.bounds.size.y, 1f);
            background.transform.localPosition = new Vector3(
                OffsetX / MetresPerUnit, bottom + (imageHeight - height) / 2f, 10f);

            AddDaylight(root.transform, Mathf.Max(width, imageWidth), Mathf.Max(height, imageHeight));

            // Внутрішній край кожного колайдера збігається з межею ігрової зони.
            const float thickness = 10f;
            float x = (width + thickness) / 2f;
            float y = (height + thickness) / 2f;
            Wall(root.transform, "Floor", 0f, -y, width + 2f * thickness, thickness);
            Wall(root.transform, "Ceiling", 0f, y, width + 2f * thickness, thickness);
            Wall(root.transform, "Left", -x, 0f, thickness, height);
            Wall(root.transform, "Right", x, 0f, thickness, height);
        }

        private static void AddDaylight(Transform parent, float width, float height)
        {
            // Рівномірне світло на всю площу замість круглої плями від лампи.
            var light = ModAPI.CreateLight(parent, Color.white, 1f, Daylight);
            var white = Texture2D.whiteTexture;
            var renderer = light.GetComponent<SpriteRenderer>();
            renderer.sprite = Sprite.Create(white, new Rect(0, 0, white.width, white.height),
                new Vector2(0.5f, 0.5f), white.width);
            light.transform.localScale = new Vector3(width * 2f, height * 2f, 1f);

            var control = new GameObject("Daylight");
            control.transform.SetParent(parent, false);
            control.SetActive(false);
            var floodlight = control.AddComponent<MapLightBehaviour>();
            floodlight.SetPropertyBlock = false;
            floodlight.OnGroup = light.gameObject;
            control.SetActive(true);
        }

        private static void Wall(Transform parent, string name, float x, float y, float w, float h)
        {
            var wall = new GameObject(name);
            wall.transform.SetParent(parent, false);
            wall.transform.localPosition = new Vector3(x, y, 0f);
            wall.layer = LayerMask.NameToLayer("Bounds");
            // PPG очищує контакт з підлогою лише для колайдерів із Rigidbody2D.
            wall.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
            wall.AddComponent<BoxCollider2D>().size = new Vector2(w, h);
        }

        private static void CopyWeather(MapConfig config)
        {
            // Беремо лише ресурси погоди зі стандартної карти Default.
            var standard = MapRegistry.GetMap("fb813068-e717-45de-a97f-4677a41758e6");
            if (standard == null || standard.Prefab == null) return;
            var source = standard.Prefab.GetComponentInChildren<MapConfig>(true);
            if (source == null) return;
            config.SnowPrefab = source.SnowPrefab;
            config.RainPrefab = source.RainPrefab;
            config.RainLoop = source.RainLoop;
            config.FogPrefab = source.FogPrefab;
            config.LightningCreatorPrefab = source.LightningCreatorPrefab;
        }
    }
}
