using Ambev.DeveloperEvaluation.Application.Auth.AuthenticateUser;
using Ambev.DeveloperEvaluation.WebApi.Features.Auth.AuthenticateUserFeature;
using AutoMapper;

namespace Ambev.DeveloperEvaluation.WebApi.Mappings;

/// <summary>
/// AutoMapper profile for Auth request mappings
/// </summary>
public class AuthRequestProfile : Profile
{
    /// <summary>
    /// Initializes the mappings for Auth requests
    /// </summary>
    public AuthRequestProfile()
    {
        // Request to Command mappings
        CreateMap<AuthenticateUserRequest, AuthenticateUserCommand>();
    }
}