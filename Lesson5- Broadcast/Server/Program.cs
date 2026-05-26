using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

class Program
{
    static UdpClient client = new UdpClient();
    static IPEndPoint server = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 5000);

    static void Main()
    {
        Console.Write("Nick: ");
        string nick = Console.ReadLine();

        Console.Write("Color: ");
        string color = Console.ReadLine();

        string reg = $"REGISTER|{nick}|{color}";
        byte[] r = Encoding.UTF8.GetBytes(reg);
        client.Send(r, r.Length, server);

        new Thread(() => ReceiveMessages()).Start();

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
    }

    static void ReceiveMessages()
    {
        while (true)
        {
            try
            {
                IPEndPoint ep = new IPEndPoint(IPAddress.Any, 0);

                byte[] data = client.Receive(ref ep);
                string msg = Encoding.UTF8.GetString(data);

                string time = DateTime.Now.ToString("HH:mm:ss");

                Console.Write("[");
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write(time);
                Console.ResetColor();
                Console.Write("] ");

                int first = msg.IndexOf(']');

                if (first != -1)
                {
                    string rest = msg.Substring(first + 1).Trim();
                    int colon = rest.IndexOf(':');

                    if (colon != -1)
                    {
                        string nick = rest.Substring(0, colon);
                        string text = rest.Substring(colon + 1);

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write(nick);
                        Console.ResetColor();
                        Console.Write(":");
                        Console.WriteLine(text);
                    }
                    else
                    {
                        Console.WriteLine(msg);
                    }
                }
                else
                {
                    Console.WriteLine(msg);
                }
            }
            catch (SocketException)
            {
                continue;
            }
            catch (ObjectDisposedException)
            {
                break;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}