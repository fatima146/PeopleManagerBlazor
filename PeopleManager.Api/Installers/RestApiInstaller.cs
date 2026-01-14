namespace PeopleManager.Api.Installers
{
    public static class RestApiInstaller
    {
        public static WebApplicationBuilder InstallRestApi(this WebApplicationBuilder builder)
        {
            builder.Services.AddControllers();
            
            builder.Services.AddCors(options =>
            {
                options.AddPolicy(name: "PeopleManagerCorsPolicy",
                    policy =>
                    {
                        policy.AllowAnyOrigin()
                            .AllowAnyHeader()
                            .AllowAnyMethod();
                    });
            });

            return builder;
        }
    }
}
