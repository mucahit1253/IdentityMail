using Microsoft.AspNetCore.Identity;

public class CustomIdentityErrorDescriber : IdentityErrorDescriber
{
    public override IdentityError DuplicateEmail(string email) =>
        new IdentityError { Code = nameof(DuplicateEmail), Description = $"'{email}' email adresi zaten kullanılıyor." };

    public override IdentityError DuplicateUserName(string userName) =>
        new IdentityError { Code = nameof(DuplicateUserName), Description = $"'{userName}' zaten kayıtlı." };

    public override IdentityError PasswordTooShort(int length) =>
        new IdentityError { Code = nameof(PasswordTooShort), Description = $"Şifre en az {length} karakter olmalıdır." };

    public override IdentityError PasswordRequiresNonAlphanumeric() =>
        new IdentityError { Code = nameof(PasswordRequiresNonAlphanumeric), Description = "Şifre en az bir özel karakter (!, @, # vb.) içermelidir." };

    public override IdentityError PasswordRequiresDigit() =>
        new IdentityError { Code = nameof(PasswordRequiresDigit), Description = "Şifre en az bir rakam içermelidir." };

    public override IdentityError PasswordRequiresUpper() =>
        new IdentityError { Code = nameof(PasswordRequiresUpper), Description = "Şifre en az bir büyük harf içermelidir." };

    public override IdentityError PasswordRequiresLower() =>
        new IdentityError { Code = nameof(PasswordRequiresLower), Description = "Şifre en az bir küçük harf içermelidir." };

    public override IdentityError InvalidEmail(string email) =>
        new IdentityError { Code = nameof(InvalidEmail), Description = $"'{email}' geçerli bir email adresi değil." };
    public override IdentityError InvalidUserName(string userName) =>
        new IdentityError { Code = nameof(InvalidUserName), Description = $"'{userName}' geçerli bir kullanıcı adı değil, sadece harf ve rakam içerebilir." };
}