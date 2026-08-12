using System.ComponentModel.DataAnnotations;

namespace EPizza.UI.Models.ViewModels
{
    public class AddressViewModel
    {

        [StringLength(50,ErrorMessage ="Street should not be more than 50")]
        public string Street { get; set; }
        public string ZipCode { get; set; }
        public string City { get; set; }
        public string Locality { get; set; }
        public string PhoneNumber { get; set; }

    }
}
