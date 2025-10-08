using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

using ServerApp.Model;
using ServerApp.View;

namespace ServerApp.Controller
{
    public class ServerController
    {
        private readonly ChatView _view;

        public ServerController(ChatView view)
        {
            _view = view;
        }

        public void StartServer()
        {
            try
            {
                TcpListener server = new TcpListener(IPAddress.Parse("127.0.0.1"), 8888);
                server.Start();
                _view.ShowMessage("Server started on localhost:8888...");
                _view.ShowMessage("Waiting for client connection...");

                TcpClient client = server.AcceptTcpClient();
                _view.ShowMessage("Client connected!");

                NetworkStream stream = client.GetStream();

                while (true)
                {
                    // Receive message
                    byte[] buffer = new byte[1024];
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    string clientMsg = Encoding.ASCII.GetString(buffer, 0, bytesRead);
                    if (clientMsg.ToLower() == "exit") break;

                    MessageModel received = new MessageModel("Client", clientMsg);
                    _view.ShowMessage($"{received.Sender}: {received.Content}");

                    // Reply
                    string reply = _view.GetUserInput();
                    byte[] replyData = Encoding.ASCII.GetBytes(reply);
                    stream.Write(replyData, 0, replyData.Length);

                    if (reply.ToLower() == "exit") break;
                }

                client.Close();
                server.Stop();
                _view.ShowMessage("Server stopped.");
            }
            catch (Exception ex)
            {
                _view.ShowMessage("Error: " + ex.Message);
            }
        }
    }
}
