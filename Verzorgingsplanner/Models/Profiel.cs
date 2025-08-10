using System;
using System.Collections.Generic;

namespace verzorgingsgravenzande.Models
{
    public class Profiel
    {
        public string UserName { get; set; }        public bool HasAdminRole { get; set; }        public bool HasContentEditorRole { get; set; }        public bool HasDefaultRole { get; set; }
        public List<Player> SelectablePlayers { get; set; }

        public string DefaultTheme { get; set; }        public int DefaultPlayer { get; set; }        public String LastLogin { get; set; }
    }
}
