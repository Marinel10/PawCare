namespace PawCare.Services.Data.Procedure.Response
{
    public class GetProcedureDetailsResponseData
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string Description { get; set; } = null!;

        public decimal Price { get; set; }

    }
}
