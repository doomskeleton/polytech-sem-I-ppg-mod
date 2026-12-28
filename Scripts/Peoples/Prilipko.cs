namespace DUMod
{
    public static class Prilipko
    {
        public static void Register()
        {
            var skin = ModAPI.LoadTexture("Sprites/Peoples/skin_P.png");
            var tsar = ModAPI.LoadTexture("Sprites/Peoples/skin_P_tsar.png");
            ModAPI.Register(new Modification
            {
                OriginalItem = ModAPI.FindSpawnable("Human"),
                NameOverride = "Prilipko",
                DescriptionOverride = "Пріліпко Олександр ІванОвич",
                CategoryOverride = ModAPI.FindCategory("Entities"),
                ThumbnailOverride = ModAPI.LoadSprite("Sprites/Peoples/thumb_P.png"),
                AfterSpawn = instance =>
                {
                    if (instance == null) return;
                    var person = instance.GetComponent<PersonBehaviour>();
                    if (person == null) return;

                    SkinToggle.Setup(person, skin, tsar, "DUMod.Prilipko.ToggleSkin", "Стати царем");
                    instance.transform.localScale *= 1.08f;
                    if (instance.GetComponent<Immortality>() == null)
                        instance.AddComponent<Immortality>();
                }
            });
        }
    }
}
