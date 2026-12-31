namespace HospitalReg.models
{
    public class User : BaseModel
    {
        public string Ad { get; set; } = "";
        public string Soyad { get; set; } = "";
        public string Email { get; set; } = "";
        public string Telefon { get; set; } = "";
    }
}
