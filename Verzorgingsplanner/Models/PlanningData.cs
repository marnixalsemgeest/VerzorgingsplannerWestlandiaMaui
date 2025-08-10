using System.Collections.Generic;
using verzorgingsgravenzande.Models;

namespace verzorgingsgravenzande.Services
{
    public class PlanningData
    {
        public PlanningDetail PlanningDetail { get; set; }

        public int SelectedPlayer { get; set; }

        public List<Player> Players { get; set; }

        public bool EditAllowed { get; set; }

        public bool SendConfirmation { get; set; }
    }
}