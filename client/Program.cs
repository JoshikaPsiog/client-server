using ClientApp.View;
using ClientApp.Controller;

namespace ClientApp
{
    class Program
    {
        static void Main(string[] args)
        {
            ChatView view = new ChatView();
            ClientController controller = new ClientController(view);
            controller.StartClient();
        }
    }
}
//C:\Users\joshika.mahendrababu\source\repos\client\client