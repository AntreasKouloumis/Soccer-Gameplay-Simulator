using System.Collections.Generic;
using Utilities;

namespace Gameplay
{
    public interface IObjectSimulator
    {
        public void SimulateObjects(List<Visualizable> visualizables);
    }
}