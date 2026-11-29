using RecipeCatalog.Logic.Enums;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Text;

namespace RecipeCatalog.Logic.Models
{
    public class Recipe
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Ingredients { get; set; } = "";
        public string Steps { get; set; } = "";
        public Course? Course { get; set; }
        public Cuisine? Cuisine { get; set; }
        public List<Diet> Diets { get; set; } = new();

        public bool Validate()
        {
            if (String.IsNullOrWhiteSpace(Title))
                return false;

            if (String.IsNullOrWhiteSpace(Ingredients))
                return false;

            if (String.IsNullOrWhiteSpace(Steps))
                return false;

            return true;
        }
    }
}
