using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.Security.Authentication.OnlineId;
using System.Runtime.InteropServices.WindowsRuntime;
namespace DeviceToken
{
    class Program
    {
        static void Main(string[] args)
        {
            string service;
            if (args.Length == 0)
            {
                service = "enterpriseregistration.windows.net";
            }
            else
            {
                service = args[0];
            }
            Task.Run(async () =>
            {
                OnlineIdSystemAuthenticatorForUser auth = OnlineIdSystemAuthenticator.Default;
                OnlineIdServiceTicketRequest req = new OnlineIdServiceTicketRequest(
                    $"service::{service}::MBI_SSL");
                auth.ApplicationId = new Guid("98D5C072-656C-4720-AC21-B85E2ACBBE88");
                OnlineIdSystemTicketResult res = await auth.GetTicketAsync(req);
                Console.WriteLine(res.Identity.Id);
                Console.WriteLine(res.Identity.Ticket.Value);
            }).GetAwaiter().GetResult();
        }
    }
}
