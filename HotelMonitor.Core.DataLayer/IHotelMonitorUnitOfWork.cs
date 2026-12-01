using HotelMonitor.Core.DataLayer.Entities;
using HotelMonitor.DataAccess.Repository;
using Microsoft.EntityFrameworkCore.Storage;

namespace HotelMonitor.Core.DataLayer.Repository;

public interface IHotelMonitorUnitOfWork
{
    IGenericRepository<MonitorIdentityAuth> AuthUserRepository { get; }

    IGenericRepository<MonitorImage> MonitorImageRepository { get; }

    Task SaveChangesAsync();

    void DiscardChanges();
}