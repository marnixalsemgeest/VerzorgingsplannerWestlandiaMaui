using System;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;

namespace verzorgingsgravenzande.Models
{
    public class Item
    {
        public string Id { get; set; }
        public string Text { get; set; }
        public string Time { get; set; }
        public Color BackgroundColor { get; set; }
        public string Player { get; internal set; }
        public string Description { get; internal set; }
        public PlanningDetail PlanningDetail { get; internal set; }
        public Color LineColor { get; internal set; }
        public double CellHeight { get; internal set; }
        public DateTime StartTime { get; internal set; }
        public DateTime EndTime { get; internal set; }
        public bool CanSelect { get; set; }
        public TimeSpan BeforeTime { get; set; }
        public TimeSpan AfterTime { get; set; }
        public bool HasValue { get; set; }
        public int MaxLines { get; set; }
    }
}