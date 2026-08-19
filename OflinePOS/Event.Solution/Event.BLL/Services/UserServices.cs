using Event.DAL.Repositories;
using Event.Models;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event.BLL.Services
{
    public class UserServices
    {

        private readonly UserRepository _userRepository;

        public UserServices(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task RegisterUserAsync(User user)
        {
            await _userRepository.AddUserAsync(user);
        }

        public byte[] GenerateQRCode(string content)
        {
            using (var generator = new QRCodeGenerator())
            {
                var data = generator.CreateQrCode(content, QRCodeGenerator.ECCLevel.Q);
                using (var qrCode = new PngByteQRCode(data))
                {
                    return qrCode.GetGraphic(20);
                }
            }
        }
    }
}
