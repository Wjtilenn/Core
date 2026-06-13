using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class MainCLass {

    public const string ip = "127.0.0.1";
    public const int Host = 8888;

    public static void Main(string[] args) {
        Socket listenfd = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        
        IPAddress ipAdr = IPAddress.Parse(ip);
        IPEndPoint ipEp = new IPEndPoint(ipAdr, Host);
        listenfd.Bind(ipEp);

        listenfd.Listen(0);
        Console.WriteLine("[Server] 启动成功");

        while (true) {
            
            Socket connfd = listenfd.Accept();
            Console.WriteLine("[Server] Accept");

            byte[] readBuffs = new byte[1024];
            int count = connfd.Receive(readBuffs);
            string readStr = Encoding.Default.GetString(readBuffs, 0, count);
            Console.WriteLine($"[Server] 接收: {readStr}");

            byte[] sendBytes = Encoding.Default.GetBytes(readStr);
            connfd.Send(sendBytes);

        }

    }

}