using System;
using UnityEngine;

namespace Simulation
{
    /// <summary>
    /// Jersey color data associated to a team.
    /// </summary>
    [Serializable]
    public struct TeamColor
    {
        [SerializeField, Tooltip("Team name.")]
        public string name;
        
        [SerializeField, Tooltip("Team ID.")]
        public int teamID;
        
        [SerializeField, Tooltip("Team jersey color.")]
        public Color teamColor;
    }
}