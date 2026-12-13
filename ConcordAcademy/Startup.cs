using Microsoft.Owin;
using Owin;

[assembly: OwinStartup(typeof(ConcordAcademy.Startup))]

namespace ConcordAcademy
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
