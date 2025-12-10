using eNiwarn.Domain.Entities.Common;
using eNiwarn.Infrastructure.Data.DataAccess;
using eNiwarn.Infrastructure.Data.Services;
using eNiwarn.Infrastructure.Interface;
using eNiwarn.Infrastructure.Interface.Services;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notifier.Configuration
{
    public static class DependencyInjectionConfig
    {
        public static IServiceCollection RegisterServices(this IServiceCollection services)
        {
            services.AddHostedService<NotificationService>();

            // Services
            services.AddSingleton<DapperApplicationContext>();
            services.AddTransient<eNiwarn.Infrastructure.Interface.Services.INotificationService, eNiwarn.Infrastructure.Data.Services.NotificationService>();
            services.AddTransient<eNiwarn.Infrastructure.Interface.IMailLogRepository, eNiwarn.Infrastructure.Data.DataAccess.MailLogRepository>();
           

            return services;
        }
    }
}
