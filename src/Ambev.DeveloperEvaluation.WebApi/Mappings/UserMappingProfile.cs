using AutoMapper;
using Ambev.DeveloperEvaluation.Application.Users.GetUser;
using Ambev.DeveloperEvaluation.WebApi.Features.Users.GetUser;

namespace Ambev.DeveloperEvaluation.WebApi.Mappings;

/// <summary>
/// Profile for mapping between User API responses and application layer types
/// </summary>
public class UserMappingProfile : Profile
{
    /// <summary>
    /// Initializes the mappings for User operations
    /// </summary>
    public UserMappingProfile()
    {
        // Result to Response mappings
        CreateMap<GetUserResult, GetUserResponse>();
    }
}