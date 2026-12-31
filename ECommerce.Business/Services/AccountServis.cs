using ECommerce.Business.Integrations.Email;
using ECommerce.Business.Integrations.Email.Templates;
using ECommerce.Business.Mapping;
using ECommerce.Business.Results;
using ECommerce.Business.Settings;
using ECommerce.Business.Validators;
using ECommerce.DataAccess.Interfaces;
using ECommerce.DataAccess.Interfaces.Repositories;
using ECommerce.Entities.Concrete;
using ECommerce.Entities.Enums;
using ECommerce.Entities.Models.Accounts;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace ECommerce.Business.Services;

public class AccountServis : BaseService
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IDateTimeService _dateTimeService;
    private readonly IUserTokenRepository _userTokenRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IEmailService _emailService;
    private readonly LinkService _linkService;
    private readonly TokenSettings _tokenSettings;
    public AccountServis(
        IUnitOfWork unitOfWork,
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        IDateTimeService dateTimeService,
        IUserTokenRepository userTokenRepository,
        ICurrentUserService currentUserService,
        IEmailService emailService,
        LinkService linkService,
        IOptionsSnapshot<TokenSettings> tokenSettings)
        : base(unitOfWork)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _dateTimeService = dateTimeService;
        _userTokenRepository = userTokenRepository;
        _currentUserService = currentUserService;
        _emailService = emailService;
        _linkService = linkService;
        _tokenSettings = tokenSettings.Value;
    }

    #region AccountServis Method
    // Password Hash Method
    public static string HashPassword(string password)
    {
        var bytes = Encoding.UTF8.GetBytes(password);
        var hashBytes = SHA256.HashData(bytes);

        return Convert.ToHexString(hashBytes);
    }

    //Token Generate Method
    private static string GenerateToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(32);

        return Convert.ToHexString(bytes);
    }

    //Token Hash Method
    private static string HashToken(string token)
    {
        var bytes = Encoding.UTF8.GetBytes(token);
        var hashBytes = SHA256.HashData(bytes);

        return Convert.ToHexString(hashBytes);
    }

    // Token move method
    private string CreateEmailConfirmationToken(UserEntity user)
    {
        var token = GenerateToken();

        user.Tokens.Add(new UserTokenEntity
        {
            TokenType = UserTokenType.EmailConfirmation,
            TokenHash = HashToken(token),
            ExpiresAt = _dateTimeService.UtcNow
                .AddHours(_tokenSettings.EmailConfirmationHours),
            CreatedIpAddress = _currentUserService.IpAddress,
            CreatedUserAgent = _currentUserService.UserAgent
        });

        return token;
    }
    #endregion

    #region User SignUp
    public async Task<Result> SignUpAsync(SignUpModel model, CancellationToken cancellationToken)
    {
        var validation = ModelValidator.Validate(model);
        if (!validation.IsSuccess)
            return validation;

        // Name benzersizlik kontrolü
        var userNameExists = await _userRepository.AnyAsync(u => u.Name == model.Name.Trim().ToLower(), cancellationToken);
        if (userNameExists)
            return Result.Failure("Bu kullanıcı Adı zaten kullanılıyor.");

        // Email benzersizlik kontrolü
        var emailExists = await _userRepository.AnyAsync(u => u.Email == model.Email.Trim().ToLower(), cancellationToken);
        if (emailExists)
            return Result.Failure("Bu email zaten kullanılıyor.");

        // Password Hash
        var passwordHash = HashPassword(model.Password);
        var newUser = model.ToEntity(passwordHash);

        // User role işlemleri
        var customerRole = await _roleRepository.GetAsync(r => r.Name.ToLower() == "customer", cancellationToken);
        if (customerRole == null)
            return Result.Failure("Müşteri rolü bulunamadı.");

        newUser.Roles.Add(customerRole);

        // Email token işlemleri
        var token = CreateEmailConfirmationToken(newUser);

        _userRepository.Add(newUser);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Email Confirmation
        try
        {
            var confirmLink = _linkService.GetEmailConfirmationLink(token);

            await _emailService.SendAsync(
                newUser.Email,
                EmailConfirmationTemplate.Subject,
                EmailConfirmationTemplate.Create(newUser.Name, confirmLink),
                cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // TODO: Loglama eklenecek.

            return Result.Success(
                "Üyelik oluşturuldu ancak doğrulama e-postası gönderilemedi.");
        }

        return Result.Success(
            "Üyelik başarıyla oluşturuldu. Lütfen e-posta adresinizi doğrulayın.");
    }
    #endregion

    #region User Login
    public async Task<Result<LogInResponseModel>> LoginAsync(LogInRequestModel model, CancellationToken cancellationToken = default)
    {
        var validation = ModelValidator.Validate(model);
        if (!validation.IsSuccess)
            return Result<LogInResponseModel>.Failure(validation.Message);

        // kullanıcı bilgilerine erişim
        var userNameOrEmail = model.UserNameOrEmail.Trim().ToLower();
        var user = await _userRepository.GetWithRolesAsync(u => u.Name == userNameOrEmail || u.Email == userNameOrEmail, cancellationToken);

        // Kullanıcı yok veya şifre kontrolü
        if (user == null || user.PasswordHash != HashPassword(model.Password))
            return Result<LogInResponseModel>.Failure("Kullanıcı adı, e-posta veya şifre hatalı.");

        // Email doğrulaması yapılmış mı?
        if (!user.IsEmailConfirmed)
            return Result<LogInResponseModel>.Failure("E-posta adresiniz henüz doğrulanmamıştır.");

        var response = user.ToLoginResponse();

        return Result<LogInResponseModel>.Success(response, "Giriş başarılı.");
    }
    #endregion

    #region Email Confirmation
    public async Task<Result> ConfirmEmailAsync(string token, CancellationToken cancellationToken)
    {
        // Token var mı?
        if (string.IsNullOrWhiteSpace(token))
            return Result.Failure("Geçersiz doğrulama bağlantısı.");

        var tokenHash = HashToken(token);

        var userToken = await _userTokenRepository.GetByHashAsync(
            tokenHash,
            UserTokenType.EmailConfirmation,
            cancellationToken);

        var now = _dateTimeService.UtcNow;

        // Token geçerlilik kontrolleri
        if (userToken == null)
            return Result.Failure("Geçersiz doğrulama bağlantısı.");

        if (userToken.UsedAt != null)
            return Result.Failure("Bu bağlantı daha önce kullanılmış.");

        if (userToken.RevokedAt is not null)
            return Result.Failure("Bu bağlantı iptal edilmiş.");

        if (userToken.ExpiresAt <= now)
            return Result.Failure("Doğrulama bağlantısının süresi dolmuş.");

        // User kontrolleri
        var user = await _userRepository.GetAsync(u => u.Id == userToken.UserId, cancellationToken);
        if (user == null)
            return Result.Failure("Kullanıcı bulunamadı.");

        if (user.IsEmailConfirmed)
            return Result.Failure("E-posta adresiniz zaten doğrulanmış.");

        user.IsEmailConfirmed = true;

        userToken.UsedAt = now;
        userToken.UsedIpAddress = _currentUserService.IpAddress;
        userToken.UsedUserAgent = _currentUserService.UserAgent;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success("E-posta adresiniz başarıyla doğrulandı.");
    }
    #endregion

    #region Email Resend Confirmation
    public async Task<Result> EmailResendConfirmationAsync(EmailResendConfirmationModel model, CancellationToken cancellationToken = default)
    {
        var validation = ModelValidator.Validate(model);
        if (!validation.IsSuccess)
            return validation;

        var email = model.Email.Trim();

        var user = await _userRepository.GetAsync(u => u.Email == email, cancellationToken);

    }
    #endregion
}