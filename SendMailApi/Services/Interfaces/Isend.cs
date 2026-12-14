using SendMailApi.Models.DTOs;

namespace SendMailApi.Services.Interfaces
{
    public interface Isend
    {
        void SendMail(SendMailDto sendMailDto);
    }
}
