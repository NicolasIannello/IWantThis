using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace IWantThis
{
    public class IWantThisMod : Mod
    {
        public static Harmony Harmony;
        public static IWantThisMod Instance;
        private IWantThisSettings Settings;
        private string buf;
        private string bufCount;
        private Vector2 scrollPosition = Vector2.zero;

        public IWantThisMod(ModContentPack content) : base(content)
        {
            Harmony = new Harmony("com.eximeisty.iwantthis");
            Harmony.PatchAll(Assembly.GetExecutingAssembly());
            Instance = this;
            this.Settings = GetSettings<IWantThisSettings>();
        }

        public static IntRange IntervalArrival => Instance.Settings.IntervalArrival;
        public static IntRange IntervalWait => Instance.Settings.IntervalWait;
        public static bool EnableCap => Instance.Settings.EnableCap;
        public static int Cap => Instance.Settings.Cap;
        public static int Count => Instance.Settings.Count;
        public static float GenMult => Instance.Settings.GenMult;
        //Categories
        public static float Xenotype => Instance.Settings.Xenotype;
        public static float Foods => Instance.Settings.Foods;
        public static float Manufactured => Instance.Settings.Manufactured;
        public static float ResourcesRaw => Instance.Settings.ResourcesRaw;
        public static float Items => Instance.Settings.Items;
        public static float Weapons => Instance.Settings.Weapons;
        public static float Apparel => Instance.Settings.Apparel;
        public static float Buildings => Instance.Settings.Buildings;
        public static float Chunks => Instance.Settings.Chunks;
        public static float Animals => Instance.Settings.Animals;
        public static float Artifacts => Instance.Settings.Artifacts;
        public static float InertRelics => Instance.Settings.InertRelics;
        public static float Neurotrainers => Instance.Settings.Neurotrainers;
        public static float Techprints => Instance.Settings.Techprints;
        public static float BodyParts => Instance.Settings.BodyParts;
        public static float Books => Instance.Settings.Books;
        public static float ItemsMisc => Instance.Settings.ItemsMisc;
        public static float Textiles => Instance.Settings.Textiles;
        public static float Medicine => Instance.Settings.Medicine;
        public static float Drugs => Instance.Settings.Drugs;
        public static float MortarShells => Instance.Settings.MortarShells;

        public override string SettingsCategory()
        {
            return "IWantThis";
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            base.DoSettingsWindowContents(inRect);

            Rect scrollRect = new Rect(inRect.x, inRect.y, inRect.width, inRect.height);
            Rect viewRect = new Rect(0f, 0f, inRect.width-20, inRect.height+900);
            Widgets.BeginScrollView(scrollRect, ref scrollPosition, viewRect);
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(viewRect);

            listing.CheckboxLabeled("IWantThis.EnableCap".Translate(), ref Settings.EnableCap);
            if (Settings.EnableCap)
            {
                listing.Label("IWantThis.Cap".Translate());
                listing.IntEntry(ref Settings.Cap, ref buf, 100);
            }
            listing.Gap();

            listing.Label("IWantThis.IntervalArrival".Translate(2, 10));
            listing.IntRange(ref Settings.IntervalArrival, 1, 30);
            listing.Gap();

            listing.Label("IWantThis.IntervalWait".Translate(8, 12));
            listing.IntRange(ref Settings.IntervalWait, 5, 48);
            listing.Gap();
            
            listing.Label("IWantThis.SettingCount".Translate());
            listing.IntEntry(ref Settings.Count, ref bufCount, 1);
            listing.Gap();

            listing.Label("IWantThis.GenMult".Translate(Settings.GenMult.ToString("F2")));
            Settings.GenMult = listing.Slider(Settings.GenMult, 0.2f, 10);
            listing.Gap();
            
            //Categories
            listing.Label("IWantThis.Mult".Translate("Xenotype".Translate(), Settings.Xenotype.ToString("F2")));
            Settings.Xenotype = listing.Slider(Settings.Xenotype, 0.2f, 10);

            listing.Label("IWantThis.Mult".Translate(ThingCategoryDefOf.Foods.LabelCap, Settings.Foods.ToString("F2")));
            Settings.Foods = listing.Slider(Settings.Foods, 0.2f, 10);
            
            listing.Label("IWantThis.Mult".Translate(ThingCategoryDefOf.Manufactured.LabelCap, Settings.Manufactured.ToString("F2")));
            Settings.Manufactured = listing.Slider(Settings.Manufactured, 0.2f, 10);

            listing.Label("IWantThis.Mult".Translate(ThingCategoryDefOf.ResourcesRaw.LabelCap, Settings.ResourcesRaw.ToString("F2")));
            Settings.ResourcesRaw = listing.Slider(Settings.ResourcesRaw, 0.2f, 10);

            listing.Label("IWantThis.Mult".Translate(ThingCategoryDefOf.Items.LabelCap, Settings.Items.ToString("F2")));
            Settings.Items = listing.Slider(Settings.Items, 0.2f, 10);

            listing.Label("IWantThis.Mult".Translate(ThingCategoryDefOf.Weapons.LabelCap, Settings.Weapons.ToString("F2")));
            Settings.Weapons = listing.Slider(Settings.Weapons, 0.2f, 10);

            listing.Label("IWantThis.Mult".Translate(ThingCategoryDefOf.Apparel.LabelCap, Settings.Apparel.ToString("F2")));
            Settings.Apparel = listing.Slider(Settings.Apparel, 0.2f, 10);

            listing.Label("IWantThis.Mult".Translate(ThingCategoryDefOf.Buildings.LabelCap, Settings.Buildings.ToString("F2")));
            Settings.Buildings = listing.Slider(Settings.Buildings, 0.2f, 10);

            listing.Label("IWantThis.Mult".Translate(ThingCategoryDefOf.Chunks.LabelCap, Settings.Chunks.ToString("F2")));
            Settings.Chunks = listing.Slider(Settings.Chunks, 0.2f, 10);

            listing.Label("IWantThis.Mult".Translate(ThingCategoryDefOf.Animals.LabelCap, Settings.Animals.ToString("F2")));
            Settings.Animals = listing.Slider(Settings.Animals, 0.2f, 10);

            listing.Label("IWantThis.Mult".Translate(IWantThis_DefOf.Artifacts.LabelCap, Settings.Artifacts.ToString("F2")));
            Settings.Artifacts = listing.Slider(Settings.Artifacts, 0.2f, 10);

            listing.Label("IWantThis.Mult".Translate(IWantThis_DefOf.InertRelics.LabelCap, Settings.InertRelics.ToString("F2")));
            Settings.InertRelics = listing.Slider(Settings.InertRelics, 0.2f, 10);

            listing.Label("IWantThis.Mult".Translate(ThingCategoryDefOf.Neurotrainers.LabelCap, Settings.Neurotrainers.ToString("F2")));
            Settings.Neurotrainers = listing.Slider(Settings.Neurotrainers, 0.2f, 10);

            listing.Label("IWantThis.Mult".Translate(ThingCategoryDefOf.Techprints.LabelCap, Settings.Techprints.ToString("F2")));
            Settings.Techprints = listing.Slider(Settings.Techprints, 0.2f, 10);

            listing.Label("IWantThis.Mult".Translate(ThingCategoryDefOf.BodyParts.LabelCap, Settings.BodyParts.ToString("F2")));
            Settings.BodyParts = listing.Slider(Settings.BodyParts, 0.2f, 10);

            listing.Label("IWantThis.Mult".Translate(IWantThis_DefOf.Books.LabelCap, Settings.Books.ToString("F2")));
            Settings.Books = listing.Slider(Settings.Books, 0.2f, 10);

            listing.Label("IWantThis.Mult".Translate(IWantThis_DefOf.ItemsMisc.LabelCap, Settings.ItemsMisc.ToString("F2")));
            Settings.ItemsMisc = listing.Slider(Settings.ItemsMisc, 0.2f, 10);

            listing.Label("IWantThis.Mult".Translate(ThingCategoryDefOf.Textiles.LabelCap, Settings.Textiles.ToString("F2")));
            Settings.Textiles = listing.Slider(Settings.Textiles, 0.2f, 10);

            listing.Label("IWantThis.Mult".Translate(ThingCategoryDefOf.Medicine.LabelCap, Settings.Medicine.ToString("F2")));
            Settings.Medicine = listing.Slider(Settings.Medicine, 0.2f, 10);

            listing.Label("IWantThis.Mult".Translate(ThingCategoryDefOf.Drugs.LabelCap, Settings.Drugs.ToString("F2")));
            Settings.Drugs = listing.Slider(Settings.Drugs, 0.2f, 10);

            listing.Label("IWantThis.Mult".Translate(IWantThis_DefOf.MortarShells.LabelCap, Settings.MortarShells.ToString("F2")));
            Settings.MortarShells = listing.Slider(Settings.MortarShells, 0.2f, 10);

            listing.Gap(12f);
            if (listing.ButtonText("IWantThis.Reset".Translate()))
            {
                //Log.Message(Settings.EnableCap);
                Settings.EnableCap = false;
                Settings.Cap = 30000;
                Settings.IntervalArrival = new IntRange(2, 10);
                Settings.IntervalWait = new IntRange(8, 12);
                Settings.Count = 3;
                buf = "30000";
                bufCount = "3";
                Settings.GenMult = 1;
                //Categories
                Settings.Xenotype = 1;
                Settings.Foods = 1;
                Settings.Manufactured = 1;
                Settings.ResourcesRaw = 1;
                Settings.Items = 1;
                Settings.Weapons = 1;
                Settings.Apparel = 1;
                Settings.Buildings = 1;
                Settings.Chunks = 1;
                Settings.Animals = 1;
                Settings.Artifacts = 1;
                Settings.InertRelics = 1;
                Settings.Neurotrainers = 1;
                Settings.Techprints = 1;
                Settings.BodyParts = 1;
                Settings.Books = 1;
                Settings.ItemsMisc = 1;
                Settings.Textiles = 1;
                Settings.Medicine = 1;
                Settings.Drugs = 1;
                Settings.MortarShells = 1;
            }

            listing.Gap(24f);
            if (listing.ButtonText("IWantThis.ResetBounty".Translate()))
            {
                if(Current.ProgramState == ProgramState.Playing) WorldComponent_IWantThis.Instance.ActiveBounty = false;
            }

            listing.End();
            Widgets.EndScrollView();
        }
    }

    public class IWantThisSettings : ModSettings
    {
        public IntRange IntervalArrival = new IntRange(2, 10);
        public IntRange IntervalWait = new IntRange(8, 12);
        public bool EnableCap = false;
        public int Cap = 30000;
        public int Count = 3;
        public float GenMult = 1;
        //Categories
        public float Xenotype = 1;
        public float Foods = 1;
        public float Manufactured = 1;
        public float ResourcesRaw = 1;
        public float Items = 1;
        public float Weapons = 1;
        public float Apparel = 1;
        public float Buildings = 1;
        public float Chunks = 1;
        public float Animals = 1;
        public float Artifacts = 1;
        public float InertRelics = 1;
        public float Neurotrainers = 1;
        public float Techprints = 1;
        public float BodyParts = 1;
        public float Books = 1;
        public float ItemsMisc = 1;
        public float Textiles = 1;
        public float Medicine = 1;
        public float Drugs = 1;
        public float MortarShells = 1;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref IntervalArrival, nameof(IntervalArrival), new IntRange(2, 10));
            Scribe_Values.Look(ref IntervalWait, nameof(IntervalWait), new IntRange(8, 12));
            Scribe_Values.Look(ref EnableCap, nameof(EnableCap), false);
            Scribe_Values.Look(ref Cap, nameof(Cap), 30000);
            Scribe_Values.Look(ref Count, nameof(Count), 3);
            Scribe_Values.Look(ref GenMult, nameof(GenMult), 1);
            //Categories
            Scribe_Values.Look(ref Xenotype, nameof(Xenotype), 1);
            Scribe_Values.Look(ref Foods, nameof(Foods), 1);
            Scribe_Values.Look(ref Manufactured, nameof(Manufactured), 1);
            Scribe_Values.Look(ref ResourcesRaw, nameof(ResourcesRaw), 1);
            Scribe_Values.Look(ref Items, nameof(Items), 1);
            Scribe_Values.Look(ref Weapons, nameof(Weapons), 1);
            Scribe_Values.Look(ref Apparel, nameof(Apparel), 1);
            Scribe_Values.Look(ref Buildings, nameof(Buildings), 1);
            Scribe_Values.Look(ref Chunks, nameof(Chunks), 1);
            Scribe_Values.Look(ref Animals, nameof(Animals), 1);
            Scribe_Values.Look(ref Artifacts, nameof(Artifacts), 1);
            Scribe_Values.Look(ref InertRelics, nameof(InertRelics), 1);
            Scribe_Values.Look(ref Neurotrainers, nameof(Neurotrainers), 1);
            Scribe_Values.Look(ref Techprints, nameof(Techprints), 1);
            Scribe_Values.Look(ref BodyParts, nameof(BodyParts), 1);
            Scribe_Values.Look(ref Books, nameof(Books), 1);
            Scribe_Values.Look(ref ItemsMisc, nameof(ItemsMisc), 1);
            Scribe_Values.Look(ref Textiles, nameof(Textiles), 1);
            Scribe_Values.Look(ref Medicine, nameof(Medicine), 1);
            Scribe_Values.Look(ref Drugs, nameof(Drugs), 1);
            Scribe_Values.Look(ref MortarShells, nameof(MortarShells), 1);
        }
    }
}