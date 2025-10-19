namespace KYM.Persistance
{
    public abstract class Model
    {
        public Guid Id { get; set; }

        public DateTime Created { get; set; }

        public DateTime Modified { get; set; }

        public bool Deleted { get; set; }
    }
}