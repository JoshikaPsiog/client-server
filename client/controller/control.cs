using System;
using System.Net.Sockets;
using System.Text;
using ClientApp.Model;
using ClientApp.View;

namespace ClientApp.Controller
{
    public class ClientController
    {
        private readonly ChatView _view;

        public ClientController(ChatView view)//construtor
        {
            _view = view;
        }

        public void StartClient()
        {
            try
            {
                TcpClient client = new TcpClient("127.0.0.1", 8888);
                _view.ShowMessage("Connected to server at localhost:8888");

                NetworkStream stream = client.GetStream();

                while (true)
                {
                    // Send message
                    string msg = _view.GetUserInput();
                    MessageModel message = new MessageModel("Client", msg);
                    byte[] data = Encoding.ASCII.GetBytes(message.Content);
                    stream.Write(data, 0, data.Length);

                    if (msg.ToLower() == "exit") break;

                    // Receive reply
                    byte[] buffer = new byte[1024];
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    string reply = Encoding.ASCII.GetString(buffer, 0, bytesRead);

                    MessageModel serverReply = new MessageModel("Server", reply);
                    _view.ShowMessage($"{serverReply.Sender}: {serverReply.Content}");

                    if (reply.ToLower() == "exit") break;
                }

                client.Close();
                _view.ShowMessage("Disconnected from server.");
            }
            catch (Exception ex)
            {
                _view.ShowMessage("Error: " + ex.Message);
            }
        }
    }
}

