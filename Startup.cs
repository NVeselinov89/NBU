using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(petstagram.Startup))]
namespace petstagram
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
