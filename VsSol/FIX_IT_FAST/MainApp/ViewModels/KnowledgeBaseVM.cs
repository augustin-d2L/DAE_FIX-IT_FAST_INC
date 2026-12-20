using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Services;
using MainApp.Services.Interfaces;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    public class KnowledgeBaseVM : BaseVM, INavigable
    {
        private readonly IKnowledgeBaseService _service;
        private readonly UserSession _session;

        public ObservableCollection<KnowledgeArticle> Articles { get; }
            = new();

        public ObservableCollection<KnowledgeCategory> Categories { get; }
            = new();

        public ObservableCollection<KnowledgeCategory> FilterCategories { get; }
            = new();

        #region Properties

        private string _searchText = string.Empty;

        public string SearchText
        {
            get => _searchText;
            set => SetProperty(ref _searchText, value);
        }

        private KnowledgeCategory? _filterCategory;

        public KnowledgeCategory? FilterCategory
        {
            get => _filterCategory;
            set => SetProperty(ref _filterCategory, value);
        }

        private KnowledgeArticle? _selectedArticle;

        public KnowledgeArticle? SelectedArticle
        {
            get => _selectedArticle;
            set
            {
                if (SetProperty(ref _selectedArticle, value))
                {
                    NotifyPermissions();
                }
            }
        }

        private KnowledgeCategory? _selectedCategory;

        public KnowledgeCategory? SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                SetProperty(ref _selectedCategory, value);
                RefreshCommands();
            }
        }

        private string _title = string.Empty;

        public string Title
        {
            get => _title;
            set
            {
                SetProperty(ref _title, value);
                RefreshCommands();
            }
        }

        private string _problem = string.Empty;

        public string Problem
        {
            get => _problem;
            set
            {
                SetProperty(ref _problem, value);
                RefreshCommands();
            }
        }

        private string _solution = string.Empty;

        public string Solution
        {
            get => _solution;
            set
            {
                SetProperty(ref _solution, value);
                RefreshCommands();
            }
        }

        private string _keywords = string.Empty;

        public string Keywords
        {
            get => _keywords;
            set
            {
                SetProperty(ref _keywords, value);
                RefreshCommands();
            }
        }

        private int? _sourceTicketId;

        public int? SourceTicketId
        {
            get => _sourceTicketId;
            private set => SetProperty(ref _sourceTicketId, value);
        }

        private string _ticketIdInput = string.Empty;

        public string TicketIdInput
        {
            get => _ticketIdInput;
            set
            {
                SetProperty(ref _ticketIdInput, value);
                RefreshCommands();
            }
        }

        private int _editingId;

        private bool _isEditing;

        public bool IsEditing
        {
            get => _isEditing;
            private set
            {
                if (SetProperty(ref _isEditing, value))
                {
                    OnPropertyChanged(nameof(IsViewing));
                    OnPropertyChanged(nameof(FormTitle));
                    NotifyPermissions();
                }
            }
        }

        public bool IsViewing => !IsEditing;

        public string FormTitle => _editingId == 0
            ? T("Str.KB.NewArticle")
            : T("Str.KB.EditArticle");

        private bool _isBusy;

        public bool IsBusy
        {
            get => _isBusy;
            private set
            {
                if (SetProperty(ref _isBusy, value))
                {
                    OnPropertyChanged(nameof(IsNotBusy));
                    NotifyPermissions();
                }
            }
        }

        public bool IsNotBusy => !IsBusy;

        private string _message = string.Empty;

        public string Message
        {
            get => _message.StartsWith("Str.KB.")
                ? T(_message)
                : _message;

            private set => SetProperty(ref _message, value);
        }

        public bool CanView =>
            _session.HasPermission(Permission.VIEW_KNOWLEDGE_BASE);

        public bool CanCreate =>
            CanView &&
            (_session.HasPermission(Permission.CREATE_KNOWLEDGE_ARTICLE) ||
             _session.HasPermission(Permission.MANAGE_KNOWLEDGE_BASE));

        public bool CanManageSelected =>
            CanView &&
            SelectedArticle != null &&
            (_session.HasPermission(Permission.MANAGE_KNOWLEDGE_BASE) ||
             (CanCreate &&
              SelectedArticle.CreatedById == _session.UserId));

        private bool IsFormValid =>
            !string.IsNullOrWhiteSpace(Title) &&
            Title.Trim().Length <= 200 &&
            !string.IsNullOrWhiteSpace(Problem) &&
            Problem.Trim().Length <= 2000 &&
            !string.IsNullOrWhiteSpace(Solution) &&
            Solution.Trim().Length <= 5000 &&
            Keywords.Trim().Length <= 500 &&
            SelectedCategory != null;

        #endregion

        #region Commands

        public ICommand SearchCommand { get; }
        public ICommand NewCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand ImportCommand { get; }
        public ICommand BackCommand { get; }

        #endregion

        public KnowledgeBaseVM(
            INavigationService navigation,
            ITranslateService translateService,
            IKnowledgeBaseService service,
            UserSession session)
            : base(navigation, translateService)
        {
            _service = service;
            _session = session;

            SearchCommand = new RelaisCommande(
                () => _ = ExecuteAsync(LoadArticlesAsync),
                () => !IsBusy && !IsEditing && CanView);

            NewCommand = new RelaisCommande(
                StartNewArticle,
                () => !IsBusy && !IsEditing && CanCreate);

            EditCommand = new RelaisCommande(
                StartEditArticle,
                () => !IsBusy && !IsEditing && CanManageSelected);

            SaveCommand = new RelaisCommande(
                () => _ = ExecuteAsync(SaveAsync),
                () => !IsBusy && IsEditing && IsFormValid &&
                    (_editingId == 0 ? CanCreate : CanManageSelected));

            DeleteCommand = new RelaisCommande(
                () => _ = ExecuteAsync(DeleteAsync),
                () => !IsBusy && !IsEditing && CanManageSelected);

            CancelCommand = new RelaisCommande(
                CancelEdit,
                () => !IsBusy && IsEditing);

            ImportCommand = new RelaisCommande(
                () => _ = ExecuteAsync(ImportAsync),
                () => !IsBusy && IsEditing &&
                    _editingId == 0 && CanCreate &&
                    int.TryParse(TicketIdInput, out int id) &&
                    id > 0);

            BackCommand = new RelaisCommande(
                () => _navigation.NavigateTo(_session.HomePage),
                () => !IsBusy && !IsEditing);

            
        }

        #region Methods
        public void OnNavigatedTo(object? parameter)
        {
            _ = ExecuteAsync(() => InitializePageAsync(parameter));
        }

        private async Task InitializePageAsync(object? parameter)
        {
            await InitializeAsync();

            if (parameter is int ticketId &&
                ticketId > 0 &&
                CanCreate)
            {
                StartNewArticle();

                TicketIdInput = ticketId.ToString();

                await ImportAsync();
            }
        }
        private void RefreshCommands()
        {
            (SearchCommand as RelaisCommande)?.RaiseCanExecuteChanged();
            (NewCommand as RelaisCommande)?.RaiseCanExecuteChanged();
            (EditCommand as RelaisCommande)?.RaiseCanExecuteChanged();
            (SaveCommand as RelaisCommande)?.RaiseCanExecuteChanged();
            (DeleteCommand as RelaisCommande)?.RaiseCanExecuteChanged();
            (CancelCommand as RelaisCommande)?.RaiseCanExecuteChanged();
            (ImportCommand as RelaisCommande)?.RaiseCanExecuteChanged();
            (BackCommand as RelaisCommande)?.RaiseCanExecuteChanged();
        }

        private void NotifyPermissions()
        {
            OnPropertyChanged(nameof(CanView));
            OnPropertyChanged(nameof(CanCreate));
            OnPropertyChanged(nameof(CanManageSelected));
            RefreshCommands();
        }

        private async Task ExecuteAsync(Func<Task> action)
        {
            if (IsBusy)
                return;

            IsBusy = true;
            Message = string.Empty;

            try
            {
                await action();
            }
            catch (UnauthorizedAccessException)
            {
                Message = "Str.KB.AccessDenied";
            }
            catch (InvalidOperationException ex)
            {
                Message = ex.Message;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                Message = "Str.KB.Error";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task InitializeAsync()
        {
            if (!CanView)
            {
                Message = "Str.KB.AccessDenied";
                return;
            }

            var categories = await _service.GetCategoriesAsync();

            Categories.Clear();
            FilterCategories.Clear();

            var all = new KnowledgeCategory
            {
                Id = 0,
                Name = T("Str.KB.AllCategories")
            };

            FilterCategories.Add(all);

            foreach (var category in categories)
            {
                Categories.Add(category);
                FilterCategories.Add(category);
            }

            FilterCategory = all;

            await LoadArticlesAsync();
        }

        private async Task LoadArticlesAsync()
        {
            int? categoryId = FilterCategory?.Id > 0
                ? FilterCategory.Id
                : null;

            var articles = await _service.SearchAsync(
                SearchText, categoryId);

            SelectedArticle = null;
            Articles.Clear();

            foreach (var article in articles)
            {
                Articles.Add(article);
            }

            SelectedArticle = Articles.FirstOrDefault();
        }

        private void StartNewArticle()
        {
            _editingId = 0;
            Title = string.Empty;
            Problem = string.Empty;
            Solution = string.Empty;
            Keywords = string.Empty;
            TicketIdInput = string.Empty;
            SourceTicketId = null;
            SelectedCategory = null;
            Message = string.Empty;

            IsEditing = true;
        }

        private void StartEditArticle()
        {
            if (!CanManageSelected || SelectedArticle == null)
                return;

            _editingId = SelectedArticle.Id;

            Title = SelectedArticle.Title;
            Problem = SelectedArticle.Problem;
            Solution = SelectedArticle.Solution;
            Keywords = SelectedArticle.Keywords;
            SourceTicketId = SelectedArticle.SourceTicketId;

            SelectedCategory = Categories.FirstOrDefault(
                c => c.Id == SelectedArticle.CategoryId);

            TicketIdInput = string.Empty;
            Message = string.Empty;

            IsEditing = true;
        }

        private void CancelEdit()
        {
            IsEditing = false;
            _editingId = 0;
            Message = string.Empty;
        }

        private async Task SaveAsync()
        {
            if (!IsEditing || !IsFormValid)
                return;

            bool creating = _editingId == 0;

            var article = new KnowledgeArticle
            {
                Id = _editingId,
                Title = Title,
                Problem = Problem,
                Solution = Solution,
                Keywords = Keywords,
                CategoryId = SelectedCategory!.Id,
                SourceTicketId = SourceTicketId
            };

            int savedId = article.Id;

            if (creating)
            {
                savedId = await _service.CreateAsync(article);
            }
            else
            {
                await _service.UpdateAsync(article);
            }

            IsEditing = false;
            _editingId = 0;

            SearchText = string.Empty;
            FilterCategory = FilterCategories.FirstOrDefault();

            await LoadArticlesAsync();

            SelectedArticle = Articles.FirstOrDefault(
                a => a.Id == savedId);

            Message = creating
                ? "Str.KB.Created"
                : "Str.KB.Updated";
        }

        private async Task DeleteAsync()
        {
            if (!CanManageSelected || SelectedArticle == null)
                return;

            var article = SelectedArticle;

            var result = MessageBox.Show(
                string.Format(
                    T("Str.KB.DeleteConfirmation"),
                    article.Title),
                T("Str.KB.DeleteTitle"),
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning,
                MessageBoxResult.No);

            if (result != MessageBoxResult.Yes)
                return;

            await _service.DeleteAsync(article.Id);
            await LoadArticlesAsync();

            Message = "Str.KB.Deleted";
        }

        private async Task ImportAsync()
        {
            if (!IsEditing || _editingId != 0 || !CanCreate)
                return;

            if (!int.TryParse(TicketIdInput, out int ticketId)
                || ticketId <= 0)
                return;

            if (!string.IsNullOrWhiteSpace(Title) ||
                !string.IsNullOrWhiteSpace(Problem) ||
                !string.IsNullOrWhiteSpace(Solution))
            {
                var confirmation = MessageBox.Show(
                    T("Str.KB.ImportConfirmation"),
                    T("Str.KB.Import"),
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning,
                    MessageBoxResult.No);

                if (confirmation != MessageBoxResult.Yes)
                    return;
            }

            var article = await _service.PrepareFromTicketAsync(ticketId);

            Title = article.Title;
            Problem = article.Problem;
            Solution = article.Solution;
            SourceTicketId = article.SourceTicketId;

            Message = "Str.KB.Imported";
        }

        protected override void OnLanguageChanged()
        {
            OnPropertyChanged(nameof(Message));
            OnPropertyChanged(nameof(FormTitle));

            var all = FilterCategories.FirstOrDefault(c => c.Id == 0);

            if (all != null)
            {
                bool wasSelected = FilterCategory?.Id == 0;

                var translated = new KnowledgeCategory
                {
                    Id = 0,
                    Name = T("Str.KB.AllCategories")
                };

                FilterCategories[0] = translated;

                if (wasSelected)
                    FilterCategory = translated;
            }
        }

        #endregion
    }
}
