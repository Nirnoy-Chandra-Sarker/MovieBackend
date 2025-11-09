// using Datalayer;
// namespace WebserviceSimple.Middleware;
// public static class AuthExt
// {
// 	public static UseAuth(this IApplicationBuilder app)
// 	{
// 		app.UseMiddleware<AuthMiddleware>();
// 	}

// }

// public class Authmiddleware
// {
// 	private readonly RequestDelegate_next;
// 	private readonly IDataService_dataService


// 	public AuthMiddleware(RequestDelegate next, IdataService dataService)
// 	{
// 		_next=next
// 	}

// 	public async Task InvokeAsync(HttpContext context)
// 	{
// 		var userName = context.Request.Headers.Authorization.FirstOrDefault();
		
// 		if(!string.IsNullorEmpty(userName))
// 		{
// 			var user = _dataService.GetUser(username)
// 			if (user != null)
// 			{
// 				context.Items["User"] = user;
// 			}
// 		}
// 		await _next(context);
// 	}
// }
