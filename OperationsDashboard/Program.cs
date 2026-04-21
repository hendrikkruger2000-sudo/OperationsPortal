using Microsoft.EntityFrameworkCore;
using System;
using System.Windows.Forms;
using OperationsPortal.Models;

namespace OperationsDashboard
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite("Data Source=C:\\Users\\Hendrik\\Documents\\Operations Portal\\OperationsPortal\\OperationsPortal\\operations.db")// ✅ same as DefaultConnection
                .Options;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
        }
    }
}