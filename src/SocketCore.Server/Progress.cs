using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class MainCLass {

    public const string ip = "127.0.0.1";
    public const int Host = 8888;

    static Socket listenfd;
    static readonly Dictionary<Socket, ClientState> clients = new();

    public static void Main(string[] args) {
        listenfd = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

        IPAddress ipAdr = IPAddress.Parse(ip);
        IPEndPoint ipEp = new IPEndPoint(ipAdr, Host);
        listenfd.Bind(ipEp);

        listenfd.Listen(0);
        Console.WriteLine("[Server] 启动成功");

        listenfd.BeginAccept(AcceptCallback, listenfd);

        Console.ReadLine();
    }

    public static void AcceptCallback(IAsyncResult ar) {
        try {
            Console.WriteLine("[Server] Accept");

            if (ar.AsyncState is not Socket listenfd) {
                Console.WriteLine("[Server] Accept fail: AsyncState is not a Socket");
                return;
            }
            Socket clientfd = listenfd.EndAccept(ar);
            ClientState state = new (clientfd);
            clients.Add(clientfd, state);
            clientfd.BeginReceive(state.readBuff, 0, 1024, 0, ReceiveCallback, state);

            listenfd.BeginAccept(AcceptCallback, listenfd);
        } catch (SocketException ex) {
            Console.WriteLine($"[Server] Socket Accept fail: {ex}");
        }
    }

    public static void ReceiveCallback(IAsyncResult ar) {
        try {
            if (ar.AsyncState is not ClientState state) {
                Console.WriteLine("[Server] Receive fail: AsyncState is not a ClientState");
                return;
            }
            Socket clientfd = state.socket;
            int count = clientfd.EndReceive(ar);
            // 客户端关闭
            if (count == 0) {
                clientfd.Close();
                clients.Remove(clientfd);
                Console.WriteLine($"[Server] Socket Close");
                return;
            }

            string recvStr = Encoding.Default.GetString(state.readBuff, 0, count);
            byte[] sendBytes = Encoding.Default.GetBytes(recvStr);
            clientfd.Send(sendBytes);
            clientfd.BeginReceive(state.readBuff, 0, 1024, 0, ReceiveCallback, state);
            
        } catch (SocketException ex) {
            Console.WriteLine($"[Server] Socket Receive fail: {ex}");
        }
    }

}