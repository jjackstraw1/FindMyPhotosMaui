using Microsoft.AspNetCore.Identity;

namespace FindMyPhotosMaui.Authorization
{
    public class ApplicationUser :IdentityUser

    {
        String? VectorLocation { get; set; }
    }
}
