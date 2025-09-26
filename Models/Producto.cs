namespace TiendaApi.Models
{
    public class Producto
    {
      public int Id { get; set; }
      public string? name { get; set; }
      public decimal price { get; set; }
      public int stock { get; set; }
      public bool status { get; set; }

    }
}
