using LoGiQ.Recipes;
using Microsoft.VisualBasic;
using QuestEditor_Library;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Text;
using Verse;

namespace LoGiQ.QuestBuildings
{

    public class WorkTable : Building_WorkTable
    {
        public List<string> availableRecipes = new List<string> { };
        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Collections.Look(ref availableRecipes , "AvailableRecipes");
        }

        //public override void Notify_RecipeProduced(Pawn pawn)
        //{
        //    base.Notify_RecipeProduced(pawn);
        //    Log.Message($"Someting produced {pawn}");
        //}
        //public override void Notify_SignalReceived(Signal signal)
        //{
        //    base.Notify_SignalReceived(signal);
        //
        //    Log.Message($"signal {signal.tag} args={signal.args}, {signal.args.Count}");
        //}
    }

    public class WorkTableThingData : QuestEditor_Library.CustomThingData
    {
        public List<string> availableRecipes = new List<string> { };
        public string availableRecipeListDef = "";

        public override Thing SpawnThing(Map map, Quest quest, out List<Thing> things, IntVec3? centre = null, bool load = false, CustomMapDataDef def = null, Func<ThingDef, bool, ThingDef> getDef = null, Rot4? rot = null)
        {
            var t = base.SpawnThing(map,quest,out things,centre,load,def,getDef,rot);
            //Log.Message($"WorkTableThingData->{t}");
            if(t != null)
            {
                WorkTable w = (WorkTable)t;
                w.availableRecipes = availableRecipes;
                //now try add defNames-list
                if (!availableRecipeListDef.NullOrEmpty())
                {
                    var def1 = DefDatabase<QuestRecipeListDef>.GetNamed(availableRecipeListDef, false);
                    if (def1 != null)
                        w.availableRecipes.AddRange(def1.recipes);
                }
            }
            return t;
        }
    }
}
