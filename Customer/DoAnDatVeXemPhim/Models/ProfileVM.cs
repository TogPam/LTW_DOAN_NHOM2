using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DoAnDatVeXemPhim.Models
{
    public class ProfileVM
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string MemberLevel { get; set; }
        public List<Ticket> Tickets { get; set; }
    }
}