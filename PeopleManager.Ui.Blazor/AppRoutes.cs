namespace PeopleManager.Ui.Blazor
{
    public static class AppRoutes
    {
        private const string CreateName = "new";
        private const string EditName = "modify";

        public static class Account
        {
            public const string SignIn = "/sign-in";
            public const string Register = "/register";
        }
        public static class Dashboard
        {
            public const string Index = "/";
            public const string Details = $"/details/{{id:int}}";

            public static string GetDetailsUrl(int id)
            {
                return Details.Replace("{id:int}", id.ToString());
            }
        }

        public static class People
        {
            private const string Controller = "people";

            public const string Index = $"/{Controller}";
            public const string Create = $"/{Controller}/{CreateName}";
            public const string Edit = $"/{Controller}/{{id:int}}/{EditName}";

            public static string GetEditUrl(int id)
            {
                return Edit.Replace("{id:int}", id.ToString());
            }
        }

        public static class Functions
        {
            private const string Controller = "functions";

            public const string Index = $"/{Controller}";
            public const string Create = $"/{Controller}/create";
            public const string Edit = $"/{Controller}/{{id:int}}/edit";

            public static string GetEditUrl(int id)
            {
                return Edit.Replace("{id:int}", id.ToString());
            }
        }
    }
}
