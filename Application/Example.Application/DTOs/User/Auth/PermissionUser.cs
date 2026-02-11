using System.ComponentModel.DataAnnotations;

namespace Example.Application.DTOs.User.Auth
{
    public class PermissionUser
    {
        public class Controller
        {
            [Required]
            public string NameController { get; set; }

            [Required]
            public bool Status { get; set; }

            [Required]
            public int TypeUser { get; set; }
        }

        public class EndPoint : Controller
        {
            [Required]
            public string NameEndPoint { get; set; }
        }

        public class Permission
        {
            public string ControllerName { get; set; }
            public string EndPointName { get; set; }
        }
    }
}
