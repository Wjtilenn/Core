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

        List<Socket> checkRead = new();

        while (true) {
            checkRead.Clear();
            checkRead.Add(listenfd);
            foreach (var v in clients.Values) {
                checkRead.Add(v.socket);
            }
            Socket.Select(checkRead, null, null, 1000);

            foreach (Socket s in checkRead) {
                if (s == listenfd) {
                    ReadListenfd(s);
                } else {
                    ReadClientfd(s);
                }
            }

        }
    }

    private static void ReadListenfd(Socket listenfd) {
        Console.WriteLine("[Server] Accept");

        Socket clientfd = listenfd.Accept();
        ClientState state = new(clientfd);
        clients.Add(clientfd, state);
    }

    private static bool ReadClientfd(Socket clientfd) {
        ClientState state = clients[clientfd];

        int count;
        try {
            count = clientfd.Receive(state.readBuff);
        } catch (SocketException ex) {
            clientfd.Close();
            clients.Remove(clientfd);
            Console.WriteLine($"[Server] Receive SocketException {ex}");
            return false;
        }

        if (count == 0) {
            clientfd.Close();
            clients.Remove(clientfd);
            Console.WriteLine($"[Server] Socket Close");
            return false;
        }

        string readStr = Encoding.Default.GetString(state.readBuff, 0, count);
        Console.WriteLine($"[Server] Receive: {readStr}");
        string sendStr = $"{clientfd.RemoteEndPoint} : {readStr}";
        byte[] sendBytes = Encoding.Default.GetBytes(sendStr);
        foreach (var cs in clients.Values) {
            cs.socket.Send(sendBytes);
        }
        return true;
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