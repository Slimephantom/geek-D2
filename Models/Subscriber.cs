using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace geek_D2.Models
{
    public class Subscriber
    {
        [Key]
        [Required]
        public string SubscriberID  { get; set; }
        [Required]
        public string SubscriberName { get; set; }
        [Required]
        public string SubscriberEmail { get; set; }
        [Required]
        public int MonthsSubscribed { get; set; }

        public double SubscripionFee { get; set; }

        public Package package { get; set; }
        public string PackageID { get; set; }


        public string getPackageName()
        {
            D2DBContext Db = new D2DBContext();
            var Pack = (from s in Db.package
                        where s.PackageID == PackageID
                        select s.PackageName).Single();


            return Pack;
        }
        public double CalculateFee()
        {
            double SubscripionFee = 0;
            if (getPackageName() == "Standard")
            {
                SubscripionFee = MonthsSubscribed * 80;

                
            }

            else if  (getPackageName() == "Premium")
            {
                SubscripionFee = MonthsSubscribed * 150;
            }



            return SubscripionFee;
        }

    }
}