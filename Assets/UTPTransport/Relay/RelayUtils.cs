using System;
using System.Collections.Generic;

using Unity.Networking.Transport;
using Unity.Networking.Transport.Relay;
using Unity.Services.Relay.Models;

namespace Utp
{
	public class RelayUtils
	{
		/// <summary>
		/// Construct the ServerData needed to create a RelayNetworkParameter for a host.
		/// </summary>
		/// <param name="allocation">The Allocation for the Relay Server.</param>
		/// <param name="connectionType">The type of connection to the Relay Server.</param>
		/// <returns>The RelayServerData.</returns>
		public static RelayServerData HostRelayData(Allocation allocation, RelayServerEndpoint.NetworkOptions connectionType)
		{
			//Get string from connection
			string connectionTypeString = GetStringFromConnectionType(connectionType);

            if (String.IsNullOrEmpty(connectionTypeString))
            {
				throw new ArgumentException($"ConnectionType {connectionType} is invalid");
			}

			// Select endpoint based on desired connectionType
			var endpoint = GetEndpointForConnectionType(allocation.ServerEndpoints, connectionTypeString);

			if (endpoint == null)
			{
				throw new ArgumentException($"endpoint for connectionType {connectionType} not found");
			}

			// Prepare the server endpoint using the Relay server IP and port
			// Transport 2.x copies the byte arrays and computes the nonce itself
			var relayServerData = new RelayServerData(endpoint.Host, (ushort)endpoint.Port, allocation.AllocationIdBytes,
				allocation.ConnectionData, allocation.ConnectionData, allocation.Key, connectionTypeString == "dtls");

			return relayServerData;
		}

		/// <summary>
		/// Construct the ServerData needed to create a RelayNetworkParameter for a player.
		/// </summary>
		/// <param name="allocation">The JoinAllocation for the Relay Server.</param>
		/// <param name="connectionType">The type of connection to the Relay Server.</param>
		/// <returns>The RelayServerData.</returns>
		public static RelayServerData PlayerRelayData(JoinAllocation allocation, RelayServerEndpoint.NetworkOptions connectionType)
		{
			//Get string from connection
			string connectionTypeString = GetStringFromConnectionType(connectionType);

			if (String.IsNullOrEmpty(connectionTypeString))
			{
				throw new ArgumentException($"ConnectionType {connectionType} is invalid");
			}

			// Select endpoint based on desired connectionType
			var endpoint = GetEndpointForConnectionType(allocation.ServerEndpoints, connectionTypeString);

			if (endpoint == null)
			{
				throw new ArgumentException($"endpoint for connectionType {connectionType} not found");
			}

			// Prepare the server endpoint using the Relay server IP and port
			// Transport 2.x copies the byte arrays and computes the nonce itself
			var relayServerData = new RelayServerData(endpoint.Host, (ushort)endpoint.Port, allocation.AllocationIdBytes,
				allocation.ConnectionData, allocation.HostConnectionData, allocation.Key, connectionTypeString == "dtls");

			return relayServerData;
		}

		/// <summary>
		/// Gets a network type and returns its string alternative.
		/// </summary>
		/// <param name="connectionType">The type of connection to stringify.</param>
		/// <returns>The connection type as a string.</returns>
		private static string GetStringFromConnectionType(RelayServerEndpoint.NetworkOptions connectionType)
        {
			switch(connectionType)
            {
				case (RelayServerEndpoint.NetworkOptions.Tcp): return "tcp";
				case (RelayServerEndpoint.NetworkOptions.Udp): return "udp";
				default: return String.Empty;
			}
        }

		#region Helper Methods

		private static RelayServerEndpoint GetEndpointForConnectionType(List<RelayServerEndpoint> endpoints, string connectionType)
		{
			foreach (var endpoint in endpoints)
			{
				if (endpoint.ConnectionType == connectionType)
				{
					return endpoint;
				}
			}

			return null;
		}

		#endregion
	}
}
