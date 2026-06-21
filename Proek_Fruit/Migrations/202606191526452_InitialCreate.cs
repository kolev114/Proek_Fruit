namespace Proek_Fruit.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Fruits",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        Description = c.String(),
                        Price = c.Double(nullable: false),
                        Type = c.String(),
                        FruitTupeId = c.Int(nullable: false),
                        FruitTypes_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.FruitTypes", t => t.FruitTypes_Id)
                .Index(t => t.FruitTypes_Id);
            
            CreateTable(
                "dbo.FruitTypes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        NameType = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Fruits", "FruitTypes_Id", "dbo.FruitTypes");
            DropIndex("dbo.Fruits", new[] { "FruitTypes_Id" });
            DropTable("dbo.FruitTypes");
            DropTable("dbo.Fruits");
        }
    }
}
