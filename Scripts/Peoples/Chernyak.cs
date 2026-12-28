namespace DUMod
{
    public static class Chernyak
    {
        public static void Register()
        {
            var regular = ChernyakSkin.Load("Sprites/Peoples/skin_chio.png");
            var photo = ChernyakSkin.Load("Sprites/Peoples/skin_chio_photo.png");

            ModAPI.Register(new Modification
            {
                OriginalItem = ModAPI.FindSpawnable("Human"),
                NameOverride = "Chernyak",
                DescriptionOverride = "Ілля Черняк, ккн_чіо. Може бути як лисим(як ірл), так і волосатим(як на фото).",
                CategoryOverride = ModAPI.FindCategory("Entities"),
                ThumbnailOverride = ModAPI.LoadSprite("Sprites/Peoples/thumb_chio.png"),
                AfterSpawn = instance =>
                {
                    if (instance == null) return;
                    var person = instance.GetComponent<PersonBehaviour>();
                    SkinToggle.Setup(person, regular.Body, photo.Body,
                        "DUMod.Chernyak.ToggleSkin", "Зробити як на фото",
                        skin => (skin == photo.Body ? photo : regular).ApplyDetails(person));
                }
            });
        }
    }
}
