using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AprilsDayAtFools
{
    public static class DoulaCheck
    {
        public static bool IsDoula
        {
            get
            {
                return LoadedAssetsHandler.LoadedEnemies.ContainsKey("Doula_BOSS") && LoadedAssetsHandler.GetEnemy("Doula_BOSS") != null && !LoadedAssetsHandler.GetEnemy("Doula_BOSS").Equals(null);
            }
        }
    }
}
