using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp17
{
    public class User
    {
        public string Username { get; set; }
        public int Age { get; set; }

        public override string ToString()
        {
            return $"İstifadəçi: {Username}, Yaş: {Age}";
        }
    }
}
