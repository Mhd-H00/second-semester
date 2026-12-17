// Authenticator.cs (fixed)
using LibrarySystem.Application;
using LibrarySystem.Domain.Users;

namespace LibrarySystem.Application;

/// <summary>
/// Provides authentication and user registration services for the library system.
/// </summary>
public sealed class Authenticator
{
    private readonly Library _library;

    /// <summary>
    /// Initializes a new instance of the Authenticator class.
    /// </summary>
    /// <param name="library">The library application service.</param>
    public Authenticator(Library library) => _library = library;

    /// <summary>
    /// Registers a new member in the library system.
    /// </summary>
    /// <param name="name">The member's full name.</param>
    /// <param name="email">The member's email address.</param>
    /// <param name="performedBy">The employee performing the registration.</param>
    public void RegisterMember(string name, string email, Employee performedBy)
    {
        var member = new Member(name, email);
        _library.RegisterUser(member, performedBy); // Register the new member using the library service.
    }
}