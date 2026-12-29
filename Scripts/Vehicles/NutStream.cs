using UnityEngine;

namespace DUMod
{
    public class NutStream : MonoBehaviour
    {
        private const int PerSecond = 32;
        private const float Lifetime = 1.4f;
        private const int Capacity = 48;
        private readonly SpriteRenderer[] nuts = new SpriteRenderer[Capacity];
        private readonly Vector2[] velocities = new Vector2[Capacity];
        private readonly Vector2[] positions = new Vector2[Capacity];
        private int walls;
        private readonly float[] remaining = new float[Capacity];
        private Vector2 outlet;
        private SpriteRenderer frame;
        private Sprite walnut;
        private Rigidbody2D body;
        private int next;
        private float pending;
        private bool pouring;

        public void Setup(SpriteRenderer main, Sprite sprite, Vector2 rear)
        {
            frame = main;
            walnut = sprite;
            outlet = rear;
            body = GetComponent<Rigidbody2D>();
            walls = LayerMask.GetMask("Bounds");
            enabled = false;
        }

        public void Toggle()
        {
            pouring = !pouring;
            pending = pouring ? 1f : 0f;
            enabled = true;
        }

        private void Emit()
        {
            int i = next;
            next = (next + 1) % Capacity;
            // Повторно використовуємо спрайти без колайдерів і фізичних тіл.
            if (!nuts[i])
            {
                var renderer = new GameObject("Walnut").AddComponent<SpriteRenderer>();
                renderer.transform.SetParent(transform, false);
                renderer.sprite = walnut;
                nuts[i] = renderer;
            }
            var nut = nuts[i];
            nut.sortingLayerID = frame.sortingLayerID;
            nut.sortingOrder = frame.sortingOrder + 2;
            nut.enabled = true;
            nut.color = Color.white;
            nut.transform.localScale = Vector3.one * Random.Range(0.38f, 0.65f);
            nut.transform.localPosition = outlet + Vector2.up * Random.Range(-0.05f, 0.05f);
            nut.transform.localRotation = Quaternion.Euler(0, 0, Random.Range(0f, 360f));
            var launch = new Vector2(Random.Range(-2.8f, -1.2f), Random.Range(-0.6f, 0.55f));
            velocities[i] = body.GetPointVelocity(nut.transform.position)
                + (Vector2)transform.TransformVector(launch);
            positions[i] = nut.transform.position;
            remaining[i] = Lifetime;
        }

        private void LateUpdate()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            if (pouring)
            {
                pending += dt * PerSecond;
                while (pending >= 1f) { Emit(); pending -= 1f; }
            }

            bool active = false;
            for (int i = 0; i < Capacity; i++)
            {
                if (remaining[i] <= 0f) continue;
                var nut = nuts[i];
                remaining[i] -= dt;
                if (remaining[i] <= 0f) { nut.enabled = false; continue; }
                active = true;
                velocities[i] += Physics2D.gravity * dt;
                // Після вильоту рух причепа вже не зміщує горіхи.
                Vector2 step = velocities[i] * dt;
                var hit = Physics2D.Raycast(positions[i], step, step.magnitude, walls);
                if (hit.collider != null)
                {
                    positions[i] = hit.point + hit.normal * 0.05f;
                    velocities[i] = Vector2.Reflect(velocities[i], hit.normal) * 0.35f;
                    remaining[i] = Mathf.Min(remaining[i], 0.25f);
                }
                else positions[i] += step;
                nut.transform.position = positions[i];
                nut.transform.Rotate(0f, 0f, (i % 2 == 0 ? 380f : -310f) * dt);
                nut.color = new Color(1f, 1f, 1f, Mathf.Clamp01(remaining[i] * 4f));
            }
            if (!active && !pouring) enabled = false;
        }
    }
}
