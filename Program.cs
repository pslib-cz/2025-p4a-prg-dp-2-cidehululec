namespace dp2_hudeccihula
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ModernAnalyticsLibrary newLib = new ModernAnalyticsLibrary();

            ILogger logger = new AnalyticsAdapter(newLib);

            logger.Log("Uživatel se přihlásil");
            logger.Log("Došlo k chybě při ukládání");
        }
    }
}
