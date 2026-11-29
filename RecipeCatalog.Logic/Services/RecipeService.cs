using System;
using System.Collections.Generic;
using System.Text;
using RecipeCatalog.Logic.Models;
using RecipeCatalog.Logic.Interfaces;

namespace RecipeCatalog.Logic.Services
{
    public class RecipeService : IRecipeService
    {
        public RecipeService() { }

        public int Add()
        {
            return 0;
        }

        public int Update()
        {
            return 0;
        }

        public bool Delete()
        {
            return true;
        }

        public Recipe Get()
        {
            return null;
        }

        public List<Recipe> GetMany()
        {
            return new();
        }

        public Recipe GetRandom()
        {
            return null;
        }

        public List<Recipe> Search()
        {
            return new();
        }
    }
}
