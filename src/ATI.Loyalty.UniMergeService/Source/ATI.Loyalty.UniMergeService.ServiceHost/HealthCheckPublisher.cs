using Microsoft.Extensions.Diagnostics.HealthChecks;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ATI.Loyalty.UniMergeService.ServiceHost
{
    public class HealthCheckPublisher : IHealthCheckPublisher
    {
        private string _fileName = "healthy.txt";
        private HealthStatus _prevStatus = HealthStatus.Unhealthy;

        /// <summary>
        /// Creates / touches a file on the file system to indicate "healtyh" (liveness) state of the pod
        /// Deletes the files to indicate "unhealthy"
        /// The file will then be checked by k8s livenessProbe
        /// </summary>
        /// <param name="report"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public Task PublishAsync(HealthReport report, CancellationToken cancellationToken)
        {
            var fileExists = _prevStatus == HealthStatus.Healthy;

            if (report.Status == HealthStatus.Healthy)
            {
                using var _ = File.Create(_fileName);
            }
            else if (fileExists)
            {
                File.Delete(_fileName);
            }

            _prevStatus = report.Status;

            return Task.CompletedTask;
        }
    }
}
