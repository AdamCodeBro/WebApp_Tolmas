using System;
using System.ComponentModel.DataAnnotations;

namespace WebApp_Tolmas.Models {
    public class SchoolReview {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter your name.")]
        [StringLength(50, ErrorMessage = "Name cannot exceed 50 characters.")]
        [Display(Name = "Reviewer Name")]
        public string ReviewerName { get; set; }

        [Required(ErrorMessage = "Please provide a rating.")]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        [Display(Name = "Rating (1-5)")]
        public int Rating { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date of Visit")]
        public DateTime VisitDate { get; set; }

        [Display(Name = "Would you recommend this school?")]
        public bool WouldRecommend { get; set; }

        // Foreign key to an existing table.
        [Display(Name = "School")]
        public int? SchoolId { get; set; }

        public virtual School? School { get; set; }
    }
}