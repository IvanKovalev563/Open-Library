using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Autofac;
using Autofac.Integration.Mvc;
using Open_Library.Repositories;
using Open_Library.Services;


namespace Open_Library.App_Start
{
    public class ContainerConfig
    {
        public static void Register()
        {
            var builder = new ContainerBuilder();

            builder.RegisterControllers(typeof(MvcApplication).Assembly);

            var cs = ConfigurationManager.ConnectionStrings["OpenLibrary"].ConnectionString;

            builder.RegisterType<ClientRepository>().As<IClientRepository>().InstancePerRequest();
            builder.RegisterType<BookRepository>().As<IBookRepository>().InstancePerRequest();
            builder.RegisterType<LoanRepository>().As<ILoanRepository>().InstancePerRequest();

            builder.RegisterType<LoanService>().As<ILoanService>().InstancePerRequest();

            DependencyResolver.SetResolver(new AutofacDependencyResolver(builder.Build()));
        }
    }
}