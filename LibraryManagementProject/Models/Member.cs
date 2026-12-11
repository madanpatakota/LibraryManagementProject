using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementProject.models
{
    public class Member
    {
        public int MemberId { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string MobileNumber { get; set; }

        public DateTime JoiningDate { get; set; }

        public bool IsActive { get; set; } = true;

    }
}
