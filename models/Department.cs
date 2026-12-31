namespace HospitalReg.models
{
    public class Department : BaseModel
    {
        public string Ad { get; set; } = "";
        public List<Doctor> Hekimler { get; set; } = new List<Doctor>();
    }
}
