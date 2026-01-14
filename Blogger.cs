using System;

namespace Blog
{
    internal class Blogger
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public DateTime RegTime { get; set; } = DateTime.Now;
    }
}

