
namespace EPizza.Application.OptionModels
{
    public class JwtOptions
    {
        public string Secret { get; set; } = default!;
        public string Issuer {  get;set; }= default!;
        public string Audience { get; set; } = default!;
        public int TokenExpiryInMinutes { get; set; }
        public int RefreshTokenExpiryInDays { get; set; }
    }
}
