using Bingoly.Assets;
using Bingoly.Services.Interfaces;
using Bingoly.Views.Practice;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Timers;
using System.Windows;
using Timer = System.Timers.Timer;

namespace Bingoly.ViewModels
{
    public partial class PracticeWindowViewModel : ObservableObject
    {
        private readonly IShowDialogService _showDialogService;
        private readonly IPracticeService _practiceService;
        private readonly IVoiceService _voiceService;
        private readonly IStatisticService _statisticService;
        private readonly EstablishViewModel _establishViewModel;

        public PracticeWindowViewModel(IShowDialogService showDialogService, IPracticeService practiceService, IVoiceService voiceService, IStatisticService statisticService, EstablishViewModel establishViewModel)
        {
            _showDialogService = showDialogService;
            _practiceService = practiceService;
            _voiceService = voiceService;
            _statisticService = statisticService;
            _establishViewModel = establishViewModel;
        }

        public string? ModeImage { get; set; }
        public string? Mode { get; set; }
        public string? TypeImage { get; set; }
        public string? Type { get; set; }
        [ObservableProperty]
        private int totalQuestions;
        public int SelectedSlider { get; set; }
        public int SelectedCategoryId { get; set; }
        public int UniqueWordsCount { get; set; }

        [ObservableProperty]
        private int currentQuestionIndex;
        [ObservableProperty]
        private int correctAnswers;
        [ObservableProperty]
        private int incorrectAnswers;
        [ObservableProperty]
        private int accuracy;

        [ObservableProperty]
        private string? elapsedTime;

        private Timer? timer;
        private int elapsedSeconds;

        private Timer? inactivityTimer; 
        private const int INACTIVITY_TIMEOUT_SECONDS = 180; 

        public object? CurrentViewPractice { get; set; }

        public void StartTimer()
        {
            StopTimer();
            elapsedSeconds = 0;
            ElapsedTime = "00:00";

            timer = new Timer(1000);
            timer.Elapsed += Timer_Elapsed;
            timer.Start();
        }

        private void Timer_Elapsed(object? sender, ElapsedEventArgs e)
        {
            elapsedSeconds++;

            var minutes = elapsedSeconds / 60;
            var seconds = elapsedSeconds % 60;

            Application.Current.Dispatcher.Invoke(() =>
            {
                ElapsedTime = $"{minutes:D2}:{seconds:D2}";
            });
        }

        public void StopTimer()
        {
            timer?.Stop();
            timer?.Dispose();
            timer = null;
        }

        public void PauseTimer()
        {
            timer?.Stop();
        }

        public void ResumeTimer()
        {
            timer?.Start();
        }

        public void StartInactivityTimer()
        {
            StopInactivityTimer();
            inactivityTimer = new Timer(INACTIVITY_TIMEOUT_SECONDS * 1000);
            inactivityTimer.Elapsed += InactivityTimer_Elapsed;
            inactivityTimer.AutoReset = false;
            inactivityTimer.Start();
        }

        public void ResetInactivityTimer()
        {
            inactivityTimer?.Stop();
            inactivityTimer?.Start();
        }

        public void StopInactivityTimer()
        {
            if (inactivityTimer != null)
            {
                inactivityTimer.Elapsed -= InactivityTimer_Elapsed;
                inactivityTimer.Stop();
                inactivityTimer.Dispose();
                inactivityTimer = null;
            }
        }

        private void InactivityTimer_Elapsed(object? sender, ElapsedEventArgs e)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                StopInactivityTimer();
                PauseTimer();
                DialogConfirm = new DialogConfirmView5();
            });
        }

        [ObservableProperty]
        private DialogConfirm2ViewModel? dialogConfirmViewModel;

        [ObservableProperty]
        private object? dialogConfirm;

        [RelayCommand]
        private void ClosePracticeWindow()
        {
            if (DialogConfirmViewModel != null || DialogConfirm != null)
            {
                return;
            }

            DialogConfirmViewModel = _showDialogService.ShowDialogConfirm2(confirmed =>
            {
                DialogConfirmViewModel = null;
                if (confirmed)
                {
                    StopTimer();
                    StopInactivityTimer();
                    Application.Current.Windows.OfType<PracticeWindow>().FirstOrDefault()!.Close();
                }
            });
        }

        //=========================================================
        public List<WordDTO>? WordsinSession { get; set; } = new();

        public List<WordDTO> WrongWords { get; set; } = new();

        [ObservableProperty]
        private string? currentVietnameseWord;

        [ObservableProperty]
        private string? currentEnglishWord;

        [ObservableProperty]
        private string? currentPronunciation;

        [ObservableProperty]
        private string? userAnswer;

        [ObservableProperty]
        private bool showContinueButton;

        [ObservableProperty]
        private bool shakeTextBox;

        [ObservableProperty]
        private bool isCorrect;

        [ObservableProperty]
        private bool isTextBoxEnabled = true;

        [ObservableProperty]
        private string? currentNote;

        [ObservableProperty]
        private int hintsRemaining;

        [ObservableProperty]
        private string? questionCompletionTime;

        private DateTime? questionStartTime;

        private double CalculatedScoreChange;

        [ObservableProperty]
        private string? scoreChangeDisplay;

        [ObservableProperty]
        private int progressMaximum;

        [ObservableProperty]
        private bool isReviewingWrongWords;

        [ObservableProperty]
        private string? choice1;

        [ObservableProperty]
        private string? choice2;

        [ObservableProperty]
        private string? choice3;

        [ObservableProperty]
        private string? choice4;

        [ObservableProperty]
        private bool showResult;

        [ObservableProperty]
        private bool isChoice1Correct;

        [ObservableProperty]
        private bool isChoice2Correct;

        [ObservableProperty]
        private bool isChoice3Correct;

        [ObservableProperty]
        private bool isChoice4Correct;

        [ObservableProperty]
        private bool isChoice1Selected;

        [ObservableProperty]
        private bool isChoice2Selected;

        [ObservableProperty]
        private bool isChoice3Selected;

        [ObservableProperty]
        private bool isChoice4Selected;

        [ObservableProperty]
        private bool showPronunciation = true;

        private double CalculateScoreChange(double proficient, int correctTracking, bool isCorrect, double completionTimeSeconds, string mode)
        {
            if (proficient == 100 && !IsReviewingWrongWords)
            {
                return isCorrect ? 0 : -20;
            }

            var baseScore = (mode == "Yêu thích" || mode == "Thể loại" || mode == "Từ mới" || mode == "Từ sai")
                ? (proficient < 80 ? 1.0 : 0.5)
                : (proficient < 80 ? 2.0 : 1.0);

            var multiplier = (mode == "Yêu thích" || mode == "Thể loại" || mode == "Từ mới" || mode == "Từ sai")
                ? (proficient < 80
                    ? correctTracking switch
                    {
                        >= 1 and <= 2 => 1.0,
                        >= 3 and <= 4 => 1.1,
                        >= 5 and <= 7 => 1.25,
                        >= 8 and <= 10 => 1.4,
                        > 10 => 1.5,
                        _ => 1.0
                    }
                    : correctTracking switch
                    {
                        >= 1 and <= 2 => 1.0,
                        >= 3 and <= 4 => 1.05,
                        >= 5 and <= 7 => 1.1,
                        >= 8 and <= 10 => 1.15,
                        > 10 => 1.2,
                        _ => 1.0
                    })
                : (proficient < 80
                    ? correctTracking switch
                    {
                        >= 1 and <= 2 => 1.0,
                        >= 3 and <= 4 => 1.2,
                        >= 5 and <= 7 => 1.5,
                        >= 8 and <= 10 => 1.8,
                        > 10 => 2.0,
                        _ => 1.0
                    }
                    : correctTracking switch
                    {
                        >= 1 and <= 2 => 1.0,
                        >= 3 and <= 4 => 1.1,
                        >= 5 and <= 7 => 1.2,
                        >= 8 and <= 10 => 1.3,
                        > 10 => 1.4,
                        _ => 1.0
                    });

            var timeBonus = (mode == "Yêu thích" || mode == "Thể loại" || mode == "Từ mới" || mode == "Từ sai")
                ? (proficient < 80
                    ? completionTimeSeconds switch
                    {
                        < 2 => 1.0,
                        >= 2 and < 5 => 0.5,
                        >= 5 and <= 10 => 0.0,
                        > 10 => -0.5,
                        _ => 0.0
                    }
                    : completionTimeSeconds switch
                    {
                        < 2 => 0.5,
                        >= 2 and < 5 => 0.25,
                        >= 5 and <= 10 => 0.0,
                        > 10 => -0.25,
                        _ => 0.0
                    })
                : (proficient < 80
                    ? completionTimeSeconds switch
                    {
                        < 2 => 2.0,
                        >= 2 and < 5 => 1.0,
                        >= 5 and <= 10 => 0.0,
                        > 10 => -1.0,
                        _ => 0.0
                    }
                    : completionTimeSeconds switch
                    {
                        < 2 => 1.0,
                        >= 2 and < 5 => 0.5,
                        >= 5 and <= 10 => 0.0,
                        > 10 => -0.5,
                        _ => 0.0
                    });

            var totalScore = (baseScore + timeBonus) * multiplier;

            return isCorrect ? totalScore : -totalScore * (proficient < 80 ? 2.0 : 2.5);
        }

        public void ShuffleWords()
        {
            for (int i = WordsinSession!.Count - 1; i > 0; i--)
            {
                int j = Random.Shared.Next(i + 1);
                (WordsinSession[i], WordsinSession[j]) = (WordsinSession[j], WordsinSession[i]);
            }
        }

        public void ShuffleWrongWords()
        {
            for (int i = WrongWords.Count - 1; i > 0; i--)
            {
                int j = Random.Shared.Next(i + 1);
                (WrongWords[i], WrongWords[j]) = (WrongWords[j], WrongWords[i]);
            }
        }

        private async Task GenerateChoices()
        {
            var wrongChoices = WordsinSession!
                .Where(w => w.VietnameseWord != CurrentVietnameseWord)
                .Select(w => w.VietnameseWord)
                .Distinct()
                .OrderBy(_ => Random.Shared.Next())
                .Take(3)
                .ToList();

            // If not enough wrong choices, get additional from database
            if (wrongChoices.Count < 3)
            {
                var additionalWords = await _practiceService.GetRandomVietnameseWordsAsync(3 - wrongChoices.Count, CurrentVietnameseWord!);
                wrongChoices.AddRange(additionalWords);
            }

            var allChoices = new List<string?> { CurrentVietnameseWord };
            allChoices.AddRange(wrongChoices);

            for (int i = allChoices.Count - 1; i > 0; i--)
            {
                int j = Random.Shared.Next(i + 1);
                (allChoices[i], allChoices[j]) = (allChoices[j], allChoices[i]);
            }

            Choice1 = allChoices[0];
            Choice2 = allChoices[1];
            Choice3 = allChoices[2];
            Choice4 = allChoices[3];
        }

        [RelayCommand]
        private void ShowHint()
        {
            if (HintsRemaining <= 0)
            {
                return;
            }

            int correctLength = 0;

            for (int i = 0; i < Math.Min(UserAnswer!.Length, CurrentEnglishWord!.Length); i++)
            {
                if (char.ToLowerInvariant(UserAnswer[i]) == char.ToLowerInvariant(CurrentEnglishWord[i]))
                {
                    correctLength = i + 1;
                }
                else
                {
                    break;
                }
            }

            if (correctLength < CurrentEnglishWord.Length)
            {
                UserAnswer = CurrentEnglishWord.Substring(0, correctLength + 1);
            }

            HintsRemaining--;
        }

        [RelayCommand]
        private async Task SelectChoice(string selectedAnswer)
        {
            if (ShowContinueButton) return;

            ResetInactivityTimer();
            ShowResult = true;
            IsChoice1Selected = selectedAnswer == Choice1;
            IsChoice2Selected = selectedAnswer == Choice2;
            IsChoice3Selected = selectedAnswer == Choice3;
            IsChoice4Selected = selectedAnswer == Choice4;

            var completionTime = DateTime.Now - questionStartTime!.Value;
            var currentWord = WordsinSession![CurrentQuestionIndex];
            IsCorrect = selectedAnswer == CurrentVietnameseWord;

            CalculatedScoreChange = CalculateScoreChange(currentWord.Proficient, currentWord.CorrectTracking, IsCorrect, completionTime.TotalSeconds, Mode!);

            if (IsCorrect)
            {
                CorrectAnswers++;
                if (_establishViewModel.IsSoundEnabled)
                {
                    _voiceService.PlayCorrectSoundOnly();
                }
            }
            else
            {
                IncorrectAnswers++;
                ProgressMaximum++;
                WrongWords.Add(currentWord);
                if (_establishViewModel.IsSoundEnabled)
                {
                    _voiceService.PlayWrongSound();
                }
            }

            // Update only unanswered instances of this word in session
            // Don't update already answered words (especially in WrongWords) to keep difficulty
            for (int i = CurrentQuestionIndex; i < WordsinSession!.Count; i++)
            {
                if (WordsinSession[i].VocabularyId == currentWord.VocabularyId)
                {
                    WordsinSession[i].CorrectTracking = IsCorrect ? WordsinSession[i].CorrectTracking + 1 : 0;
                    WordsinSession[i].Proficient = Math.Max(0, Math.Min(100, WordsinSession[i].Proficient + CalculatedScoreChange));
                }
            }

            var totalAnswered = CorrectAnswers + IncorrectAnswers;
            Accuracy = totalAnswered > 0 ? (int)Math.Round((double)CorrectAnswers / totalAnswered * 100) : 100;

            await _practiceService.UpdateVocabularyStatsAsync(currentWord.VocabularyId, IsCorrect, Mode!, CalculatedScoreChange);

            CurrentQuestionIndex++;
            ShowContinueButton = true;
        }

        [RelayCommand]
        private async Task Check()
        {
            if (string.IsNullOrWhiteSpace(UserAnswer))
            {
                ShakeTextBox = true;
                await Task.Delay(600);
                ShakeTextBox = false;
                return;
            }

            ResetInactivityTimer();
            // Calculate question completion time
            var completionTime = DateTime.Now - questionStartTime!.Value;
            QuestionCompletionTime = $"{completionTime.TotalSeconds:F1}s";

            var currentWord = WordsinSession![CurrentQuestionIndex];
            IsCorrect = string.Equals(UserAnswer.Trim(), CurrentEnglishWord, StringComparison.OrdinalIgnoreCase);

            CalculatedScoreChange = CalculateScoreChange(currentWord.Proficient, currentWord.CorrectTracking, IsCorrect, completionTime.TotalSeconds, Mode!);

            if (currentWord.Proficient == 100 && !IsReviewingWrongWords)
            {
                ScoreChangeDisplay = IsCorrect ? "Perfect" : $"{CalculatedScoreChange}%";
            }
            else
            {
                ScoreChangeDisplay = $"{CalculatedScoreChange:+0.#;-0.#}%";
            }

            if (IsCorrect)
            {
                CorrectAnswers++;
                if (_establishViewModel.IsSoundEnabled)
                {
                    if (Type == "Listen")
                    {
                        _voiceService.PlayCorrectSoundOnly();
                    }
                    else
                    {
                        _voiceService.PlayCorrectSound(CurrentEnglishWord!);
                    }
                }
            }
            else
            {
                IncorrectAnswers++;
                ProgressMaximum++;
                WrongWords.Add(currentWord);
                if (_establishViewModel.IsSoundEnabled)
                {
                    _voiceService.PlayWrongSound();
                }
            }

            // Update only unanswered instances of this word in session
            // Don't update already answered words (especially in WrongWords) to keep difficulty
            for (int i = CurrentQuestionIndex; i < WordsinSession!.Count; i++)
            {
                if (WordsinSession[i].VocabularyId == currentWord.VocabularyId)
                {
                    WordsinSession[i].CorrectTracking = IsCorrect ? WordsinSession[i].CorrectTracking + 1 : 0;
                    WordsinSession[i].Proficient = Math.Max(0, Math.Min(100, WordsinSession[i].Proficient + CalculatedScoreChange));
                }
            }

            var totalAnswered = CorrectAnswers + IncorrectAnswers;
            Accuracy = totalAnswered > 0 ? (int)Math.Round((double)CorrectAnswers / totalAnswered * 100) : 100;

            await _practiceService.UpdateVocabularyStatsAsync(currentWord.VocabularyId, IsCorrect, Mode!, CalculatedScoreChange);

            CurrentQuestionIndex++;
            ShowContinueButton = true;
            IsTextBoxEnabled = false;
        }

        [RelayCommand]
        private async Task Continue()
        {
            _voiceService.CancelAllSounds();

            if (DialogConfirmViewModel != null || DialogConfirm != null)
            {
                return;
            }

            if (CurrentQuestionIndex == WordsinSession!.Count)
            {
                if (WrongWords.Count > 0)
                {
                    IsReviewingWrongWords = true;
                    ShuffleWrongWords();
                    WordsinSession!.AddRange(WrongWords);
                    WrongWords.Clear();
                }
                else
                {
                    StopTimer();
                    StopInactivityTimer();
                    UniqueWordsCount = WordsinSession!.Select(w => w.EnglishWord).Distinct().Count();
                    DialogConfirm = new DialogConfirmView3();
                    return;
                }
            }
            ShowContinueButton = false;
            ResetInactivityTimer();
            CurrentVietnameseWord = WordsinSession[CurrentQuestionIndex].VietnameseWord;
            CurrentEnglishWord = WordsinSession[CurrentQuestionIndex].EnglishWord;
            CurrentPronunciation = WordsinSession[CurrentQuestionIndex].Pronunciation;
            questionStartTime = DateTime.Now;

            if (Type == "Choice")
            {
                ShowResult = false;
                IsChoice1Selected = false;
                IsChoice2Selected = false;
                IsChoice3Selected = false;
                IsChoice4Selected = false;
                await GenerateChoices();
                IsChoice1Correct = Choice1 == CurrentVietnameseWord;
                IsChoice2Correct = Choice2 == CurrentVietnameseWord;
                IsChoice3Correct = Choice3 == CurrentVietnameseWord;
                IsChoice4Correct = Choice4 == CurrentVietnameseWord;
                _voiceService.SpeakText(CurrentEnglishWord);
            }
            else
            {
                CurrentNote = WordsinSession[CurrentQuestionIndex].Note;
                IsTextBoxEnabled = true;
                UserAnswer = string.Empty;
                QuestionCompletionTime = null;
                HintsRemaining = CurrentEnglishWord.Length / 2;
                if (Type == "Listen")
                {
                    _voiceService.SpeakText(CurrentEnglishWord);
                }
            }
        }
      
        [RelayCommand]
        private void ContinueFromInactivity()
        {
            DialogConfirm = null;
            ResumeTimer();
            StartInactivityTimer();
        }

        [RelayCommand]
        private void ExitFromInactivity()
        {
            DialogConfirm = null;
            StopTimer();
            StopInactivityTimer();
            Application.Current.Windows.OfType<PracticeWindow>().FirstOrDefault()?.Close();
        }

        private async Task UpdateDailyStudyRecordAsync()
        {
            var sessionDuration = TimeSpan.FromSeconds(elapsedSeconds);

            await _statisticService.UpdateDailyStudyRecordAsync(CorrectAnswers, IncorrectAnswers, sessionDuration);
        }

        [RelayCommand]
        private async Task CloseConfirm3()
        {
            await UpdateDailyStudyRecordAsync();
            StopTimer();
            StopInactivityTimer();
            DialogConfirm = null;
            Application.Current.Windows.OfType<PracticeWindow>().FirstOrDefault()?.Close();
        }

        [RelayCommand]
        private async Task Confirm()
        {
            await UpdateDailyStudyRecordAsync();
            DialogConfirm = null;

            switch (Mode)
            {
                case "Toàn bộ":
                    await LoadWordsForAllMode();
                    break;
                case "Yêu thích":
                    await LoadWordsForFavoriteMode();
                    break;
                case "Thể loại":
                    await LoadWordsForCategoryMode();
                    break;
                case "Thành thạo":
                    await LoadWordsForProficientMode();
                    break;
                case "Từ mới":
                    await LoadWordsForNewMode();
                    break;
                case "Từ sai":
                    await LoadWordsForWrongMode();
                    break;
            }

            if (WordsinSession!.Count == 0)
            {
                StopTimer();
                Application.Current.Windows.OfType<PracticeWindow>().FirstOrDefault()?.Close();
                return;
            }

            await NewPracticeSession();
        }

        public async Task LoadWordsForAllMode()
        {
            WordsinSession!.Clear();

            int quantity20 = SelectedSlider / 5; // 20% của total
            int quantity10 = SelectedSlider / 10; // 10% của total

            // Case1: từ mới thêm hôm qua (20%)
            var case1 = await _practiceService.Case1(quantity20);
            WordsinSession!.AddRange(case1);

            // Case2: từ đã luyện hôm qua (20%)
            var case2 = await _practiceService.Case2(quantity20);
            WordsinSession!.AddRange(case2);

            // Case3: từ yếu nhất (20%)
            var case3 = await _practiceService.Case3(quantity20);
            WordsinSession!.AddRange(case3);

            // Case4: từ thành thạo (10%)
            var case4 = await _practiceService.Case4(quantity10);
            WordsinSession!.AddRange(case4);

            // Case6: backbone - bù đủ để có tổng SelectedSlider từ
            var remainingQuantity = SelectedSlider - WordsinSession!.Count;
            var case6 = await _practiceService.Case6(remainingQuantity);
            WordsinSession!.AddRange(case6);
        }

        public async Task LoadWordsForProficientMode()
        {
            WordsinSession!.Clear();
            var proficientWords = await _practiceService.GetProficientWordsAsync(SelectedSlider);
            WordsinSession!.AddRange(proficientWords);
        }

        public async Task LoadWordsForFavoriteMode()
        {
            WordsinSession!.Clear();
            var favoriteWords = await _practiceService.GetFavoriteWordsAsync();
            WordsinSession!.AddRange(favoriteWords);
        }

        public async Task LoadWordsForNewMode()
        {
            WordsinSession!.Clear();
            var newWords = await _practiceService.GetNewWordsAsync();
            WordsinSession!.AddRange(newWords);
        }

        public async Task LoadWordsForCategoryMode()
        {
            WordsinSession!.Clear();
            var categoryWords = await _practiceService.GetCategoryWordsAsync(SelectedCategoryId);
            WordsinSession!.AddRange(categoryWords);
        }

        public async Task LoadWordsForWrongMode()
        {
            WordsinSession!.Clear();
            var wrongWords = await _practiceService.GetWrongWordsAsync(SelectedSlider);
            WordsinSession!.AddRange(wrongWords);
        }

        public async Task NewPracticeSession()
        {
            _voiceService.SetVolume(_establishViewModel.VoiceVolume);
            _voiceService.SetRate(_establishViewModel.VoiceRate);

            ShuffleWords();
            TotalQuestions = WordsinSession!.Count;
            ProgressMaximum = TotalQuestions;
            IsReviewingWrongWords = false;
            WrongWords.Clear();
            CurrentQuestionIndex = 0;
            CorrectAnswers = 0;
            IncorrectAnswers = 0;
            Accuracy = 100;
            ShowContinueButton = false;
            StartTimer();
            StartInactivityTimer();
            CurrentVietnameseWord = WordsinSession[0].VietnameseWord;
            CurrentEnglishWord = WordsinSession[0].EnglishWord;
            CurrentPronunciation = WordsinSession[0].Pronunciation;
            questionStartTime = DateTime.Now;

            if (Type == "Choice")
            {
                ShowResult = false;
                IsChoice1Selected = false;
                IsChoice2Selected = false;
                IsChoice3Selected = false;
                IsChoice4Selected = false;
                await GenerateChoices();
                IsChoice1Correct = Choice1 == CurrentVietnameseWord;
                IsChoice2Correct = Choice2 == CurrentVietnameseWord;
                IsChoice3Correct = Choice3 == CurrentVietnameseWord;
                IsChoice4Correct = Choice4 == CurrentVietnameseWord;
                _voiceService.SpeakText(CurrentEnglishWord);
            }
            else
            {
                CurrentNote = WordsinSession[0].Note;
                UserAnswer = string.Empty;
                IsTextBoxEnabled = true;
                QuestionCompletionTime = null;
                HintsRemaining = CurrentEnglishWord.Length / 2;
                if (Type == "Listen")
                {
                    _voiceService.SpeakText(CurrentEnglishWord);
                }
            }
        }

        [RelayCommand]
        private void Sound()
        {
            if (Type == "Listen" || (Type == "Text" && ShowContinueButton) || Type == "Choice")
            {
                _voiceService.SpeakText(CurrentEnglishWord!);
            }
        }
    }
}
