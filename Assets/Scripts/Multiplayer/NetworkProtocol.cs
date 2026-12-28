using Riptide;

namespace Multiplayer
{
    // Decides which builds can play together. Application.version is only the label shown in the menu.
    // Bump Version when message IDs, field order or types, or the meaning of synced data change.
    public static class NetworkProtocol
    {
        // Merge 1 hosts can rotate into Evade, which stable V2.1 clients cannot load.
        public const int Version = 3;

        public const string LobbyKey = "ProtocolVersion";

        // Only the joining client negotiates. Hosts always advertise and require Version.
        public static int ClientVersion { get; private set; } = Version;

        public static bool CanJoin(int advertised) => advertised == 1 || advertised == Version;

        public static Message ConnectMessage(int advertised = Version)
        {
            if (!CanJoin(advertised)) throw new System.ArgumentOutOfRangeException(nameof(advertised));
            ClientVersion = advertised;
            return Message.Create().AddInt(advertised);
        }

        // Protocol 1 ends SpawnPlayer at Cash and TakeHealth at current HP.
        public static (int health, int maximum) ReadSpawnHealth(Message message, int health, int maximum)
        {
            if (ClientVersion == 1) return (health, maximum);
            return (message.GetInt(), message.GetInt());
        }

        public static int ReadHealMaximum(Message message, int maximum) =>
            ClientVersion == 1 ? maximum : message.GetInt();

        public static bool IsCompatible(Message connectMessage) =>
            connectMessage.UnreadLength >= sizeof(int) && connectMessage.GetInt() == Version;
    }
}
