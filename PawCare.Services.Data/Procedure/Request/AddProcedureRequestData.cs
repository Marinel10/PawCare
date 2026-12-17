
namespace PawCare.Services.Data.Procedure.Request
{

    using System.ComponentModel.DataAnnotations;

    using static PawCare.GCommon.Constants.ApplicationConstatns;

    using static PawCare.GCommon.Constants.ValidationConstants.Procedure;

    public class AddProcedureRequestData
    {
        [Required(ErrorMessage = ProcedureNameRequiredMessage)]
        [StringLength(NameMax,
          MinimumLength = NameMin,
          ErrorMessage = ProcedureNameLengthMessage)]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = ProcedureDescriptionRequiredMessage)]
        [StringLength(DescriptionMax,
            MinimumLength = DescriptionMin, 
            ErrorMessage = ProcedureDescriptionLengthMessage)]
        public string Description { get; set; } = null!;


        [Range(PriceMinValue,
         PriceMaxValue,
         ErrorMessage = ProcedurePriceRangeMessage)]
        public decimal Price { get; set; }
    }
}
