namespace geek_D2.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class First : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Packages",
                c => new
                    {
                        PackageID = c.String(nullable: false, maxLength: 128),
                        PackageName = c.String(),
                    })
                .PrimaryKey(t => t.PackageID);
            
            CreateTable(
                "dbo.Subscribers",
                c => new
                    {
                        SubscriberID = c.String(nullable: false, maxLength: 128),
                        SubscriberName = c.String(nullable: false),
                        SubscriberEmail = c.String(nullable: false),
                        MonthsSubscribed = c.Int(nullable: false),
                        SubscripionFee = c.Double(nullable: false),
                        PackageID = c.String(maxLength: 128),
                    })
                .PrimaryKey(t => t.SubscriberID)
                .ForeignKey("dbo.Packages", t => t.PackageID)
                .Index(t => t.PackageID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Subscribers", "PackageID", "dbo.Packages");
            DropIndex("dbo.Subscribers", new[] { "PackageID" });
            DropTable("dbo.Subscribers");
            DropTable("dbo.Packages");
        }
    }
}
