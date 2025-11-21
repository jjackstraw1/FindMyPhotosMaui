using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FindMyPhotosMaui.Interface;

namespace FindMyPhotosMaui.Services
{
    public class SecureStorageService : ISecureStorageService
    {
        public async Task<string> Get(string key)
        {
            return await SecureStorage.Default.GetAsync(key);
        }

        public async Task Save(string key, string value)
        {
            await SecureStorage.Default.SetAsync(key, value);
        }

        public bool Remove(string key)
        {
            return SecureStorage.Default.Remove(key);
        }
    }
}
