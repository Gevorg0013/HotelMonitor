using HotelMonitor.Core.DataLayer.Entities;
using HotelMonitor.DataAccess.Repository;
using Microsoft.EntityFrameworkCore.Storage;

namespace HotelMonitor.Core.DataLayer.Repository;

public class HotelMonitorUnitOfWork(HotelMonitorDbContext context) : IHotelMonitorUnitOfWork
{
    private IGenericRepository<MonitorIdentityAuth>? _authUserRepository;
    private IGenericRepository<MonitorImage>? _monitorImageRepository;

    public IGenericRepository<MonitorIdentityAuth> AuthUserRepository => _authUserRepository ??= new GenericRepository<MonitorIdentityAuth>(context);

    public IGenericRepository<MonitorImage> MonitorImageRepository => _monitorImageRepository ??= new GenericRepository<MonitorImage>(context);

    public Task SaveChangesAsync() => context.SaveChangesAsync();

    public void DiscardChanges() => context.ChangeTracker.Clear();
}
