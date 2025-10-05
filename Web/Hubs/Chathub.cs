using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace Web.Hubs
{
    public class Chathub:Hub
    {
        public async Task SendMessage()
        {
            // Sending the message to all connected clients
            await Clients.All.SendAsync("ReceiveMessage");//This lie of code is used to interact with all the user connected to the Hub

            //Here Client is the object of the Hub class that willl contain all the user that are connected to Sigal Hub


            //If we want to access a particular user , as the user has the userID so
            //Clients.User("user-id").SendAsync(message);


            //ReceiveMessage : is a remote cleint method that the server will call 
        }

    }
}
