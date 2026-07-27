namespace InterDataSoft.Application.Interfaces;

using InterDataSoft.Domain.Entities;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}