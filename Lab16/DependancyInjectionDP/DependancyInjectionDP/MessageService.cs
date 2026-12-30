using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependancyInjectionDP
{
    internal class MessageService
    {
        // Shaaraf Ameen 25-ST-046
        private readonly IMessageSender _sender;

        public MessageService(IMessageSender sender)
        {
            _sender = sender;
        }

        public void Notify()
        {
            _sender.SendMessage("Your assignment has been submitted!");
        }
    }
}
