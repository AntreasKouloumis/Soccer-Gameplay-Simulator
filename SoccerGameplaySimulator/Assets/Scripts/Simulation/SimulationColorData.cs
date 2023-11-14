using System;
using System.Collections.Generic;
using UnityEngine;

namespace Simulation
{
    [Serializable]
    public class SimulationColorData
    {
        [SerializeField, Tooltip("Team jersey colors.")]
        public List<TeamColor> teamColors = new List<TeamColor>();
        
        [SerializeField, Tooltip("Color of the ball.")]
        public Color ballColor;

        public Color GetTeamColorByID(int teamID)
        {
            for (int i = 0; i < teamColors.Count; i++)
                if (teamColors[i].teamID == teamID)
                    return teamColors[i].teamColor;
            Debug.LogError($"Team with id {teamID} has no color configuration.");
            return Color.clear;
        }
    }
}