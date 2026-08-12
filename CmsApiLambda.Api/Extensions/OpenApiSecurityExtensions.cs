using Microsoft.OpenApi.Models;

namespace CmsApiLambda.Api.Extensions;

public static class OpenApiSecurityExtensions
{
	private static readonly OpenApiSecurityRequirement _jwtReq = new()
	{
		{
			new OpenApiSecurityScheme
			{
				Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
			},
			Array.Empty<string>()
		}
	};

	private static readonly OpenApiSecurityRequirement _apiKeyReq = new()
	{
		{
			new OpenApiSecurityScheme
			{
				Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "ApiKey" }
			},
			Array.Empty<string>()
		}
	};

	public static TBuilder RequireJwt<TBuilder>(this TBuilder builder) where TBuilder : IEndpointConventionBuilder
		=> builder.WithOpenApi(op =>
		{
			op.Security ??= new List<OpenApiSecurityRequirement>();
			op.Security.Add(_jwtReq);
			return op;
		});

	public static TBuilder RequireApiKey<TBuilder>(this TBuilder builder) where TBuilder : IEndpointConventionBuilder
		=> builder.WithOpenApi(op =>
		{
			op.Security ??= new List<OpenApiSecurityRequirement>();
			op.Security.Add(_apiKeyReq);
			return op;
		});
}
