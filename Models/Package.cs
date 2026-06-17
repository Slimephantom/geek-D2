using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

using System.Linq;
using System.Web;

namespace geek_D2.Models
{
    public class Package
    {
        [Key]
        public string PackageID { get; set; }
        public string PackageName { get; set; }

    }
}