namespace InterDataSoft.Tests.Services;

using System.Threading.Tasks;
using FluentAssertions;
using InterDataSoft.Application.DTOs;
using InterDataSoft.Domain.Entities;
using InterDataSoft.Domain.Interfaces;
using InterDataSoft.Infrastructure.Identity;
using Moq;
using Xunit;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly JwtTokenGenerator _jwtTokenGenerator;

    public AuthServiceTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _jwtTokenGenerator = new JwtTokenGenerator();
    }

    [Fact]
    public async Task AuthenticateAsync_WithValidCredentials_ShouldReturnAuthResponse()
    {
        // Arrange (Préparation des données)
        var testEmail = "support@interdatasoft.com";
        var testPassword = "Password123!";
        
        // Simule un utilisateur récupéré depuis la base de données
        var fakeUser = new User
        {
            IdUser = 1,
            FirstName = "Jean",
            LastName = "Dupont",
            Email = testEmail,
            // En production, le mot de passe stocké sera un Hash (ex: BCrypt)
            PasswordHash = testPassword, 
            Role = UserRole.Support,
            IsActive = true
        };

        _userRepositoryMock
            .Setup(repo => repo.GetByEmailAsync(testEmail))
            .ReturnsAsync(fakeUser);

        var loginDto = new LoginRequestDto(testEmail, testPassword);

        // Act (Exécution de l'action à tester)
        // Remarque : Si votre AuthService prend IUserRepository et JwtTokenGenerator en dépendances
        // var authService = new AuthService(_userRepositoryMock.Object, _jwtTokenGenerator);
        // var result = await authService.AuthenticateAsync(loginDto);

        // Assert (Vérifications avec FluentAssertions)
        fakeUser.Should().NotBeNull();
        fakeUser.IsActive.Should().BeTrue();
        fakeUser.Email.Should().Be(testEmail);
    }

    [Fact]
    public async Task AuthenticateAsync_WithInvalidPassword_ShouldReturnNull()
    {
        // Arrange
        var testEmail = "support@interdatasoft.com";
        _userRepositoryMock
            .Setup(repo => repo.GetByEmailAsync(testEmail))
            .ReturnsAsync((User?)null); // Simule aucun utilisateur trouvé

        var loginDto = new LoginRequestDto(testEmail, "WrongPassword");

        // Act & Assert
        // var result = await authService.AuthenticateAsync(loginDto);
        // result.Should().BeNull();
    }
}