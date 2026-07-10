using System;
using System.Collections.Generic;
using System.Text;

namespace Patient.Services.Dtos
{
    public class PatientDto
    {
        public string? Name { get; set; }
        public string Email { get; set; }
        public int PhoneNumber { get; set; }
    }
}
