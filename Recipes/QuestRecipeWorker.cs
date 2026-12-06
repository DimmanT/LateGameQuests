using RimWorld;
using System;
using System.Collections.Generic;
using System.Text;
using Verse;
using static RimWorldWaylith.Imgui.RichText;

namespace LoGiQ.Recipes
{
    public class QuestRecipeWorker : RecipeWorker
    {
        public override bool AvailableOnNow(Thing thing, BodyPartRecord part = null)
        {
            if (!base.AvailableOnNow(thing,part))
                return false;

            var qbwt = (LoGiQ.QuestBuildings.WorkTable)thing;
            if (qbwt == null)
                return false;

            //find in list
            bool ok = qbwt.availableRecipes.Contains(recipe.defName);

            return ok;
        }
        public override void Notify_IterationCompleted(Pawn billDoer, List<Thing> ingredients)
        {
            base.Notify_IterationCompleted(billDoer, ingredients);

            //Check the pawn first of all
            if(billDoer == null)
            {
                Log.Warning("QuestRecipeWorker: INVALID bill doer!");
                return;
            }

            var newTags = new List<string>(); /// quest tags for signal sending
            
            //Has job on WorkTable:
            var curjob = billDoer.CurJob;
            if (curjob != null)
            {
                //Log.Message($"targetA of job ${curjob.targetA}");
                if (curjob.targetA !=null && curjob.targetA.Thing is QuestBuildings.WorkTable)
                    newTags = curjob.targetA.Thing.questTags;

                //foreach (var newTag in newTags)
                //    Log.Message($"QUEST NEWTAG ${newTag}");
            }

            //Not a WorkTable:
            //Log.Message($"Map of pawn ${billDoer.Map}");
            if (newTags.NullOrEmpty() && billDoer.Map != null && billDoer.Map.Parent != null)
            {
                var questTags = billDoer.Map.Parent.questTags;
                
                foreach (var tag in questTags)
                {
                    //Log.Message($"QUEST TAG ${tag}");
                    string newTag = tag.Remove(tag.IndexOf('.'));
                    newTags.Append(newTag);
                    //Log.Message($"QUEST NEWTAG ${newTag}");
                }
            }

            //Now ready for send signals
            foreach (string sig in QuestRecipe.completeSignals)
                QuestUtility.SendQuestTargetSignals(newTags, sig);

        }

        protected QuestRecipeDef QuestRecipe => (QuestRecipeDef)recipe;
    }
}
