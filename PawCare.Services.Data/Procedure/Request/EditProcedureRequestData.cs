
namespace PawCare.Services.Data.Procedure.Request
{
    using System.ComponentModel.DataAnnotations;



    using static PawCare.GCommon.Constants.ValidationConstants.Procedure;

    public class EditProcedureRequestData : AddProcedureRequestData
    {
        [Range(1, int.MaxValue,
            ErrorMessage = ProcedureIdInvalidMessage)]
        public int Id { get; set; }
    }
}
