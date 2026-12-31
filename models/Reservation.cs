namespace HospitalReg.models
{
    public class Reservation : BaseModel
    {
        public string Tarix { get; set; } = "";
        public string Saat { get; set; } = "";
        public string SobeAdi { get; set; } = "";
        public string DoctorId { get; set; } = "";
        public string HekimAdi { get; set; } = "";
        public User User { get; set; } = new User();
    }
}
