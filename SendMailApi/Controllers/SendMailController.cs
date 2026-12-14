using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SendMailApi.Models.DTOs;
using SendMailApi.Services.Interfaces;

namespace SendMailApi.Controllers
{
    [Route("mail")]
    [ApiController]
    public class SendMailController : ControllerBase
    {
        private readonly Isend send;

        public SendMailController(Isend send)
        {
            this.send = send;
        }
        [HttpPost]
        public IActionResult SendMail(SendMailDto sendMailDto)
        {
            send.SendMail(sendMailDto);
            return StatusCode(201,new {message="Sikeres küldés"});
        }
    }
}
