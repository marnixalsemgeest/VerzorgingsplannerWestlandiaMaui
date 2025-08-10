using System;
namespace verzorgingsgravenzande.Models
{
    public class Player    {        public int ID { get; set; }        public string VoorNaam { get; set; }        public string TussenVoegsels { get; set; }        public string AchterNaam { get; set; }        public string Adres { get; set; }        public string PostCode { get; set; }        public string Woonplaats { get; set; }        public DateTime? GeboorteDatum { get; set; }        public string GewijzigdDoor { get; set; } // will be linked to username
        public string Email { get; set; }        public string Telefoon { get; set; }        public string Verzekering { get; set; }        public string BSNNumber { get; set; }
        public string Blessures { get; set; }
        public string Dossier { get; set; }
    }
}
