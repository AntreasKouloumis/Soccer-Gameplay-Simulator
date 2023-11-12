using System;
using Data;

namespace Simulation
{
    public class FrameEventArgs : EventArgs
    {
        public Frame Frame { get; set; }

        public FrameEventArgs(Frame frame)
        {
            Frame = frame;
        }
    }
}