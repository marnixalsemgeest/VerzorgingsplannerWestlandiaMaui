using System;

namespace verzorgingsgravenzande.Helpers
{
    public static class Settings
    {
        public static String BaseUrl => "https://westlandia-medic.nl/"; //"https://fcmedisch.nl/" ;// "http://verzorging.vrijwilligers.svhonselersdijk.nl/";


        public static string GeneralSettings
        {
            get => Preferences.Get(nameof(GeneralSettings), string.Empty);

            set => Preferences.Set(nameof(GeneralSettings), value);

        }

    }
}
