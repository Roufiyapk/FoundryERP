namespace IdentityService.Application.Interfaces.Repositories;

public interface IUnitOfWork
{
    Task SaveChangesAsync();

    Task ExecuteInTransactionAsync(Func<Task> operation);
}