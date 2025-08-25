namespace KisiRehberiApp.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class KisiEklemeDestegi : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Kisiler", "SilindiMi", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Kisiler", "SilindiMi");
        }
    }
}
