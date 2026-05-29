using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class Role
    {
        [Key]
        public int RoleId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } //e.g., "Admin", "Librarian", "User"
        public string Description { get; set; }

        //Navigation property
        public ICollection<UserRole> UserRoles { get; set; }

    }
}
