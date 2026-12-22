using System;

namespace MiniErp.Core.Catalogs;

public class Product : Catalog, IHierarchical
{
    public Guid? ParentId {get;set;}
    public bool IsFolder{get; set;}
    public string Unit {get; set;} = "шт";
}
