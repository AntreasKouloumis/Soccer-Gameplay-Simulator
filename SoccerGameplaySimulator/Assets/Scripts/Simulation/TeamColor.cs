using System;
using UnityEngine;

namespace Simulation
{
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