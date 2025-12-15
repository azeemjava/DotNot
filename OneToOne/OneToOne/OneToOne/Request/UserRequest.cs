using Microsoft.EntityFrameworkCore;
using OneToOne.Model;

namespace OneToOne.Request
{
    public class UserRequest
    {

        public string name { get; set; }

        public int age { get; set; }

        public string gender { get; set; }

        public AdharRequest adharRequest { get; set; }


    }
}
