namespace ProductMinimalApi.Models
{
    public class Product
    {
        //Note: Entity Framework Core automatically makes a property auto-increment if:
        //It is named Id or < ClassName > Id
        //It is of type int
        public int Id { get; set; }

        //string: Must have a value (not null) while , string?: Can be null or have a value.
        public string? Name { get; set; }
        public decimal Price { get; set; }

    }
}
