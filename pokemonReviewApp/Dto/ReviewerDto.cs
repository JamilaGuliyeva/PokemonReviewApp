using PokemonReviewApp.Models;

namespace PokemonReviewApp.Dto
{
    public class ReviewerDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } // int olmamalıdır!
        public string LastName { get; set; }  // int olmamalıdır!
        
    }
}
