using System.Net;
using System.Net.Sockets;
using System.Text;

UdpClient server = new UdpClient(5000);

Console.WriteLine("Server started");

Dictionary<string, IPEndPoint> clients = new();
List<string> offlineMessages = new();

while (true)
{
    IPEndPoint clientEP = new IPEndPoint(IPAddress.Any, 0);
    byte[] data = server.Receive(ref clientEP);
    string msg = Encoding.UTF8.GetString(data);

    string[] p = msg.Split('|');

    if (p[0] == "REGISTER")
    {
        string nick = p[1];

        if (!clients.ContainsKey(nick))
            clients[nick] = clientEP;

        byte[] ok = Encoding.UTF8.GetBytes("OK");
        server.Send(ok, ok.Length, clientEP);

        foreach (var m in offlineMessages)
        {
            if (m.StartsWith(nick + "|"))
            {
                byte[] d = Encoding.UTF8.GetBytes(m);
                server.Send(d, d.Length, clientEP);
            }
        }
    }

    else if (p[0] == "GLOBAL")
    {
        string nick = p[1];
        string text = p[2];

        string outMsg = $"[GLOBAL] {nick}: {text}";
        byte[] d = Encoding.UTF8.GetBytes(outMsg);

        foreach (var c in clients.Values)
            server.Send(d, d.Length, c);
    }

    
    else if (p[0] == "PRIVATE")
    {
        string from = p[1];
        string to = p[2];
        string text = p[3];

        string outMsg = $"[PRIVATE] {from}: {text}";
        byte[] d = Encoding.UTF8.GetBytes(outMsg);

        if (clients.ContainsKey(to))
        {
            server.Send(d, d.Length, clients[to]);
        }
        else
        {
           
            offlineMessages.Add(to + "|" + outMsg);
        }
    }
}