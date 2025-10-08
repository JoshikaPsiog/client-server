using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientApp.View
{
    public class ChatView
    {
        public void ShowMessage(string message)
        {
            Console.WriteLine(message);
        }

        public string GetUserInput()
        {
            Console.Write("Client: ");
            return Console.ReadLine();
        }
    }
}

