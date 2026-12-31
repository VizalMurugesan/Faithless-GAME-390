
using System.Collections.Generic;

using UnityEngine;

public class Team 
{
    private List<GameObject> playersInTeam;

    public Room CurrentRoom; 
    public Team(List<GameObject> players = null)
    {
        playersInTeam = players ?? new List<GameObject>();
    }

    // Add a player
    public void AddPlayer(GameObject player)
    {
        if (!playersInTeam.Contains(player))
            playersInTeam.Add(player);
    }

    // Remove a player
    public void RemovePlayer(GameObject player)
    {
        if (playersInTeam.Contains(player))
        {
            playersInTeam.Remove(player);
            if(playersInTeam.Count == 0) {Director.Instance.Teams.Remove(this); }
            Debug.Log("removed player" + player.name);
        }
            
    }

    // Get all players
    public List<GameObject> GetPlayers()
    {
        return playersInTeam;
    }

    // Calculate the midpoint of all players
    public Vector3 GetMidpoint()
    {
        if (playersInTeam.Count == 0)
            return Vector3.zero;

        Vector3 sum = Vector3.zero;
        int validCount = 0;

        foreach (var player in playersInTeam)
        {
            if (player != null)
            {
                sum += player.transform.position;
                validCount++;
            }
        }

        if (validCount > 0)
        {
            return sum / validCount;
        }
        else
        {
            return Vector3.zero;
        }
    }

    // Optional: count of players
    public int Count()
    {
        return playersInTeam.Count;
    }
}
