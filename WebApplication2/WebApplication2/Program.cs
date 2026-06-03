namespace WebApplication2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args); //creating instances of webApplicationbuilder objecct

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build(); //actually building the web host

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            //Middleware used - sequentially 
            app.UseHttpsRedirection();
            app.UseStaticFiles();


            app.UseRouting();   
            app.UseAuthorization();

            app.MapControllerRoute( //maps the route to the controller. 
                name: "default",
                pattern: "{controller=Home}/{action=CustomerCare}/{id?}");
            //runs the app
            app.Run();
        }
    }
}
