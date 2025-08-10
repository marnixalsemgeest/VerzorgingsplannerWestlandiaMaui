using System;
namespace verzorgingsgravenzande.Models
{
    public class PlanningDetailUpdate    {        public String StartTime { get; set; }        public String EndTime { get; set; }        public String Comments { get; set; }        public int Table { get; set; }        public int PersonId { get; set; }        public int Id { get; set; }        public int SendConfirmation { get; set; }    }

    public class PlanningDetail    {        public int ID { get; set; }        public bool EditAllowed { get; set; }        public DateTime StartTime { get; set; }        public DateTime EndTime { get; set; }        public int PlayerID { get; set; }        public virtual Player Player { get; set; }        public int Table { get; set; }        public string Comments
        {
            get; set;
        }        public string ChangedBy { get; set; } // will be linked to username
    }
}
