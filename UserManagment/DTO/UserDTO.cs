using System.ComponentModel.DataAnnotations;

namespace UserManagment.DTO
{
    public class UserDTO
    {
        //DTO --> Data transfer object 
        //vaildation on name
        [Required]
        [MinLength(3,ErrorMessage ="Name length is at least 3 character")]
        [MaxLength(10, ErrorMessage = "Name length is at most 10 character")]
        public string Name { get; set; }

        [Range(maximum:25,minimum:15)]
        public int Age { get; set; }

        public string Address { get; set; }
    }
}
