using System;
using System.Threading.Tasks;
using verzorgingsgravenzande.Models;

namespace verzorgingsgravenzande.Interfaces
{
    public interface IAppointment
    {
        Task<bool> AddAppointment(PlanningDetail planning, string title, string message);
       
    }
}
