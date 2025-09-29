using IdentityAPI.CoreLayer.Configuration;
using IdentityAPI.CoreLayer.DTOs;
using IdentityAPI.CoreLayer.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IdentityAPI.CoreLayer.Services
{
    public interface ITokenService
    {
        TokenDto CreateToken(AppUser user);

        ClientTokenDto CreateTokenByClient(Client client);
    }
}
