using System;

namespace MiniErp.Core.Catalogs;

public abstract class Catalog
{
    public Guid Id {get; init;} = Guid.NewGuid();
    public string Code {get; set;} = "";
    public string Name {get; set;} = "";
    public bool IsDeleted {get; set;}

}
