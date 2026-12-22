using System;

namespace MiniErp.Core.Catalogs;

public interface IHierarchical
{
    Guid? ParentId {get; set;}
    bool IsFolder {get; set;}
}
