using IdentityAPI.CoreLayer.Configuration;
using IdentityAPI.CoreLayer.DTOs;
using IdentityAPI.CoreLayer.Entites;
using IdentityAPI.CoreLayer.Repositories;
using IdentityAPI.CoreLayer.Services;
using IdentityAPI.CoreLayer.UnitOfWork;
using IdentityProject.SharedLibrary.Dtos;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IdentityAPI.BusinessLayer.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly List<Client> _clients;
        private readonly ITokenService _tokenService;
        private readonly UserManager<AppUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IGenericRepository<UserRefreshToken> _genericService;

        public AuthenticationService(IOptions<List<Client>> optionClient, ITokenService tokenService, UserManager<AppUser> userManager,
            IUnitOfWork unitOfWork, IGenericRepository<UserRefreshToken> genericService)
        {
            _clients = optionClient.Value;
            _tokenService = tokenService;
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _genericService = genericService;
        }

        public async Task<Response<TokenDto>> CreateTokenAsync(LoginDto login)
        {
            if(login == null) throw new ArgumentNullException(nameof(login));

            var user =await _userManager.FindByEmailAsync(login.Email);

            if(user == null) return Response<TokenDto>.Fail("Email or Password is wrong", 400, true);

            if(!await _userManager.CheckPasswordAsync(user,login.Password))
                return Response<TokenDto>.Fail("Email or Password is wrong", 400, true);
           
            var token =  _tokenService.CreateToken(user);

            var userRefreshToken = await _genericService.Where(x => x.UserId == user.Id).SingleOrDefaultAsync();
            
            if(userRefreshToken == null)
            {
                await _genericService.AddAsync(new UserRefreshToken
                {
                    UserId = user.Id,
                    Code = token.RefreshToken,
                    Expiration = token.RefreshTokenExpiration
                });
            }
            else
            {
                userRefreshToken.Code= token.RefreshToken;
                userRefreshToken.Expiration= token.RefreshTokenExpiration;
            }

            await _unitOfWork.CommitAsync();

            return Response<TokenDto>.Success(token,200);
        }

        public Response<ClientTokenDto> CreateTokenByClient(ClientLoginDto clientLoginDto)
        {
            var client = _clients.SingleOrDefault(x => x.Id == clientLoginDto.ClientId && x.Secret == clientLoginDto.ClientSecret);

            if(client == null)
            {
                return Response<ClientTokenDto>.Fail("ClientId or ClientSecret not found",404,true);
            }

            var token = _tokenService.CreateTokenByClient(client);

            return Response<ClientTokenDto>.Success(token,200);
        }

        public async Task<Response<TokenDto>> CreateTokenByRefreshToken(string refreshToken)
        {
            var existRefreshToken = await _genericService.Where(x => x.Code == refreshToken).SingleOrDefaultAsync();

            if (existRefreshToken == null) return Response<TokenDto>.Fail("Refresh Token not found", 404, true);

            var user  = await _userManager.FindByIdAsync(existRefreshToken.UserId);

            if (user == null) return Response<TokenDto>.Fail("User Id not found", 404, true);

            var tokenDto = _tokenService.CreateToken(user);

            existRefreshToken.Code = tokenDto.RefreshToken;
            existRefreshToken.Expiration = tokenDto.RefreshTokenExpiration;

            await _unitOfWork.CommitAsync();    

            return Response<TokenDto>.Success(tokenDto, 200);
        }

        public async Task<Response<NoDataDto>> RevokeRefreshToken(string refreshToken)
        {
            var existRefreshToken = await _genericService.Where(x=>x.Code == refreshToken).SingleOrDefaultAsync();

            if (existRefreshToken == null) return Response<NoDataDto>.Fail("Refresh Token not found", 404, true);

            _genericService.Remove(existRefreshToken);

            await _unitOfWork.CommitAsync();

            return Response<NoDataDto>.Success(200);
        }
    }
}
