using eNiwarn.Infrastructure.Interface;
using eNiwarn.Infrastructure.Interface.Services;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Notifier
{
    public class NotificationService : IHostedService
    {
        private readonly IHostApplicationLifetime _appLifeTime;
        private readonly INotificationService _notificationService;
        private Timer _timer;
        private Timer _timer_Mail;

        public NotificationService(IHostApplicationLifetime appLifeTime, INotificationService notificationService)
        {
            _appLifeTime = appLifeTime;
            _notificationService = notificationService;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            try
            {
                _appLifeTime.ApplicationStarted.Register(OnStarted);
                _appLifeTime.ApplicationStopped.Register(OnStopped);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message + " " + ex.InnerException?.ToString());
            }
            return Task.CompletedTask;

        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }


        private void OnStarted()
        {
            try
            {
                var result = _notificationService.GenerateRaiseQuerySmsLog().GetAwaiter().GetResult();
                var result1= _notificationService.SendEmail().GetAwaiter();  // Uncomment If Send Mail
                                                                  //_notificationService.SendSMS().GetAwaiter(); // Uncomment If Send SMS
                if (result.Item1 == 0)
                {
                    Console.WriteLine(result.Item2);
                }
                

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message + " " + ex.InnerException?.ToString());
                _appLifeTime.StopApplication();
            }

        }
        private void OnStopping()
        {
          
            //  logger.LogInformation("OnStopping has been called.");

            // Perform on-stopping activities here
        }

        private void OnStopped()
        {
            
            //  logger.LogInformation("OnStopped has been called.");

            // Perform post-stopped activities here
        }

        //private void GenerateDataForSMS(object state)
        //{
        //    try
        //    {
        //        _notificationService.GenerateRaiseQuerySmsLog().GetAwaiter();
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine(ex.ToString());
        //    }
        //}
        //private void SendMail(object state)
        //{
        //    try
        //    {
        //        _notificationService.SendEmail().GetAwaiter();
        //        _notificationService.SendSMS().GetAwaiter();
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine(ex.ToString());
        //    }
        //}
    }
}
