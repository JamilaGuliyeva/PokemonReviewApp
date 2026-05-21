namespace PokemonReviewApp.Models
{
    public class Reviewer
    
        {
            public int Id { get; set; }
            public string FirstName { get; set; } // int olmamalıdır!
            public string LastName { get; set; }  // int olmamalıdır!
            public ICollection<Review> Reviews { get; set; }
        }
    }
