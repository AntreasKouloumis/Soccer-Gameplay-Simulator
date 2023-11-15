using System.Collections.Generic;
using UnityEngine;

namespace Simulation
{
    /// <summary>
    /// Scriptable object containing the color data of the simulation.
    /// </summary>
    [CreateAssetMenu(fileName = "SimulationColorData", menuName = "Custom/SimulationColorData", order = 1)]
    public class SimulationColorData : ScriptableObject
    {
        [SerializeField, Tooltip("Team jersey colors.")]
        public List<TeamColor> teamColors = new List<TeamColor>();
        
        [SerializeField, Tooltip("Ball color.")]
        public Color ballColor;

        public Color GetTeamColorByID(int teamID)
        {
            for (int i = 0; i < teamColors.Count; i++)
                if (teamColors[i].teamID == teamID)
                    return teamColors[i].teamColor;
            Debug.LogError($"Team with id {teamID} has no color configuration.");
            return Color.white;
        }
    }
}