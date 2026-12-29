using UnityEngine;

namespace DUMod
{
    public static class Integral
    {
        public static void Register()
        {
            var knife = ModAPI.FindSpawnable("Knife");
            var blade = ModAPI.LoadSprite("Sprites/Items/integral.png");
            PhysicalProperties steel = null;
            ModAPI.Register(new Modification
            {
                OriginalItem = knife,
                NameOverride = "Інтеграл",
                DescriptionOverride = "Улюблений засіб Прилипка для казні слабших студентів",
                CategoryOverride = knife.Category,
                ThumbnailOverride = blade,
                AfterSpawn = instance =>
                {
                    var physical = instance.GetComponent<PhysicalBehaviour>();
                    instance.GetComponent<SpriteRenderer>().sprite = blade;
                    instance.FixColliders();

                    // Копія властивостей потрібна, щоб не змінювати решту ножів.
                    if (steel == null)
                    {
                        steel = Object.Instantiate(physical.Properties);
                        steel.Sharp = true;
                        steel.SharpForceThresholdMultiplier = 0.35f;
                        steel.SharpAxes = MakeAxes(blade.bounds.extents);
                    }
                    physical.Properties = steel;
                    // Гра спочатку перевіряє відстань від контакту до вістря,
                    // а потім напрямок удару. Охоплюємо й середину, й обидва гачки.
                    physical.LooseEndSize = blade.bounds.size.magnitude;
                    physical.HoldingPositions = new[] { Vector3.zero };
                    physical.ResetColliderArray();
                    physical.BakeColliderGridPoints();
                    physical.RefreshOutline();
                }
            });
        }

        private static SharpAxis[] MakeAxes(Vector2 half)
        {
            var axes = new SharpAxis[24];
            for (int i = 0; i < axes.Length; i++)
            {
                float angle = i * 2f * Mathf.PI / axes.Length;
                var axis = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                float reach = Vector2.Dot(half, new Vector2(Mathf.Abs(axis.x), Mathf.Abs(axis.y)));
                axes[i] = new SharpAxis(axis, -reach, reach, true, true);
            }
            return axes;
        }
    }
}
