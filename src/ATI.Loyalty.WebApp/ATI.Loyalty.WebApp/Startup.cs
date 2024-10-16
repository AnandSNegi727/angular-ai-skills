using ATI.Loyalty.WebApp.Utils;
using Microsoft.Owin;
using Microsoft.Owin.Extensions;
using Owin;
using System;
using System.Threading.Tasks;

[assembly: OwinStartup(typeof(ATI.Loyalty.WebApp.Startup))]

namespace ATI.Loyalty.WebApp
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            if (WebAppPageHelper.IsIDSLoginEnabled())
            {
                ConfigureAuth(app);
                app.UseStageMarker(PipelineStage.Authenticate);
            }
        }
    }
}
