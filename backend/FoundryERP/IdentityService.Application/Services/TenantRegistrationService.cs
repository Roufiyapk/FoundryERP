
using IdentityService.Application.DTOs.Tenants;
using IdentityService.Application.Interfaces.Repositories;
using IdentityService.Application.Interfaces.Services;
using IdentityService.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace IdentityService.Application.Services;

public class TenantRegistrationService : ITenantRegistrationService
{
    private readonly ITenantRepository _tenantRepository;
    private readonly IPendingTenantRegistrationRepository _pendingRepository;
    private readonly IOtpService _otpService;
    private readonly IEmailService _emailService;
    private readonly IIdentityUserService _identityUserService;
    private readonly IPasswordHashService _passwordHashService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<TenantRegistrationService> _logger;

    public TenantRegistrationService(
        ITenantRepository tenantRepository,
        IPendingTenantRegistrationRepository pendingRepository,
        IOtpService otpService,
        IEmailService emailService,
        IIdentityUserService identityUserService,
        IPasswordHashService passwordHashService,
        IUnitOfWork unitOfWork,
        ILogger<TenantRegistrationService> logger)
    {
        _tenantRepository = tenantRepository;
        _pendingRepository = pendingRepository;
        _otpService = otpService;
        _emailService = emailService;
        _identityUserService = identityUserService;
        _passwordHashService = passwordHashService;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Guid> RegisterTenantAsync(
        RegisterTenantRequest request)
    {
        _logger.LogInformation(
            "Tenant registration started.");

        var email = request.AdminEmail.Trim().ToLowerInvariant();

        var emailExists =
            await _identityUserService.AdminEmailExistsAsync(email);

        if (emailExists)
        {
            _logger.LogWarning(
                "Tenant registration rejected because admin email is already registered.");

            throw new InvalidOperationException(
                "This admin email is already registered.");
        }

        var existingPending =
            await _pendingRepository.GetByAdminEmailAsync(email);

        if (existingPending != null)
        {
            if (existingPending.LastOtpSentAt.HasValue &&
                existingPending.LastOtpSentAt.Value.AddSeconds(60) >
                DateTime.UtcNow)
            {
                _logger.LogWarning(
                    "OTP resend request rejected due to cooldown.");

                throw new InvalidOperationException(
                    "Please wait before requesting another OTP.");
            }

            await _pendingRepository.DeleteAsync(existingPending.Id);

            _logger.LogInformation(
                "Previous pending tenant registration removed.");
        }

        var otp = _otpService.GenerateOtp();

        var passwordHash =
            _passwordHashService.HashPassword(request.Password);

        var otpHash = _otpService.HashOtp(otp);

        var now = DateTime.UtcNow;

        var pendingRegistration = new PendingTenantRegistration
        {
            Id = Guid.NewGuid(),
            CompanyName = request.CompanyName,
            IndustryType = request.IndustryType,
            CompanyEmail = request.CompanyEmail,
            PhoneNumber = request.PhoneNumber,
            Country = request.Country,
            FirstName = request.FirstName,
            LastName = request.LastName,
            AdminEmail = email,
            PasswordHash = passwordHash,
            OtpHash = otpHash,
            OtpExpiresAt = now.AddMinutes(5),
            FailedAttempts = 0,
            LastOtpSentAt = now,
            CreatedAt = now,
            ExpiresAt = now.AddMinutes(30)
        };

        await _pendingRepository.AddAsync(pendingRegistration);

        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation(
            "Pending tenant registration saved successfully. RegistrationId: {RegistrationId}",
            pendingRegistration.Id);

        try
        {
            await _emailService.SendEmailAsync(
                email,
                "FoundryERP - Email Verification",
                $"Your verification OTP is: {otp}\n\n" +
                "This OTP is valid for 5 minutes.");

            _logger.LogInformation(
                "Tenant registration OTP email sent successfully. RegistrationId: {RegistrationId}",
                pendingRegistration.Id);
        }
        catch
        {
            await _pendingRepository.DeleteAsync(
                pendingRegistration.Id);

            await _unitOfWork.SaveChangesAsync();

            throw;
        }

        _logger.LogInformation(
            "Tenant registration request completed. Awaiting OTP verification. RegistrationId: {RegistrationId}",
            pendingRegistration.Id);

        return pendingRegistration.Id;
    }

    public async Task<bool> VerifyEmailOtpAsync(
        VerifyEmailOtpRequest request)
    {
        _logger.LogInformation(
            "Email OTP verification started.");

        var email = request.AdminEmail.Trim().ToLowerInvariant();

        var pending =
            await _pendingRepository.GetByAdminEmailAsync(email);

        if (pending == null)
        {
            _logger.LogWarning(
                "OTP verification failed because pending registration was not found.");

            return false;
        }

        var now = DateTime.UtcNow;

        if (pending.ExpiresAt <= now)
        {
            _logger.LogWarning(
                "Tenant registration expired. RegistrationId: {RegistrationId}",
                pending.Id);

            await _pendingRepository.DeleteAsync(pending.Id);

            await _unitOfWork.SaveChangesAsync();

            return false;
        }

        if (pending.OtpExpiresAt <= now)
        {
            _logger.LogWarning(
                "OTP verification failed because OTP expired. RegistrationId: {RegistrationId}",
                pending.Id);

            return false;
        }

        if (pending.FailedAttempts >= 5)
        {
            _logger.LogWarning(
                "OTP verification blocked because maximum failed attempts reached. RegistrationId: {RegistrationId}",
                pending.Id);

            return false;
        }

        var isValidOtp = _otpService.VerifyOtp(
            request.Otp,
            pending.OtpHash);

        if (!isValidOtp)
        {
            pending.FailedAttempts++;

            await _pendingRepository.UpdateAsync(pending);

            await _unitOfWork.SaveChangesAsync();

            _logger.LogWarning(
                "Invalid OTP submitted. RegistrationId: {RegistrationId}, FailedAttempts: {FailedAttempts}",
                pending.Id,
                pending.FailedAttempts);

            return false;
        }

        _logger.LogInformation(
            "Email OTP verified successfully. RegistrationId: {RegistrationId}",
            pending.Id);

        string tenantCode;

        do
        {
            tenantCode =
                $"TEN-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
        }
        while (await _tenantRepository.TenantCodeExistsAsync(tenantCode));

        // Manual mapping: PendingTenantRegistration -> Tenant
        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            CompanyName = pending.CompanyName,
            IndustryType = pending.IndustryType,
            CompanyEmail = pending.CompanyEmail,
            PhoneNumber = pending.PhoneNumber,
            Country = pending.Country,
            TenantCode = tenantCode,
            IsActive = true,
            CreatedAt = now
        };

        var adminRequest = new CreateAdminUserRequest
        {
            TenantId = tenant.Id,
            FirstName = pending.FirstName,
            LastName = pending.LastName,
            Email = email,
            PasswordHash = pending.PasswordHash
        };

        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            var emailExists =
                await _identityUserService.AdminEmailExistsAsync(email);

            if (emailExists)
            {
                throw new InvalidOperationException(
                    "This admin email is already registered.");
            }

            await _tenantRepository.AddAsync(tenant);

            await _identityUserService.CreateAdminUserAsync(
                adminRequest);

            await _pendingRepository.DeleteAsync(pending.Id);
        });

        _logger.LogInformation(
            "Tenant and company admin created successfully. TenantId: {TenantId}",
            tenant.Id);

        return true;
    }
}
