namespace DUMod
{
    public class ModEntry
    {
        // Карти реєструються в меню, до запуску ігрової сцени.
        public static void OnLoad()
        {
            MapDU.Register();
        }

        public static void Main()
        {
            Prilipko.Register();
            Chernyak.Register();
            Grobovozka.Register();
            Tychka.Register();
            LaserSphere.Register();
        }
    }
}