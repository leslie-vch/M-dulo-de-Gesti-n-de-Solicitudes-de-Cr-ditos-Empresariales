namespace solicitudempresarial.DAO
{
    public class UserDAO
    {
        public int Id { get; set; } 

        public string? Nombre { get; set; }

        public string? Cedula { get; set; }
        public List<RolDAOGet> Roles { get; set; }

    }
}
