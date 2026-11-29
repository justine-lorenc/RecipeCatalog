using RecipeCatalog.Logic.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RecipeCatalog.Logic.Interfaces
{
    public interface IRecipeService
    {
        public int Add();
        int Update();
        bool Delete();
        Recipe Get();
        List<Recipe> GetMany();
        Recipe GetRandom();
        List<Recipe> Search();
    }
}
