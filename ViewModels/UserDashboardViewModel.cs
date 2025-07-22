namespace GorevTakipSistemi.ViewModels
{
    public class UserDashboardViewModel
    {
        public int TotalTasks { get; set; } //Toplam Görevler
        public int PendingTasks { get; set; } //Bekleyen Görevler
        public int InProgressTasks { get; set; } //Devam Eden Görevler
        public int CompletedTasks { get; set; } //Tamamlanan Görevler

    }
}