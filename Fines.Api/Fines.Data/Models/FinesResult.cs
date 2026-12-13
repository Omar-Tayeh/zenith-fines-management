namespace Fines.Data.Models;

public class FinesResult
{
    public IEnumerable<FinesEntity> Fines { get; set; } = new List<FinesEntity>();
    public int TotalCount { get; set; }
}
