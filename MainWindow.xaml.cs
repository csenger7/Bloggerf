using System;
using System.Linq;
using System.Windows;
using System.Xml.Linq;

namespace Blog
{
    public partial class MainWindow : Window
    {
        private BlogDbContext _context = new BlogDbContext();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void OpenRegister_Click(object sender, RoutedEventArgs e)
        {

            Window registerWindow = new Window
            {
                Title = "Blogger regisztráció",
                Content = new BloggerRegister(),
                Width = 500,
                Height = 400,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };

            registerWindow.ShowDialog();
        }

        private void BloggerCount_Click(object sender, RoutedEventArgs e)
        {
            OutputList.Items.Clear();
            int count = _context.Bloggers.Count();
            OutputList.Items.Add($"Összes blogger: {count}");
        }

        private void BloggerNamesEmails_Click(object sender, RoutedEventArgs e)
        {
            OutputList.Items.Clear();

            var bloggers = _context.Bloggers
                .Select(b => new { b.Name, b.Email })
                .ToList();

            foreach (var b in bloggers)
            {
                OutputList.Items.Add($"{b.Name} - {b.Email}");
            }
        }

        private void OldestBlogger_Click(object sender, RoutedEventArgs e)
        {
            OutputList.Items.Clear();

            var oldest = _context.Bloggers
                .OrderBy(b => b.RegTime)
                .FirstOrDefault();

            if (oldest != null)
            {
                OutputList.Items.Add(
                    $"ID: {oldest.Id}, Név: {oldest.Name}, Email: {oldest.Email}, RegTime: {oldest.RegTime}"
                );
            }
            else
            {
                OutputList.Items.Add("Nincs blogger az adatbázisban.");
            }
        }
    }
}
