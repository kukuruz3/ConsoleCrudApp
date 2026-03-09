using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleCrudApp.ADO
{
    public class User
    {
        public int Id { get; set; }

        public required string Name { get; set; }

        public required string Email { get; set; }
    }
}
