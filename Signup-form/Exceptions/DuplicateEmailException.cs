namespace Signup_form.Exceptions
{
    public class DuplicateEmailException : Exception
    {
        public DuplicateEmailException(string message)
            : base(message)
        {
        }
    }
}
