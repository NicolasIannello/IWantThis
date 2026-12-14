using RimWorld;
using Verse;

namespace IWantThis
{

    [DefOf]
    public class IWantThis_DefOf
    {
        public static QuestScriptDef IWantThis_BountyQuest;
        //public static QuestScriptDef IWantThis_test;
        public static ThingCategoryDef Artifacts;
        public static ThingCategoryDef InertRelics;
        public static ThingCategoryDef Books;
        public static ThingCategoryDef ItemsMisc;
        public static ThingCategoryDef MortarShells;

        static IWantThis_DefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(IWantThis_DefOf));
        }
    }
}