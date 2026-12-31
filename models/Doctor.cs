namespace HospitalReg.models
{
    public class Doctor : BaseModel
    {
        public string Adi { get; set; } = "";
        public string Soyadi { get; set; } = "";
        public int IsTecrubesi { get; set; }
    }
}
