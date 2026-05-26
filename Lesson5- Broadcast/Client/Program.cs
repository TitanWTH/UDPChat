using System.Net;
using System.Net.Sockets;
using System.Text;

UdpClient client = new UdpClient();

IPEndPoint server = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 5000);

Console.Write("Nick: ");
string nick = Console.ReadLine();

Console.Write("Color: ");
string color = Console.ReadLine();

string reg = $"REGISTER|{nick}|{color}";
byte[] r = Encoding.UTF8.GetBytes(reg);
client.Send(r, r.Length, server);

new Thread(() =>
{
    while (true)
    {
        IPEndPoint ep = new IPEndPoint(IPAddress.Any, 0);
        byte[] d = client.Receive(ref ep);
        Console.WriteLine(Encoding.UTF8.GetString(d));
    }
}).Start();

while (true)
{
    Console.WriteLine("1 - global");
    Console.WriteLine("2 - private");

    string c = Console.ReadLine();

    if (c == "1")
    {
        Console.Write("text: ");
        string t = Console.ReadLine();

        string m = $"GLOBAL|{nick}|{t}";
        byte[] d = Encoding.UTF8.GetBytes(m);
        client.Send(d, d.Length, server);
    }
    else
    {
        Console.Write("to: ");
        string to = Console.ReadLine();

        Console.Write("text: ");
        string t = Console.ReadLine();

        string m = $"PRIVATE|{nick}|{to}|{t}";
        byte[] d = Encoding.UTF8.GetBytes(m);
        client.Send(d, d.Length, server);
    }
}