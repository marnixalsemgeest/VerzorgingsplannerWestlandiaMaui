using System.Collections.Generic;
using verzorgingsgravenzande.Models;

namespace verzorgingsgravenzande.Services
{
    public class UserInfo
    {
        public string UserName { get; set; }
        public bool HasAdminRole { get; set; }
        public bool HasContentEditorRole { get; set; }
        public string PlayerFullName { get; set; }
        public List<int> Tables { get; set; }
        public int DefaultPlayer { get; set; }
        public List<Player> SelectablePlayers { get; set; }
    }
}