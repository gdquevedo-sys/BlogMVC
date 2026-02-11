namespace BlogMVC.Models
{
    public class UsuarioRolUsuarioViewModel
    {
        public required string UsuarioId { get; set; }
        public required string Email { get; set; }
        public IEnumerable<UsuarioRolViewModel> Roles { get; set; } = [];
    }
}
