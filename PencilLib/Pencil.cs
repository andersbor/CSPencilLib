namespace PencilLib
{
    public class Pencil
    {
        public int Id { get; set; }
        public int Length { get; set; }
        public String? Color { get; set; }

        public void ValidateLength()
        {
            if (Length <= 0)
            {
                throw new ArgumentOutOfRangeException("pencil short: " + Length);
            }
        }
    }
}
