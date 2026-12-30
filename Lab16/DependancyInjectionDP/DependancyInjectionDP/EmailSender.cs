using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependancyInjectionDP
{
    internal class EmailSender : IMessageSender
    {
        // Shaaraf Ameen 25-ST-046
        public void SendMessage(string message)
        {
            Console.WriteLine("Email: " + message);
        }
    }
}
