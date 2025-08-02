using Catelog.Core.Enitites;
namespace Catelog.Core.IRepositories
{
    public interface ITypeRepo
    {
        Task<IEnumerable<ProductTypes>> GetAllProductTypes();
    }
}
