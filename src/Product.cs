using System;

namespace Demo.Api.Sdk
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; } // Added optional description
    }
}
