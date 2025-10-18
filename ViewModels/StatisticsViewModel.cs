using Bingoly.Assets;
using Bingoly.Models;
using Bingoly.Services.Interfaces;
using Bingoly.Views.Statistics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LiveChartsCore;
using LiveChartsCore.Kernel.Sketches;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.Painting.Effects;
using SkiaSharp;
using System.Collections.ObjectModel;

namespace Bingoly.ViewModels
{
    public partial class StatisticsViewModel : ObservableObject
    {
        private readonly IStatisticService _statisticService;

        public int TotalVocabularyCount { get; private set; }
        public int ProficientVocabularyCount { get; private set; }
        public int CurrentStreak { get; private set; }
        public int LongestStreak { get; private set; }
        public int TotalStudyHours { get; private set; }
        public string FireImage { get; private set; } = string.Empty;
        public int GoalStudyMinutes { get; private set; }
        public double ActualStudyMinutes { get; private set; }
        public string ActualStudyTimeText
        {
            get
            {
                var hours = (int)(ActualStudyMinutes / 60);
                var minutes = (int)(ActualStudyMinutes % 60);

                if (ActualStudyMinutes < 60)
                    return $"{minutes} phút";

                if (minutes == 0)
                    return $"{hours} giờ";

                return $"{hours} giờ {minutes} phút";
            }
        }
        public string TodayDateText => DateTime.Today.ToString("d/M/yyyy");
        public int GoalProficientWords { get; private set; }
        public int ActualProficientWords { get; private set; }
        public string ProficientProgressText => $"{ActualProficientWords}/{GoalProficientWords} từ";
        public string RemainingProficientWordsText => ActualProficientWords >= GoalProficientWords
            ? "Đã hoàn thành"
            : $"Còn {GoalProficientWords - ActualProficientWords} từ";
        public int GoalNonProficientWords { get; private set; }
        public int ActualNonProficientWords { get; private set; }
        public string NonProficientProgressText => $"{ActualNonProficientWords}/{GoalNonProficientWords} từ";
        public string RemainingNonProficientWordsText => ActualNonProficientWords >= GoalNonProficientWords
            ? "Đã hoàn thành"
            : $"Còn {GoalNonProficientWords - ActualNonProficientWords} từ";
        public int CorrectCount { get; private set; }
        public int WrongCount { get; private set; }
        public string AccuracyText
        {
            get
            {
                var total = CorrectCount + WrongCount;
                if (total == 0) return "0%";
                var accuracy = (double)CorrectCount / total * 100;
                return accuracy % 1 == 0 ? $"{accuracy:F0}%" : $"{accuracy:F1}%";
            }
        }
        public string CorrectTotalText => $"{CorrectCount}/{CorrectCount + WrongCount} câu";

        [ObservableProperty]
        private object _currentContentView = new ProgressView();

        [ObservableProperty]
        private string _selectedTab = "Progress";

        [ObservableProperty]
        private object? _monthYearPickerViewModel;

        [ObservableProperty]
        private int _selectedYear;

        [ObservableProperty]
        private bool _isTooltipEnabled = true;

        private int SelectedMonth;

        private int _selectedYearForMonth;

        public int HighlightMonth => SelectedYear == _selectedYearForMonth ? SelectedMonth : 0;

        public string SelectedMonthYearText => $"Tháng {SelectedMonth}/{SelectedYear}";

        public ISeries[] ProficiencySeries { get; private set; } = [];
        public double ProficiencyPercentage { get; private set; }
        public int NonProficientVocabularyCount { get; private set; }
        public double NonProficiencyPercentage { get; private set; }

        public ISeries[] CefrSeries { get; private set; } = [];
        public ICartesianAxis[] CefrXAxes { get; private set; } = [new Axis { IsVisible = false, MinLimit = 0 }];
        public ICartesianAxis[] CefrYAxes { get; private set; } = [new Axis { IsVisible = false }];

        public ISeries[] WordTypeSeries { get; private set; } = [];
        public ICartesianAxis[] WordTypeXAxes { get; private set; } = [new Axis { IsVisible = false }];
        public ICartesianAxis[] WordTypeYAxes { get; private set; } = [new Axis { IsVisible = false, MinLimit = 0 }];

        public ISeries[] SevenDaysSeries { get; private set; } = [];
        public ICartesianAxis[] SevenDaysXAxes { get; private set; } = [];
        public ICartesianAxis[] SevenDaysYAxes { get; private set; } = [];

        public ISeries[] AccuracyAreaSeries { get; private set; } = [];
        public ICartesianAxis[] AccuracyXAxes { get; private set; } = [new Axis { IsVisible = false }];
        public ICartesianAxis[] AccuracyYAxes { get; private set; } = [];
        public string AverageAccuracyText { get; private set; } = string.Empty;

        public ObservableCollection<CalendarDay> CalendarDays { get; private set; } = [];

        public StatisticsViewModel(IStatisticService statisticService)
        {
            _statisticService = statisticService;

            // Tạo sẵn 42 ô cố định 1 lần duy nhất
            for (var i = 0; i < 42; i++)
            {
                CalendarDays.Add(new CalendarDay());
            }
        }

        private void DisposePaintObjects(ISeries[] series)
        {
            if (series == null) return;

            foreach (var s in series)
            {
                if (s is RowSeries<int> row)
                {
                    (row.Fill as IDisposable)?.Dispose();
                    (row.DataLabelsPaint as IDisposable)?.Dispose();
                }
                else if (s is ColumnSeries<int> column)
                {
                    (column.Fill as IDisposable)?.Dispose();
                    (column.DataLabelsPaint as IDisposable)?.Dispose();
                }
                else if (s is PieSeries<double> pie)
                {
                    (pie.Fill as IDisposable)?.Dispose();
                }
                else if (s is LineSeries<double> line)
                {
                    (line.Fill as IDisposable)?.Dispose();
                    if (line.Stroke is SolidColorPaint stroke)
                    {
                        (stroke.PathEffect as IDisposable)?.Dispose();
                        stroke.Dispose();
                    }
                }
            }
        }

        private void DisposeAxesPaint(ICartesianAxis[] axes)
        {
            if (axes == null) return;

            foreach (var axis in axes)
            {
                if (axis is Axis a)
                {
                    (a.LabelsPaint as IDisposable)?.Dispose();
                    (a.SeparatorsPaint as IDisposable)?.Dispose();
                }
            }
        }

        [RelayCommand]
        private void Progress()
        {
            SelectedTab = "Progress";
            CurrentContentView = new ProgressView();
            ProgressChart();
        }

        [RelayCommand]
        private async Task CefrAsync()
        {
            SelectedTab = "Cefr";
            CurrentContentView = new CefrView();
            await LoadCefrDataAsync();
        }

        [RelayCommand]
        private async Task TypeofWordAsync()
        {
            SelectedTab = "TypeofWord";
            CurrentContentView = new TypeofWordView();
            await LoadWordTypeDataAsync();
        }

        public async Task LoadStatisticsAsync()
        {
            var (total, proficient) = await _statisticService.GetVocabularyStatisticsAsync();
            TotalVocabularyCount = total;
            ProficientVocabularyCount = proficient;

            var (currentStreak, longestStreak, totalStudyHours) = await _statisticService.GetStreakStatisticsAsync();
            CurrentStreak = currentStreak;
            LongestStreak = longestStreak;
            TotalStudyHours = totalStudyHours;

            var hasStudiedToday = await _statisticService.HasStudiedTodayAsync();
            FireImage = hasStudiedToday ? "/Assets/Images/fire.png" : "/Assets/Images/no-fire.png";

            var (goalMinutes, actualMinutes, goalProficient, actualProficient, goalNonProficient, actualNonProficient, correctCount, wrongCount) = await _statisticService.GetDailyGoalProgressAsync();
            GoalStudyMinutes = goalMinutes;
            ActualStudyMinutes = actualMinutes;
            GoalProficientWords = goalProficient;
            ActualProficientWords = actualProficient;
            GoalNonProficientWords = goalNonProficient;
            ActualNonProficientWords = actualNonProficient;
            CorrectCount = correctCount;
            WrongCount = wrongCount;

            if (SelectedTab == "Progress")
            {
                ProgressChart();
            }
            else if (SelectedTab == "Cefr")
            {
                await LoadCefrDataAsync();
            }
            else if (SelectedTab == "TypeofWord")
            {
                await LoadWordTypeDataAsync();
            }

            await Load7DaysDataAsync();
            await LoadAccuracyDataAsync();
            LoadCalendarData();
        }

        private void ProgressChart()
        {
            DisposePaintObjects(ProficiencySeries);
            NonProficientVocabularyCount = TotalVocabularyCount - ProficientVocabularyCount;

            if (TotalVocabularyCount > 0)
            {
                ProficiencyPercentage = (double)ProficientVocabularyCount / TotalVocabularyCount * 100;
                NonProficiencyPercentage = (double)NonProficientVocabularyCount / TotalVocabularyCount * 100;
            }
            else
            {
                ProficiencyPercentage = 0;
                NonProficiencyPercentage = 0;
            }

            ProficiencySeries =
            [
                new PieSeries<double>
                {
                    Values = [ProficientVocabularyCount],
                    Fill = new SolidColorPaint(SKColor.Parse("#10BC16")),
                    InnerRadius = 85,
                    IsHoverable = false
                },
                new PieSeries<double>
                {
                    Values = [NonProficientVocabularyCount],
                    Fill = new SolidColorPaint(SKColor.Parse("#FDC927")),
                    InnerRadius = 85,
                    IsHoverable = false
                }
            ];
        }

        private async Task LoadCefrDataAsync()
        {
            DisposePaintObjects(CefrSeries);
            var cefrStats = await _statisticService.GetCefrStatisticsAsync();

            CefrSeries =
            [
                new RowSeries<int>
                {
                    Values = [cefrStats.A1],
                    Fill = cefrStats.A1 > 0 ?
                    new LinearGradientPaint(
                        new SKColor[] { SKColor.Parse("#2962FF"), SKColor.Parse("#448AFF") },
                        new SKPoint(0, 0.5f),
                        new SKPoint(1, 0.5f)) : new SolidColorPaint(SKColors.Transparent),
                    DataLabelsPaint = cefrStats.A1 > 0 ? new SolidColorPaint(SKColors.White) : new SolidColorPaint(SKColors.Transparent),
                    DataLabelsSize = 14,
                    DataLabelsPosition = DataLabelsPosition.End,
                    MaxBarWidth = 45,
                    IsHoverable = false,
                    Padding = 15
                },
                new RowSeries<int>
                {
                    Values = [cefrStats.A2],
                    Fill = cefrStats.A2 > 0 ?
                    new LinearGradientPaint(
                        new SKColor[] { SKColor.Parse("#00BFA5"), SKColor.Parse("#1DE9B6") },
                        new SKPoint(0, 0.5f),
                        new SKPoint(1, 0.5f)) : new SolidColorPaint(SKColors.Transparent),
                    DataLabelsPaint = cefrStats.A2 > 0 ? new SolidColorPaint(SKColors.White) : new SolidColorPaint(SKColors.Transparent),
                    DataLabelsSize = 14,
                    DataLabelsPosition = DataLabelsPosition.End,
                    MaxBarWidth = 45,
                    IsHoverable = false,
                    Padding = 15
                },
                new RowSeries<int>
                {
                    Values = [cefrStats.B1],
                    Fill = cefrStats.B1 > 0 ?
                    new LinearGradientPaint(
                        new SKColor[] { SKColor.Parse("#AEEA00"), SKColor.Parse("#C6FF00") },
                        new SKPoint(0, 0.5f),
                        new SKPoint(1, 0.5f)) : new SolidColorPaint(SKColors.Transparent),
                    DataLabelsPaint = cefrStats.B1 > 0 ? new SolidColorPaint(SKColors.White) : new SolidColorPaint(SKColors.Transparent),
                    DataLabelsSize = 14,
                    DataLabelsPosition = DataLabelsPosition.End,
                    MaxBarWidth = 45,
                    IsHoverable = false,
                    Padding = 15
                },
                new RowSeries<int>
                {
                    Values = [cefrStats.B2],
                    Fill = cefrStats.B2 > 0 ?
                    new LinearGradientPaint(
                        new SKColor[] { SKColor.Parse("#FF6D00"), SKColor.Parse("#FF9100") },
                        new SKPoint(0, 0.5f),
                        new SKPoint(1, 0.5f)) : new SolidColorPaint(SKColors.Transparent),
                    DataLabelsPaint = cefrStats.B2 > 0 ? new SolidColorPaint(SKColors.White) : new SolidColorPaint(SKColors.Transparent),
                    DataLabelsSize = 14,
                    DataLabelsPosition = DataLabelsPosition.End,
                    MaxBarWidth = 45,
                    IsHoverable = false,
                    Padding = 15
                },
                new RowSeries<int>
                {
                    Values = [cefrStats.C1],
                    Fill = cefrStats.C1 > 0 ?
                    new LinearGradientPaint(
                        new SKColor[] { SKColor.Parse("#D500F9"), SKColor.Parse("#E040FB") },
                        new SKPoint(0, 0.5f),
                        new SKPoint(1, 0.5f)) : new SolidColorPaint(SKColors.Transparent),
                    DataLabelsPaint = cefrStats.C1 > 0 ? new SolidColorPaint(SKColors.White) : new SolidColorPaint(SKColors.Transparent),
                    DataLabelsSize = 14,
                    DataLabelsPosition = DataLabelsPosition.End,
                    MaxBarWidth = 45,
                    IsHoverable = false,
                    Padding = 15
                },
                new RowSeries<int>
                {
                    Values = [cefrStats.C2],
                    Fill = cefrStats.C2 > 0 ?
                    new LinearGradientPaint(
                        new SKColor[] { SKColor.Parse("#FF1744"), SKColor.Parse("#FF5252") },
                        new SKPoint(0, 0.5f),
                        new SKPoint(1, 0.5f)) : new SolidColorPaint(SKColors.Transparent),
                    DataLabelsPaint = cefrStats.C2 > 0 ? new SolidColorPaint(SKColors.White) : new SolidColorPaint(SKColors.Transparent),
                    DataLabelsSize = 14,
                    DataLabelsPosition = DataLabelsPosition.End,
                    MaxBarWidth = 45,
                    IsHoverable = false,
                    Padding = 15
                },
                new RowSeries<int>
                {
                    Values = [cefrStats.Unknown],
                    Fill = cefrStats.Unknown > 0 ?
                    new LinearGradientPaint(
                        new SKColor[] { SKColor.Parse("#607D8B"), SKColor.Parse("#90A4AE") },
                        new SKPoint(0, 0.5f),
                        new SKPoint(1, 0.5f)) : new SolidColorPaint(SKColors.Transparent),
                    DataLabelsPaint = cefrStats.Unknown > 0 ? new SolidColorPaint(SKColors.White) : new SolidColorPaint(SKColors.Transparent),
                    DataLabelsSize = 14,
                    DataLabelsPosition = DataLabelsPosition.End,
                    MaxBarWidth = 45,
                    IsHoverable = false,
                    Padding = 15
                }
            ];
        }

        private async Task LoadWordTypeDataAsync()
        {
            DisposePaintObjects(WordTypeSeries);
            var wordTypeStats = await _statisticService.GetWordTypeStatisticsAsync();

            WordTypeSeries =
            [
                new ColumnSeries<int>
                {
                    Values = [wordTypeStats.Noun],
                    Fill = wordTypeStats.Noun > 0 ?
                    new LinearGradientPaint(
                        new SKColor[] { SKColor.Parse("#0066FF"), SKColor.Parse("#3399FF") },
                        new SKPoint(0.5f, 1),
                        new SKPoint(0.5f, 0)) : new SolidColorPaint(SKColors.Transparent),
                    DataLabelsPaint = wordTypeStats.Noun > 0 ? new SolidColorPaint(SKColors.White) : new SolidColorPaint(SKColors.Transparent),
                    DataLabelsSize = 14,
                    DataLabelsPosition = DataLabelsPosition.Top,
                    MaxBarWidth = 80,
                    IsHoverable = false,
                    Padding = 25
                },
                new ColumnSeries<int>
                {
                    Values = [wordTypeStats.Verb],
                    Fill = wordTypeStats.Verb > 0 ?
                    new LinearGradientPaint(
                        new SKColor[] { SKColor.Parse("#00B33C"), SKColor.Parse("#2EE066") },
                        new SKPoint(0.5f, 1),
                        new SKPoint(0.5f, 0)) : new SolidColorPaint(SKColors.Transparent),
                    DataLabelsPaint = wordTypeStats.Verb > 0 ? new SolidColorPaint(SKColors.White) : new SolidColorPaint(SKColors.Transparent),
                    DataLabelsSize = 14,
                    DataLabelsPosition = DataLabelsPosition.Top,
                    MaxBarWidth = 80,
                    IsHoverable = false,
                    Padding = 25
                },
                new ColumnSeries<int>
                {
                    Values = [wordTypeStats.Adjective],
                    Fill = wordTypeStats.Adjective > 0 ?
                    new LinearGradientPaint(
                        new SKColor[] { SKColor.Parse("#AA00FF"), SKColor.Parse("#DD66FF") },
                        new SKPoint(0.5f, 1),
                        new SKPoint(0.5f, 0)) : new SolidColorPaint(SKColors.Transparent),
                    DataLabelsPaint = wordTypeStats.Adjective > 0 ? new SolidColorPaint(SKColors.White) : new SolidColorPaint(SKColors.Transparent),
                    DataLabelsSize = 14,
                    DataLabelsPosition = DataLabelsPosition.Top,
                    MaxBarWidth = 80,
                    IsHoverable = false,
                    Padding = 25
                },
                new ColumnSeries<int>
                {
                    Values = [wordTypeStats.Adverb],
                    Fill = wordTypeStats.Adverb > 0 ?
                    new LinearGradientPaint(
                        new SKColor[] { SKColor.Parse("#E65C00"), SKColor.Parse("#FF8C29") },
                        new SKPoint(0.5f, 1),
                        new SKPoint(0.5f, 0)) : new SolidColorPaint(SKColors.Transparent),
                    DataLabelsPaint = wordTypeStats.Adverb > 0 ? new SolidColorPaint(SKColors.White) : new SolidColorPaint(SKColors.Transparent),
                    DataLabelsSize = 14,
                    DataLabelsPosition = DataLabelsPosition.Top,
                    MaxBarWidth = 80,
                    IsHoverable = false,
                    Padding = 25
                },
                new ColumnSeries<int>
                {
                    Values = [wordTypeStats.Unknown],
                    Fill = wordTypeStats.Unknown > 0 ?
                    new LinearGradientPaint(
                        new SKColor[] { SKColor.Parse("#607D8B"), SKColor.Parse("#90A4AE") },
                        new SKPoint(0.5f, 1),
                        new SKPoint(0.5f, 0)) : new SolidColorPaint(SKColors.Transparent),
                    DataLabelsPaint = wordTypeStats.Unknown > 0 ? new SolidColorPaint(SKColors.White) : new SolidColorPaint(SKColors.Transparent),
                    DataLabelsSize = 14,
                    DataLabelsPosition = DataLabelsPosition.Top,
                    MaxBarWidth = 80,
                    IsHoverable = false,
                    Padding = 25
                }
            ];
        }
        public async Task CheckAndResetStreakAsync()
        {
            await _statisticService.CheckAndResetStreakAsync();
        }

        private async Task Load7DaysDataAsync()
        {
            DisposePaintObjects(SevenDaysSeries);
            DisposeAxesPaint(SevenDaysXAxes);
            var data = await _statisticService.GetLast7DaysVocabularyAdditionsAsync();

            var dates = data.Select(d => d.Date.ToString("d/M/yy")).ToArray();
            var counts = data.Select(d => d.Count).ToArray();

            SevenDaysSeries =
            [
                new ColumnSeries<int>
                {
                    Values = counts,
                    Fill = new LinearGradientPaint(
                         new SKColor[] {
                            SKColor.Parse("#0091EA"),  
                            SKColor.Parse("#00BBF4"),  
                            SKColor.Parse("#00E5FF")   
                        },
                        new SKPoint(0.5f, 1),
                        new SKPoint(0.5f, 0)),
                    DataLabelsPaint = new SolidColorPaint(SKColors.White),
                    DataLabelsSize = 14,
                    DataLabelsPosition = DataLabelsPosition.Top,
                    MaxBarWidth = 60,
                    IsHoverable = false,
                    Padding = 12
                }
            ];

            SevenDaysXAxes =
            [
                new Axis
                {
                    Labels = dates,
                    LabelsRotation = 0,
                    TextSize = 12,
                    LabelsPaint = new SolidColorPaint(SKColors.White)
                }
            ];

            SevenDaysYAxes =
            [
                new Axis
                {
                    IsVisible = false,
                    MinLimit = 0
                }
            ];
        }

        private async Task LoadAccuracyDataAsync()
        {
            DisposePaintObjects(AccuracyAreaSeries);
            DisposeAxesPaint(AccuracyYAxes);

            var accuracyRates = await _statisticService.GetAllAccuracyRatesAsync();

            var average = accuracyRates.Any() ? accuracyRates.Average() : 0;
            var averageLine = Enumerable.Repeat(average, accuracyRates.Count()).ToArray();
            AverageAccuracyText = average % 1 == 0 ? $"{average:F0}%" : $"{average:F1}%";

            AccuracyAreaSeries =
            [
                new LineSeries<double>
                {
                    Values = accuracyRates,
                    Stroke = new SolidColorPaint(SKColor.Parse("#F600FF")) { StrokeThickness = 2 },
                    Fill = new LinearGradientPaint(
                        [SKColor.Parse("#66A020F0"), SKColor.Parse("#0DA020F0")],
                        new SKPoint(0.5f, 0),
                        new SKPoint(0.5f, 1)),
                    GeometrySize = 0,
                    LineSmoothness = 0,
                    IsHoverable = false,
                    EnableNullSplitting = false,
                    AnimationsSpeed = TimeSpan.Zero
                },
                new LineSeries<double>
                {
                    Values = averageLine,
                    Stroke = new SolidColorPaint(SKColor.Parse("#FFFF00"))
                    {
                        StrokeThickness = 1,
                        PathEffect = new DashEffect([2f, 2f])
                    },
                    Fill = null,
                    GeometrySize = 0,
                    LineSmoothness = 0,
                    IsHoverable = false,
                    EnableNullSplitting = false,
                    AnimationsSpeed = TimeSpan.Zero
                }
            ];

            AccuracyYAxes =
            [
                new Axis
                {
                    MinLimit = 0,
                    MaxLimit = 100,
                    MinStep = 25,
                    SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#CC3E659F")),
                    LabelsPaint = new SolidColorPaint(SKColors.White),
                    TextSize = 12,
                    Labeler = value => value == 0 ? string.Empty : value.ToString("F0")
                }
            ];
        }

        private async void LoadCalendarData(int? month = null, int? year = null)
        {
            var today = DateTime.Today;
            var targetMonth = month ?? today.Month;
            var targetYear = year ?? today.Year;

            SelectedMonth = targetMonth;
            SelectedYear = targetYear;
            _selectedYearForMonth = targetYear;
            OnPropertyChanged(nameof(SelectedMonthYearText));

            var firstDayOfMonth = new DateTime(targetYear, targetMonth, 1);
            var daysInMonth = DateTime.DaysInMonth(targetYear, targetMonth);

            var firstDayOfWeek = (int)firstDayOfMonth.DayOfWeek;

            var startColumn = firstDayOfWeek == 0 ? 6 : firstDayOfWeek - 1;

            Dictionary<int, DailyStudyRecord> monthlyRecords;
            try
            {
                monthlyRecords = await _statisticService.GetMonthlyStudyRecordsAsync(targetYear, targetMonth);
            }
            catch
            {
                monthlyRecords = [];
            }

            for (var i = 0; i < 42; i++)
            {
                CalendarDays[i].DayNumber = string.Empty;
                CalendarDays[i].BackgroundColor = "#354862";
                CalendarDays[i].TextColor = "#9CA3AF";
                CalendarDays[i].ToolTip = null;
            }

            for (var day = 1; day <= daysInMonth; day++)
            {
                var index = startColumn + day - 1;
                CalendarDays[index].DayNumber = day.ToString();

                if (monthlyRecords.TryGetValue(day, out var record))
                {
                    var goalsCompleted = 0;

                    if (record.TotalStudyDuration.TotalMinutes >= record.GoalStudyMinutes)
                    {
                        goalsCompleted++;
                    }

                    if (record.ProficientWordsCount >= record.GoalProficientWords)
                    {
                        goalsCompleted++;
                    }

                    if (record.NonProficientWordsCount >= record.GoalNonProficientWords)
                    {
                        goalsCompleted++;
                    }

                    var total = record.CorrectCount + record.WrongCount;
                    var accuracy = total > 0 ? (double)record.CorrectCount / total * 100 : 0;

                    CalendarDays[index].BackgroundColor = goalsCompleted switch
                    {
                        3 when accuracy >= 80 => "#FF5900",
                        3 => "#D918E906",
                        2 => "#D917B409",
                        1 => "#661BBE0D",
                        _ => "#261BBE0D"
                    };
                    CalendarDays[index].TextColor = "#FFFFFF";

                    var dateText = new DateTime(targetYear, targetMonth, day).ToString("d/M/yyyy");

                    var studyHours = (int)record.TotalStudyDuration.TotalHours;
                    var studyMinutes = record.TotalStudyDuration.Minutes;
                    var studyTimeText = studyHours > 0
                        ? (studyMinutes > 0 ? $"{studyHours} giờ {studyMinutes} phút" : $"{studyHours} giờ")
                        : $"{studyMinutes} phút";

                    var goalHours = record.GoalStudyMinutes / 60;
                    var goalMinutes = record.GoalStudyMinutes % 60;
                    var goalTimeText = goalHours > 0
                        ? (goalMinutes > 0 ? $"{goalHours} giờ {goalMinutes} phút" : $"{goalHours} giờ")
                        : $"{goalMinutes} phút";

                    var accuracyText = accuracy % 1 == 0 ? $"{accuracy:F0}%" : $"{accuracy:F1}%";
                    var totalWords = record.ProficientWordsCount + record.NonProficientWordsCount;

                    CalendarDays[index].ToolTip = $"Ngày: {dateText}\n" +
                                                   $"Tổng số từ đã làm: {totalWords}\n" +
                                                   $"Tổng số lần làm: {total}\n" +
                                                   $"Số lần đúng: {record.CorrectCount}\n" +
                                                   $"Số lần sai: {record.WrongCount}\n" +
                                                   $"Mục tiêu học: {record.NonProficientWordsCount} / {record.GoalNonProficientWords} từ\n" +
                                                   $"Kiểm tra thành thạo: {record.ProficientWordsCount} / {record.GoalProficientWords} từ\n" +
                                                   $"Thời gian học: {studyTimeText} / {goalTimeText}\n" +
                                                   $"Độ chính xác: {accuracyText}";
                }
            }
        }

        [RelayCommand]
        private void OpenMonthYearPicker()
        {
            MonthYearPickerViewModel = new MonthYearPickerView();
        }

        [RelayCommand]
        private void CloseMonthYearPicker()
        {
            MonthYearPickerViewModel = null;
        }

        [RelayCommand]
        private void PreviousYear()
        {
            SelectedYear--;
            OnPropertyChanged(nameof(HighlightMonth));
        }

        [RelayCommand]
        private void NextYear()
        {
            SelectedYear++;
            OnPropertyChanged(nameof(HighlightMonth));
        }

        [RelayCommand]
        private void SelectMonth(object parameter)
        {
            if (parameter is string monthStr && int.TryParse(monthStr, out var month))
            {
                MonthYearPickerViewModel = null;
                LoadCalendarData(month, SelectedYear);
            }
        }

        public void OnNavigatedFrom()
        {
            MonthYearPickerViewModel = null;
        }
    }
}
