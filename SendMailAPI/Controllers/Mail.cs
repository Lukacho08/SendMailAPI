using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Mvc;
using MimeKit;

namespace SendMailAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MailController : ControllerBase
    {
        private bool SendMail(string Text, string Mail,string Subject)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("", Mail));
                message.To.Add(new MailboxAddress("", Mail));
                message.Subject = Subject;

                message.Body = new TextPart("plain")
                {
                    Text = Text
                };

                using var client = new MailKit.Net.Smtp.SmtpClient();
                client.Connect("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                client.Authenticate("lukatsomaia0@gmail.com", "pcun holh qvwi lfrw");
                client.Send(message);
                client.Disconnect(true);

                return (true);
            }
            catch
            {
                return (false);
            }
        }

        [HttpGet("mail")]
        public IActionResult MailApi([FromQuery] string Input, string To, string Subject)
        {
            bool sendMailRequest = this.SendMail(Input,To,Subject);

            if (sendMailRequest)
            {
                var toReturn = new List<string>
            {
                $"Mail: Sent to {To}",
                $"Text: {Input}"
            };

                return Ok(toReturn);
            } else
            { return BadRequest("Cant Send Mail"); }

            
        }
    }
}
