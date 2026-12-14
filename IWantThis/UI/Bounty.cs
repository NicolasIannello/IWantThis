using RimWorld;
using RimWorld.Planet;
using RimWorld.QuestGen;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace IWantThis.UI
{
    public class Bounty : Window
    {
        public Map Map;
        private readonly string gold = "IWantThis.Misc".Translate(ThingDefOf.Gold.LabelCap);
        private readonly string silver = "IWantThis.Misc".Translate(ThingDefOf.Silver.LabelCap);
        private readonly string option1 = "ItemsTab".Translate();
        private readonly string option2 = "TabPenAnimals".Translate();
        private readonly string option3 = "Xenotype".Translate();
        private readonly string option4 = "Buildings".Translate();
        private readonly string material= "ShowMaterials".Translate();
        private string selectedOption = "ItemsTab".Translate();
        private Def bountyTarget = null;
        private ThingDef bountyMaterial = null;
        private string materialName = null;
        private int bountyPrice = 0;
        private int bountyPriceCount = 0;
        private int finalPrice = 0;
        private int count = 1;
        private int maxCount = IWantThisMod.Count;
        private string buf;
        private int goldC = 0;
        private int silverC = 0;
        private float wealth = 0;
        private string category;

        public Bounty(Map map)
        {
            forcePause = true;
            doCloseButton = false;
            doCloseX = true;
            closeOnAccept = false;
            closeOnCancel = true;
            absorbInputAroundWindow = true;
            closeOnClickedOutside = false;
            soundAppear = SoundDefOf.CommsWindow_Open;
            soundClose = SoundDefOf.CommsWindow_Close;
            soundAmbient = SoundDefOf.RadioComms_Ambience;
            Map = map;
        }

        public override Vector2 InitialSize => new Vector2(576,817);

        public override void PostOpen()
        {
            base.PostOpen();
            Map.listerThings.ThingsOfDef(ThingDefOf.Silver).ForEach(t => silverC += t.stackCount);
            //Map.listerThings.ThingsOfDef(ThingDefOf.Gold).ForEach(t => goldC += t.stackCount);

            wealth = ThingDefOf.Silver.BaseMarketValue * silverC + ThingDefOf.Gold.BaseMarketValue * goldC;
        }

        public override void DoWindowContents(Rect inRect)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);

            Text.Anchor = TextAnchor.MiddleCenter;
            Text.Font = GameFont.Medium;
            Rect labelRect = listing.GetRect(40f);
            Widgets.Label(labelRect, "IWantThis.PlaceBounty".Translate(""));
            Text.Font = GameFont.Small;
            Text.Anchor = TextAnchor.UpperLeft;

            Widgets.Label(labelRect, "IWantThis.Reputation".Translate(WorldComponent_IWantThis.Instance.Reputation));

            Rect labelRect2 = listing.GetRect(35f);
            if (Widgets.ButtonText(labelRect2, selectedOption))
            {
                List<FloatMenuOption> options = new List<FloatMenuOption>
                {
                    new FloatMenuOption(option1, () => selectedOption = option1),
                    new FloatMenuOption(option2, () => selectedOption = option2),
                    new FloatMenuOption(option4, () => selectedOption = option4),
                };

                if (ModsConfig.BiotechActive) options.Add(new FloatMenuOption(option3, () => selectedOption = option3));

                Find.WindowStack.Add(new FloatMenu(options));
            }
            listing.Gap();

            Rect labelRect3 = listing.GetRect(35f);
            if (Widgets.ButtonText(labelRect3, "IWantThis.Select".Translate(selectedOption)))
            {
                Find.WindowStack.Add(new Selector(delegate (Def chosenThing)
                {
                    bountyTarget = chosenThing;
                    bountyMaterial = null;
                    materialName = null;
                    if (bountyTarget is ThingDef thingDef2)
                    {
                        ThingCategoryDef thingCategory = ((ThingDef)bountyTarget).FirstThingCategory;
                        bool flag = true;
                        do
                        {
                            if (thingCategory.parent == ThingCategoryDefOf.Root ||
                                thingCategory.parent == ThingCategoryDefOf.Items ||
                                thingCategory.parent == ThingCategoryDefOf.Manufactured)
                                flag = false;
                            else
                                thingCategory = thingCategory.parent;
                        } while (flag);
                        category = thingCategory.LabelCap;
                        bountyPrice = (int)Math.Ceiling((thingDef2.BaseMarketValue * 1.75f) + (thingDef2.isTechHediff ? 500 : 0) + (thingDef2.IsMedicine ? 50 : 0));
                        if(thingCategory == ThingCategoryDefOf.Foods) bountyPrice = (int)Math.Ceiling(bountyPrice * IWantThisMod.Foods);
                        else if(thingCategory == ThingCategoryDefOf.Manufactured) bountyPrice = (int)Math.Ceiling(bountyPrice * IWantThisMod.Manufactured);
                        else if(thingCategory == ThingCategoryDefOf.ResourcesRaw) bountyPrice = (int)Math.Ceiling(bountyPrice * IWantThisMod.ResourcesRaw);
                        else if(thingCategory == ThingCategoryDefOf.Items) bountyPrice = (int)Math.Ceiling(bountyPrice * IWantThisMod.Items);
                        else if(thingCategory == ThingCategoryDefOf.Weapons) bountyPrice = (int)Math.Ceiling(bountyPrice * IWantThisMod.Weapons);
                        else if(thingCategory == ThingCategoryDefOf.Apparel) bountyPrice = (int)Math.Ceiling(bountyPrice * IWantThisMod.Apparel);
                        else if(thingCategory == ThingCategoryDefOf.Buildings) bountyPrice = (int)Math.Ceiling(bountyPrice * IWantThisMod.Buildings);
                        else if(thingCategory == ThingCategoryDefOf.Chunks) bountyPrice = (int)Math.Ceiling(bountyPrice * IWantThisMod.Chunks);
                        else if(thingCategory == ThingCategoryDefOf.Animals) bountyPrice = (int)Math.Ceiling(bountyPrice * IWantThisMod.Animals);
                        else if(thingCategory == IWantThis_DefOf.Artifacts) bountyPrice = (int)Math.Ceiling(bountyPrice * IWantThisMod.Artifacts);
                        else if(thingCategory == IWantThis_DefOf.InertRelics) bountyPrice = (int)Math.Ceiling(bountyPrice * IWantThisMod.InertRelics);
                        else if(thingCategory == ThingCategoryDefOf.Neurotrainers) bountyPrice = (int)Math.Ceiling(bountyPrice * IWantThisMod.Neurotrainers);
                        else if(thingCategory == ThingCategoryDefOf.Techprints) bountyPrice = (int)Math.Ceiling(bountyPrice * IWantThisMod.Techprints);
                        else if(thingCategory == ThingCategoryDefOf.BodyParts) bountyPrice = (int)Math.Ceiling(bountyPrice * IWantThisMod.BodyParts);
                        else if(thingCategory == IWantThis_DefOf.Books) bountyPrice = (int)Math.Ceiling(bountyPrice * IWantThisMod.Books);
                        else if(thingCategory == IWantThis_DefOf.ItemsMisc) bountyPrice = (int)Math.Ceiling(bountyPrice * IWantThisMod.ItemsMisc);
                        else if(thingCategory == ThingCategoryDefOf.Textiles) bountyPrice = (int)Math.Ceiling(bountyPrice * IWantThisMod.Textiles);
                        else if(thingCategory == ThingCategoryDefOf.Medicine) bountyPrice = (int)Math.Ceiling(bountyPrice * IWantThisMod.Medicine);
                        else if(thingCategory == ThingCategoryDefOf.Drugs) bountyPrice = (int)Math.Ceiling(bountyPrice * IWantThisMod.Drugs);
                        else if(thingCategory == IWantThis_DefOf.MortarShells) bountyPrice = (int)Math.Ceiling(bountyPrice * IWantThisMod.MortarShells);
                    }
                    if (bountyTarget is XenotypeDef xenoDef2)
                    {
                        category = option3;
                        bountyPrice = (int)Math.Ceiling(700 * xenoDef2.combatPowerFactor + 20 * xenoDef2.AllGenes.Count + 300 * (xenoDef2.Archite ? 1 : 0)
                            - 100 * xenoDef2.generateWithXenogermReplicatingHediffChance - 5 * xenoDef2.factionlessGenerationWeight);
                        bountyPrice = (int)Math.Ceiling(bountyPrice * IWantThisMod.Xenotype);
                    }
                    bountyPrice = (int)Math.Ceiling(bountyPrice * IWantThisMod.GenMult);
                }, selectedOption));
            }
            listing.Gap();

            Rect labelRectCount = listing.GetRect(25);
            Rect labelRectCount2 = listing.GetRect(35);
            Rect labelRectMaterial = listing.GetRect(35f);
            if (bountyTarget is ThingDef thingDefCount) 
            {
                if (thingDefCount.MadeFromStuff)
                {
                    if (Widgets.ButtonText(labelRectMaterial, materialName!=null ? material+" (" +materialName+")" : material))
                    {
                        Find.WindowStack.Add(new Selector(delegate (Def chosenThing)
                        {
                            bountyMaterial = (ThingDef) chosenThing;
                            materialName = chosenThing.LabelCap;
                        }, "material", thingDefCount));
                    }
                }
                maxCount = thingDefCount.stackLimit * IWantThisMod.Count;
                Widgets.Label(labelRectCount, "IWantThis.Count".Translate()+" "+maxCount);
            } 
            else if (bountyTarget != null)
            {
                maxCount = IWantThisMod.Count;
                Widgets.Label(labelRectCount, "IWantThis.Count".Translate()+" "+maxCount);
            }

            if (bountyTarget != null) Widgets.IntEntry(labelRectCount2, ref count, ref buf, 1);
            listing.Gap();

            int clampedValue = Mathf.Clamp(count, 1, maxCount);
            if (count != clampedValue)
            {
                count = clampedValue;
                buf = count.ToString();
            }

            int mult = bountyMaterial != null ? (int)Math.Ceiling(bountyMaterial.BaseMarketValue) : 1;
            bountyPriceCount = (bountyPrice*mult) * count;

            float size = (inRect.width + inRect.height) * 0.25f;
            float posX = inRect.width * 0.5f - size / 2;
            Rect iconRect = new Rect(posX, listing.GetRect(0).y, size, size);
            if(ModsConfig.IdeologyActive) GUI.DrawTexture(iconRect, ThingDef.Named("RelicInertTablet").uiIcon);

            Texture2D icon = null;
            if (bountyTarget is ThingDef thingDef) icon = thingDef.uiIcon;
            if (bountyTarget is XenotypeDef xenoDef) icon = xenoDef.Icon;
            float size2 = size * 0.35f; float posX2 = inRect.width * 0.5f - size2 / 2;
            Rect iconRect2 = new Rect(posX2, listing.GetRect(0).y + size * 0.45f, size2, size2);
            if(icon != null) GUI.DrawTexture(iconRect2, icon);

            if (bountyTarget != null)
            {
                Text.Anchor = TextAnchor.MiddleCenter;
                Text.Font = GameFont.Medium;
                Rect infoRect = new Rect(0, inRect.height - 80 - 35 - 12, inRect.width, 80f);
                finalPrice = IWantThisMod.EnableCap ? (IWantThisMod.Cap < bountyPriceCount ? IWantThisMod.Cap : bountyPriceCount) : bountyPriceCount;
                Widgets.Label(infoRect, "IWantThis.InfoBounty".Translate(finalPrice, wealth, silver, category));
                Text.Font = GameFont.Small;
                Text.Anchor = TextAnchor.UpperLeft;
            }

            Rect confirmRect = new Rect(0, inRect.height - 35 - 12, inRect.width, 35f);
            if (Widgets.ButtonText(confirmRect, "IWantThis.ConfirmBounty".Translate()) && bountyTarget != null)
            {
                var slate = new Slate();
                List<ThingDefCount> requiredShuttleItems = new List<ThingDefCount>
                {
                    new ThingDefCount(ThingDefOf.Silver, finalPrice)
                };
                slate.Set("requiredShuttleItems", requiredShuttleItems);

                List<Thing> reward = new List<Thing>();
                bool flag = true;
                if (selectedOption == option1 || selectedOption == option4)
                {
                    Thing thingGen;
                    if (ThingDef.Named(bountyTarget.defName).MadeFromStuff && bountyMaterial!=null)
                    {
                        thingGen = ThingMaker.MakeThing(ThingDef.Named(bountyTarget.defName), ThingDef.Named(bountyMaterial.defName));
                    }
                    else
                    {
                        thingGen = ThingMaker.MakeThing(ThingDef.Named(bountyTarget.defName));

                        if (ThingDef.Named(bountyTarget.defName).HasComp(typeof(CompBook))) thingGen = BookUtility.MakeBook(ThingDef.Named(bountyTarget.defName), RimWorld.ArtGenerationContext.Outsider);
                    }

                    if(selectedOption == option1) thingGen.stackCount = count;

                    if (selectedOption == option4 && thingGen.def.Minifiable)
                    {
                        thingGen = thingGen.MakeMinified();
                        for (int i = 1; i < count; i++)
                        {
                            Thing thingGen2;
                            if (ThingDef.Named(bountyTarget.defName).MadeFromStuff && bountyMaterial != null)
                            {
                                thingGen2 = ThingMaker.MakeThing(ThingDef.Named(bountyTarget.defName), ThingDef.Named(bountyMaterial.defName));
                            }
                            else
                            {
                                thingGen2 = ThingMaker.MakeThing(ThingDef.Named(bountyTarget.defName));
                            }
                            reward.Add(thingGen2.MakeMinified());
                        }
                    }
                    else if (selectedOption == option4 && !thingGen.def.Minifiable)
                    {
                        flag = false;
                        Messages.Message("IWantThis.Misc".Translate("Bounty: "+bountyTarget.defName+" could not be minified"), MessageTypeDefOf.NegativeEvent);
                    }

                    reward.Add(thingGen);
                }
                if (selectedOption == option2)
                {
                    for (int i = 0; i < count; i++)
                    {
                        PawnKindDef animalKindDef = DefDatabase<PawnKindDef>.GetNamed(bountyTarget.defName, false);
                        if (animalKindDef == null)
                        {
                            ThingDef raceDef = DefDatabase<ThingDef>.GetNamed(bountyTarget.defName);
                            if (raceDef != null)
                            {
                                animalKindDef = DefDatabase<PawnKindDef>.AllDefs.FirstOrDefault(pk => pk.race == raceDef);
                            }
                        }
                        Faction faction = FactionUtility.DefaultFactionFrom(animalKindDef.defaultFactionDef) ?? null;
                        Pawn animalGen = PawnGenerator.GeneratePawn(new PawnGenerationRequest(kind: animalKindDef, faction: faction));

                        Hediff anesthetic = HediffMaker.MakeHediff(HediffDefOf.Anesthetic, animalGen, null);
                        animalGen.health.AddHediff(anesthetic);
                        HediffComp_Disappears comp = anesthetic.TryGetComp<HediffComp_Disappears>();
                        if (comp != null) comp.ticksToDisappear = 300;
                        //animalGen.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent, null, true, false, false, null, false, false);
                        Find.WorldPawns.PassToWorld(animalGen, PawnDiscardDecideMode.KeepForever);
                        reward.Add(animalGen);
                    }
                }
                if (selectedOption == option3)
                {
                    for (int i = 0; i < count; i++)
                    {
                        Pawn pawnGen = PawnGenerator.GeneratePawn(new PawnGenerationRequest(
                        PawnKindDefOf.Beggar, faction: Faction.OfPirates, forceGenerateNewPawn: true, allowDowned: true, allowPregnant: true, forceNoGear: true,
                            forcedXenotype: DefDatabase<XenotypeDef>.GetNamed(bountyTarget.defName), dontGiveWeapon: true, allowFood: false, certainlyBeenInCryptosleep: true));
                        Find.WorldPawns.PassToWorld(pawnGen, PawnDiscardDecideMode.KeepForever);
                        reward.Add(pawnGen);
                    }
                }
                slate.Set("reward", reward);

                slate.Set("delayTicks", IWantThisMod.IntervalArrival.RandomInRange*60000);
                slate.Set("bountyTarget", bountyTarget.LabelCap);
                slate.Set("bountyPrice", finalPrice);
                slate.Set("minDays", IWantThisMod.IntervalArrival.min);
                slate.Set("maxDays", IWantThisMod.IntervalArrival.max);
                slate.Set("waitTicks", IWantThisMod.IntervalWait.RandomInRange * 2500);

                bool failDestroyed = (WorldComponent_IWantThis.Instance.Reputation + WorldComponent_IWantThis.Instance.ReputationDestroyed) < -4;
                slate.Set("failDestroyed", failDestroyed);
                bool failUnsatisfied = (WorldComponent_IWantThis.Instance.Reputation + WorldComponent_IWantThis.Instance.ReputationUnsatisfied) < -4;
                slate.Set("failUnsatisfied", failUnsatisfied);

                float points = StorytellerUtility.DefaultThreatPointsNow(Map);
                slate.Set("points", points);
                slate.Set("map", Map);

                if(flag) QuestUtility.GenerateQuestAndMakeAvailable(IWantThis_DefOf.IWantThis_BountyQuest, slate);
                this.Close();
            }

            listing.End();
        }
    }
}