using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AprilsDayAtFools
{
    public static class AbyssCheck
    {
        public static bool IsAbyss
        {
            get
            {
                return LoadedAssetsHandler.LoadedZoneDBs.ContainsKey("TheAbyss");
            }
        }
        public static bool IsDeathmatch
        {
            get
            {
                return IsAbyss && !(!LoadedAssetsHandler.LoadedEnemyBundles.Keys.Contains("Deathmatch_BOSS") && LoadedAssetsHandler.LoadEnemyBundle("Deathmatch_BOSS") == null);
            }
        }
    }
}
