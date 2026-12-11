using System.Net.Sockets;

public class ClientState {
    public Socket socket;
    public byte[] readBuff = new byte[1024];

    public ClientState(Socket socket) {
        this.socket = socket;
    }
}