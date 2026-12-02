namespace FarmacorpTest.Datos.Migraciones
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Inicial : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Categorias",
                c => new
                    {
                        IdCategoria = c.Int(nullable: false, identity: true),
                        Descripcion = c.String(nullable: false, maxLength: 100),
                        Activo = c.Boolean(nullable: false),
                        IdCategoriaPadre = c.Int(),
                    })
                .PrimaryKey(t => t.IdCategoria)
                .ForeignKey("dbo.Categorias", t => t.IdCategoriaPadre)
                .Index(t => t.IdCategoriaPadre);
            
            CreateTable(
                "dbo.ProductosCategorias",
                c => new
                    {
                        IdDetalle = c.Int(nullable: false, identity: true),
                        FechaCreacion = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        IdProducto = c.Int(nullable: false),
                        IdCategoria = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.IdDetalle)
                .ForeignKey("dbo.Categorias", t => t.IdCategoria)
                .ForeignKey("dbo.ExpProductos", t => t.IdProducto)
                .Index(t => new { t.IdProducto, t.IdCategoria }, unique: true);
            
            CreateTable(
                "dbo.ExpProductos",
                c => new
                    {
                        IdProducto = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 200),
                        Precio = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Activo = c.Boolean(nullable: false),
                        FechaVencimiento = c.DateTime(nullable: false, storeType: "date"),
                        Observaciones = c.String(maxLength: 500),
                        IdTipoProducto = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.IdProducto)
                .ForeignKey("dbo.TiposProducto", t => t.IdTipoProducto)
                .Index(t => t.IdTipoProducto);
            
            CreateTable(
                "dbo.CodigosBarras",
                c => new
                    {
                        IdCodigoBarra = c.Int(nullable: false, identity: true),
                        UniqueCodigo = c.Guid(nullable: false),
                        Activo = c.Boolean(nullable: false),
                        IdProducto = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.IdCodigoBarra)
                .ForeignKey("dbo.ExpProductos", t => t.IdProducto)
                .Index(t => t.UniqueCodigo, unique: true)
                .Index(t => t.IdProducto);
            
            CreateTable(
                "dbo.ErpProductos",
                c => new
                    {
                        IdProducto = c.Int(nullable: false),
                        Costo = c.Decimal(nullable: false, precision: 18, scale: 2),
                        UniqueCodigo = c.Guid(nullable: false),
                        FechaRegistro = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        Stock = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.IdProducto)
                .ForeignKey("dbo.ExpProductos", t => t.IdProducto)
                .Index(t => t.IdProducto)
                .Index(t => t.UniqueCodigo, unique: true);
            
            CreateTable(
                "dbo.TiposProducto",
                c => new
                    {
                        IdTipoProducto = c.Int(nullable: false, identity: true),
                        Descripcion = c.String(nullable: false, maxLength: 100),
                    })
                .PrimaryKey(t => t.IdTipoProducto);
            
            CreateTable(
                "dbo.VentaExpress",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Fecha = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        Cliente = c.String(maxLength: 150),
                        Producto = c.String(nullable: false, maxLength: 200),
                        UniqueProducto = c.Guid(),
                        Cantidad = c.Int(nullable: false),
                        Precio = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Descuento = c.Decimal(precision: 18, scale: 2),
                        Total = c.Decimal(nullable: false, precision: 18, scale: 2),
                        IdProducto = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ExpProductos", t => t.IdProducto)
                .Index(t => t.IdProducto);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.VentaExpress", "IdProducto", "dbo.ExpProductos");
            DropForeignKey("dbo.ProductosCategorias", "IdProducto", "dbo.ExpProductos");
            DropForeignKey("dbo.ExpProductos", "IdTipoProducto", "dbo.TiposProducto");
            DropForeignKey("dbo.ErpProductos", "IdProducto", "dbo.ExpProductos");
            DropForeignKey("dbo.CodigosBarras", "IdProducto", "dbo.ExpProductos");
            DropForeignKey("dbo.ProductosCategorias", "IdCategoria", "dbo.Categorias");
            DropForeignKey("dbo.Categorias", "IdCategoriaPadre", "dbo.Categorias");
            DropIndex("dbo.VentaExpress", new[] { "IdProducto" });
            DropIndex("dbo.ErpProductos", new[] { "UniqueCodigo" });
            DropIndex("dbo.ErpProductos", new[] { "IdProducto" });
            DropIndex("dbo.CodigosBarras", new[] { "IdProducto" });
            DropIndex("dbo.CodigosBarras", new[] { "UniqueCodigo" });
            DropIndex("dbo.ExpProductos", new[] { "IdTipoProducto" });
            DropIndex("dbo.ProductosCategorias", new[] { "IdProducto", "IdCategoria" });
            DropIndex("dbo.Categorias", new[] { "IdCategoriaPadre" });
            DropTable("dbo.VentaExpress");
            DropTable("dbo.TiposProducto");
            DropTable("dbo.ErpProductos");
            DropTable("dbo.CodigosBarras");
            DropTable("dbo.ExpProductos");
            DropTable("dbo.ProductosCategorias");
            DropTable("dbo.Categorias");
        }
    }
}
