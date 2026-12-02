using Model.SearchObjects;

namespace Services.Interfaces
{
    public interface ISecretSantaPairService : IBaseService<Model.Entities.SecretSantaPair, AdministratorSearchObject, object, object>
    {
        Task<Model.Entities.SecretSantaPair?> GetReceiverAsync(int employeeId);
    }
}
