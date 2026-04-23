namespace guzman_larrea_MVC_DragonBallZ.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Inicial : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Guerreroes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false),
                        Raza = c.String(),
                        NivelPoder = c.Int(nullable: false),
                        Transformacion = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tecnicas",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        NombreTecnica = c.String(nullable: false),
                        Tipo = c.String(),
                        NivelDano = c.Int(nullable: false),
                        GuerreroId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Tecnicas");
            DropTable("dbo.Guerreroes");
        }
    }
}
