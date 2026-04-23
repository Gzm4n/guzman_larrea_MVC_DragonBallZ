namespace guzman_larrea_MVC_DragonBallZ.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ForeignKey : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.Tecnicas", "GuerreroId");
            AddForeignKey("dbo.Tecnicas", "GuerreroId", "dbo.Guerreroes", "Id", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tecnicas", "GuerreroId", "dbo.Guerreroes");
            DropIndex("dbo.Tecnicas", new[] { "GuerreroId" });
        }
    }
}
