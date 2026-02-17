using System.ComponentModel.DataAnnotations;

namespace BasicFormAppFeb1426.Models
{
    public class Joiners
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(25)]
        public string Name { get; set; }

        [Required]
        [StringLength (25)]
        public string Location { get; set; }

        [Required]
        public DateOnly Date { get; set; }

        [Required]
        [RegularExpression(@"^(0?[1-9]|1[0-2]):[0-5][0-9]\s?(AM|PM)$",
            ErrorMessage = "Please enter Time 12 hr format in hh:mm AM/PM")]
        public string Time { get; set; }


        

    }
}
