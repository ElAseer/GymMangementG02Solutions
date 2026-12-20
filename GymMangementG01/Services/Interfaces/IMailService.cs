using GymMangement.MailHelpers;
using System.ComponentModel.DataAnnotations;

namespace GymMangement.Services.Interfaces
{
    public interface IMailService
    {
        Task SendEmail(Email email );
    }
}
