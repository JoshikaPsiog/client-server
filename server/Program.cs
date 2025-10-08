using ServerApp.View;
using ServerApp.Controller;

namespace ServerApp
{
    class Program
    {
        static void Main(string[] args)
        {
            ChatView view = new ChatView();
            ServerController controller = new ServerController(view);
            controller.StartServer();
        }
    }
}
