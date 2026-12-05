using QuestEditor_Library;
using System;
using System.Collections.Generic;
using System.Text;
using Verse;

namespace LoGiQ.Recipes
{
    public class QuestRecipeDef: RecipeDef
    {
        [NoTranslate]
        public List<string> completeSignals = new List<string>{ }; //this signals will be emitted when recipe is complete
    }

    //this class allow to unite some recipes into list
    public class QuestRecipeListDef : Def
    {
        [NoTranslate]
        public List<string> recipes = new List<string> { };
    }

}
