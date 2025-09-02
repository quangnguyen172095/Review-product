using System;
using System.Collections.Generic;

namespace API.Models
{
    public partial class Suggestion
    {
        public int SuggestionId { get; set; }
        public int? ProductId { get; set; }
        public string? SuggestedStore { get; set; }
        public string? StoreUrl { get; set; }

        public virtual Product? Product { get; set; }
    }
}
