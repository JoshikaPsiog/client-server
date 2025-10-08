
namespace ServerApp.Model
{
    public class MessageModel
    {
        public string Sender { get; set; }
        public string Content { get; set; }

        public MessageModel(string sender, string content)//constructor
        {
            Sender = sender;
            Content = content;
        }
    }
}

