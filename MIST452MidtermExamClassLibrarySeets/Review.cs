
using System.ComponentModel.DataAnnotations;

namespace MIST452MidtermExamClassLibrarySeets
{
    public class Review
    {
        [Key]
        public int ReviewID { get; set; }

        [Required]
        public Reservation Reservation { get; set; }

        [Required]
        [Range(1, 5)]
        public int StarRating { get; set; }

        public string? ReviewComment { get; set; }

        public Review(Reservation reservation, int starRating,
            string? reviewComment)
        {
            this.Reservation = reservation;
            this.StarRating = starRating;
            this.ReviewComment = reviewComment;
        }

        public Review()
        {
        }
    }
}
