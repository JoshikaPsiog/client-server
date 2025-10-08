using System;

namespace ServerApp.View
{
    public class ChatView
    {
        public void ShowMessage(string message)
        {
            Console.WriteLine(message);
        }

        public string GetUserInput()
        {
            Console.Write("Server: ");
            return Console.ReadLine();
        }
    }
}

