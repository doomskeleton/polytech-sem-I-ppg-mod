using UnityEngine;

namespace DUMod
{
    public static class SkinToggle
    {
        public static void Setup(PersonBehaviour person, Texture2D regular, Texture2D alternate,
            string id, string alternateLabel, System.Action<Texture2D> afterApply = null)
        {
            if (person == null || person.Limbs == null) return;

            var initial = regular != null ? regular : alternate;
            if (initial == null) return;
            person.SetBodyTextures(initial, null, null, 1f);
            if (afterApply != null) afterApply(initial);
            if (regular == null || alternate == null) return;

            // Усі частини тіла одного персонажа мають спільний перемикач.
            bool isAlternate = false;
            int lastFrame = -1;
            var toggle = new ContextMenuButton(
                id,
                () => isAlternate ? "Повернути звичайний вигляд" : alternateLabel,
                "Змінити вигляд персонажа",
                () =>
                {
                    // При груповому виділенні гра може викликати дію для кожної кінцівки.
                    if (person == null || lastFrame == Time.frameCount) return;
                    lastFrame = Time.frameCount;
                    isAlternate = !isAlternate;
                    var current = isAlternate ? alternate : regular;
                    person.SetBodyTextures(current, null, null, 1f);
                    if (afterApply != null) afterApply(current);
                });

            foreach (var limb in person.Limbs)
            {
                if (limb == null || limb.PhysicalBehaviour == null) continue;
                limb.PhysicalBehaviour.ContextMenuOptions.Buttons.Add(toggle);
            }
        }
    }
}
