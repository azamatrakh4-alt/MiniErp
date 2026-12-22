using MiniErp.Core.Catalogs;
using MiniErp.Data;

using var db = new AppDbContext();

if (!db.Warehouses.Any())
{
    db.Warehouses.Add(new Warehouse { Code = "001", Name = "Основной склад" });
    db.SaveChanges();    // Записать()
}

foreach (var warehouse in db.Warehouses)
{
    Console.WriteLine($"{warehouse.Code} {warehouse.Name} {warehouse.Id}");
}