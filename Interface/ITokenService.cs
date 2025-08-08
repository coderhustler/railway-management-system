using System.Threading.Tasks;
using RailWayManager.Models;

namespace RailWayManager.Interface
{
    public interface ITokenService
    {
        /// <summary>
        /// Generates a JWT for the specified user.
        /// </summary>
        /// <param name="user">User details to include in the token.</param>
        /// <returns>A JWT as a string.</returns>
        Task<string> CreateTokenAsync(User user);
    }
}
