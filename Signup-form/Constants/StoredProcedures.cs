namespace Signup_form.Constants
{
    public static class StoredProcedures
    {
        public const string CheckEmail = "CheckEmail";
        public const string AddUsers = "AddUsers";
        public const string GetUserByEmail = "GetUserByEmail";

        public const string SaveRefreshToken = "SaveRefreshToken";
        public const string GetRefreshToken = "GetRefreshToken";
        public const string RotateRefreshToken = "RotateRefreshToken";
        public const string RevokeAllUserTokens = "RevokeAllUserTokens";

        public const string GetUserById = "GetUserById";
    }
}
