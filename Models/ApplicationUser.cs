using Microsoft.AspNetCore.Identity;

namespace WebApiAssignment.Models
{
     // يرث من IdentityUser ليحصل تلقائياً على حقول اسم المستخدم والبريد وكلمة المرور المشفرة
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}