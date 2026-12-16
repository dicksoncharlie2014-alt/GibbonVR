using System.Collections.Generic;
using UnityEngine;

namespace GibbonVR.Networking
{
    public class GibbonRoomManager : MonoBehaviour
    {
        public List<GibbonNetworkPlayer> Players =
            new List<GibbonNetworkPlayer>();

        public int MaximumPlayers = 10;

        public bool CanJoinRoom()
        {
            return Players.Count < MaximumPlayers;
        }

        public void AddPlayer(GibbonNetworkPlayer player)
        {
            if (player == null || Players.Contains(player))
                return;

            if (CanJoinRoom())
                Players.Add(player);
        }

        public void RemovePlayer(GibbonNetworkPlayer player)
        {
            if (player != null)
                Players.Remove(player);
        }
    }
}
