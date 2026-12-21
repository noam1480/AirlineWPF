using System;
using Model;
using ViewModel;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace AirlineWPF
{
    /// <summary>
    /// Interaction logic for loginPage.xaml
    /// </summary>
    public partial class loginPage : Page
    {
        public loginPage()
        {
            InitializeComponent();
        }

        private static bool ValidEmail(string email)
        {
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        private void CheckLogin(object sender, RoutedEventArgs e)
        {
            LoginMessage.Foreground = System.Windows.Media.Brushes.DarkRed;
            bool emailValid = ValidEmail(LoginEmail.Text.Trim());
            LoginMessage.Text = emailValid ? "" : "יש להזין כתובת דוא״ל תקינה.";
            LoginButton.IsEnabled = emailValid && LoginPassword.Password.Length > 0;
        }

        private void CheckRegistration(object sender, RoutedEventArgs e)
        {

            RegisterButton.IsEnabled = false;
            string name = FullName.Text.Trim();
            string email = RegistrationEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) ||
                !Regex.IsMatch(name, @"^[a-zA-Z]+( [a-zA-Z]+)*$"))
            {
                RegisterMessage.Text = "יש להזין שם באותיות באנגלית בלבד.";
                return;
            }

            if (!ValidEmail(email))
            {
                RegisterMessage.Text = "יש להזין כתובת דוא״ל תקינה.";
                return;
            }

            if (!Regex.IsMatch(RegistrationPassword.Password, @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,}$"))
            {
                RegisterMessage.Text = "נדרשים לפחות 8 תווים, אות גדולה ואות קטנה באנגלית וספרה.";
                return;
            }

            if (RegistrationPassword.Password != ConfirmPassword.Password)
            {
                RegisterMessage.Text = "הסיסמאות אינן תואמות.";
                return;
            }

            try
            {
                if (FindUser(email) != null)
                {
                    RegisterMessage.Text = "כתובת הדוא״ל כבר רשומה במערכת.";
                    return;
                }
            }
            catch (Exception)
            {
                RegisterMessage.Text = "לא ניתן לבדוק את המייל כרגע. בדקו את החיבור למסד הנתונים.";
                return;
            }

            RegisterMessage.Text = "";
            RegisterButton.IsEnabled = true;
        }

        private Users? FindUser(string email)
        {
            UsersDB db = new UsersDB();
            UsersList users = db.SelectAll();
            foreach (Users user in users)
            {
                if (user.Email.Trim().ToLower() == email.ToLower())
                    return user;
            }
            return null;
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string email = LoginEmail.Text.Trim();
            try
            {
                Users? user = FindUser(email);
                if (user == null)
                {
                    LoginPassword.Clear();
                    RegistrationPassword.Clear();
                    ConfirmPassword.Clear();
                    RegistrationEmail.Text = email;
                    RegisterTab.IsSelected = true;
                    RegisterMessage.Text = "לא נמצא חשבון עם המייל הזה. אפשר להירשם כאן.";
                    return;
                }

                if (!user.IsActive || LoginPassword.Password!=user.Pass)    
                {
                    LoginMessage.Text = "הסיסמה שגויה או שהחשבון אינו פעיל.";
                    return;
                }

                LoginPassword.Clear();
                LoginMessage.Foreground = System.Windows.Media.Brushes.DarkGreen;
                LoginMessage.Text = "התחברת בהצלחה, " + user.Name;
            }
            catch (Exception)
            {
                LoginMessage.Text = "לא ניתן לבדוק את החשבון כרגע. נסו שוב.";
            }
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            // בודקים שוב לפני השמירה למקרה שהמייל נרשם בינתיים.
            CheckRegistration(sender, e);
            if (!RegisterButton.IsEnabled)
                return;

            string email = RegistrationEmail.Text.Trim();
            try
            {
                Users user = new Users();
                user.Name = FullName.Text.Trim();
                user.Email = email;
                user.Pass = RegistrationPassword.Password;
                user.IsActive = true;

                UsersDB db = new UsersDB();
                db.Insert(user);
                if (db.SaveChanges() < 1)
                {
                    RegisterMessage.Text = "החשבון לא נשמר. נסו שוב.";
                    return;
                }
            }
            catch (Exception)
            {
                RegisterMessage.Text = "שמירת החשבון נכשלה. בדקו את החיבור למסד הנתונים.";
                return;
            }

            FullName.Clear();
            RegistrationEmail.Clear();
            RegistrationPassword.Clear();
            ConfirmPassword.Clear();
            RegisterMessage.Text = "";
            LoginTab.IsSelected = true;
            LoginEmail.Text = email;
            LoginPassword.Clear();
            LoginMessage.Foreground = System.Windows.Media.Brushes.DarkGreen;
            LoginMessage.Text = "ההרשמה הצליחה.";
        }
    }
}
