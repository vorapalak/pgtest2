using AdminIndicatorFactoryBusinessApi.Helpers;
using AdminIndicatorFactoryBusinessApi.Services;
using AdminIndicatorFactoryLibrary;
using AdminIndicatorFactoryLibrary.CustomExceptionMiddleware;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;

namespace AdminIndicatorFactoryBusinessApi
{
    public class Startup
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment env)
        {
            var builder = new ConfigurationBuilder()
               .SetBasePath(AppContext.BaseDirectory)
               .AddJsonFile("appsettings.json", false, true)
               .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true, reloadOnChange: true)
               .AddEnvironmentVariables();
            Configuration = builder.Build();
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            List<string> corsList = Configuration.GetSection("Cors:WhiteList").Get<List<string>>();
            string[] whiteList = corsList.ToArray();

            services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy",
                    builder => builder.WithOrigins(whiteList)
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .AllowCredentials());
            });
            services.AddAuthentication("BasicAuthentication")
                 .AddScheme<AuthenticationSchemeOptions, BasicAuthenticationHandler>("BasicAuthentication", null);

            services.AddHttpClient();

            //services.AddApiVersioning(o =>
            //{
            //    o.DefaultApiVersion = new ApiVersion(new DateTime(2021, 5, 1));
            //    o.AssumeDefaultVersionWhenUnspecified = true;
            //    o.ReportApiVersions = true;
            //    o.ApiVersionReader = ApiVersionReader.Combine(
            //        new HeaderApiVersionReader("X-Version"),
            //        new QueryStringApiVersionReader("ver")
            //        );
            //});
            services.AddApiVersioning(o =>
            {
                o.ReportApiVersions = true;
                o.AssumeDefaultVersionWhenUnspecified = true;
                o.DefaultApiVersion = new ApiVersion(1, 0);
            });

            services.AddMvc(config =>
            {
                //var policy = new AuthorizationPolicyBuilder()
                //    .RequireAuthenticatedUser()
                //    .Build();
                //config.Filters.Add(new AuthorizeFilter(policy));
                config.EnableEndpointRouting = false;
            });
           
            // services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_2_2);
            //services.AddMvc(
            //    //config =>
            //    //{
            //    //    config.Filters.Add(typeof(CustomExceptionFilter));
            //    //}
            // ).SetCompatibilityVersion(CompatibilityVersion.Version_2_2);

            services.AddScoped<ILogService, LogService>();
            services.AddScoped<IIndicatorService, IndicatorService>();
            services.AddScoped<IIndicatorQuestionService, IndicatorQuestionService>();
            services.AddScoped<IIndicatorDefinitionsService, IndicatorDefinitionsService>();
            services.AddScoped<IIndicatorsListService, AdminIndicatorService>();
            services.AddScoped<IIndicatorSaveService, AdminIndicatorService>();
            services.AddScoped<IIndicatorinfoGetService, AdminIndicatorService>();
            services.AddScoped<IUserService, UserService>();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.ConfigureCustomExceptionMiddleware();

            //app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseCors("CorsPolicy");
            app.UseMvc();
        }
    }
}