using Microsoft.AspNetCore.Hosting;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace theInfrastructure
{
    public class AppService : IAppService, INotifyPropertyChanged, IDisposable
    {
        // Fields 
        IWebHostEnvironment Environment;
        ISqlDatabaseService SqlService;

        public LayoutConfiguration Configuration { get; set; } = null;
        public KIConfiguration KIConfiguration { get; set; } = null;

        // Properties 
        private IApp _app = null;
        public IApp App
        {
            get { return _app; }
            set { _app = value; OnPropertyChanged(); }
        }
        public List<IApp> AllApps { get; set; } = new();
        public List<IDTO> AllPages { get; set; } = new();
        public List<IDTO> AllProcess { get; set; } = new();
        public List<IDTO> AllBoards { get; set; } = new();
        private IItemType _it = null;
        public IItemType ItemType
        {
            get { return _it; }
            set { _it = value; OnPropertyChanged(); }
        }

        private IDTO _page = null;
        public IDTO Page
        {
            get { return _page; }
            set { _page = value; OnPropertyChanged(); }
        }

        private IDTO _process = null;
        public IDTO Process
        {
            get { return _process; }
            set { _process = value; OnPropertyChanged(); }
        }

        private IDTO _board = null;
        public IDTO Board
        {
            get { return _board; }
            set { _board = value; OnPropertyChanged(); }
        }

        private IDTO _item = null;
        public IDTO Item
        {
            get { return _item; }
            set { _item = value; OnPropertyChanged(); }
        }

        private IDTO _timeframe = null;
        public IDTO TimeFrame
        {
            get { return _timeframe; }
            set { _timeframe = value; OnPropertyChanged(); }
        }

        // CTR 
        public AppService()
        {
            Init();

            this.PropertyChanged += AppService_PropertyChanged;
        }
        public AppService(IWebHostEnvironment env, ISqlDatabaseService sql)
        {
            Environment = env;
            SqlService = sql;

            Init();

            this.PropertyChanged += AppService_PropertyChanged;
        }

        public async void Init()
        {
            if (Configuration == null)
            {
                Configuration = LayoutConfiguration.Load();
            }
            if (KIConfiguration == null)
            {
                KIConfiguration = KIConfiguration.Load();
            }

            //Factory builder = new Factory(SqlService);

            AllApps.Clear();

            // Default Apps 
            AllApps.Add(new App_Farm());
            AllApps.Add(new App_System());
            AllApps.Add(new App_Search());
            AllApps.Add(new App_Security());
            AllApps.Add(new App_RUNer());

            // PreDefined Apps 
            AllApps.Add(new App_BusinessMODELer());
            AllApps.Add(new App_STRATEGYzer());
            AllApps.Add(new App_BusinessDEVELOPer());

            // Tactic 
            AllApps.Add(new App_OKR());
            AllApps.Add(new App_RISKler());
            AllApps.Add(new App_BUDGETer());

            // Operation 
            AllApps.Add(new App_PRODUCT());
            AllApps.Add(new App_MARKETING());
            AllApps.Add(new App_CRM());
            
            // Support 
            AllApps.Add(new App_WORKER());
            AllApps.Add(new App_TESTer());
            AllApps.Add(new App_SUPPORTer());
            
            // CROSS 
            AllApps.Add(new App_PEOPLE());
            
            AllApps.Add(new App_DOCster());
            AllApps.Add(new App_WIKI());

            // Personal 
            AllApps.Add(new App_BOOKster());


            // Individuall Apps 
            IQueryParameter qp = new QueryParameter();
            qp.MasterGUID = SqlService.MasterGUID;

            // Apps 
            qp.ItemType = "App";
            IQueryResult result = await SqlService.GetItems(qp);
            List<IDTO> apps = result.Items;
            foreach (IDTO app in apps)
            {
                IApp template = new App_Template(app, SqlService);
                AllApps.Add(template);
            }

            // Pages 
            qp.ItemType = "Page";
            result = await SqlService.GetItems(qp);
            AllPages = result.Items;

            // CMS Boards 
            qp.ItemType = "Board";
            result = await SqlService.GetItems(qp);
            AllBoards = result.Items;

            // App-Boards 
            foreach (IApp _app in AllApps)
            {
                foreach (var _b in _app.GetBoards().Result)
                {
                    AllBoards.Add(_b);
                }
            }

            // Process 
            foreach (IApp _app in AllApps)
            {
                foreach (var _p in _app.GetProcesses().Result)
                {
                    AllProcess.Add(_p);
                }
            }
        }
        public async void Clean(bool all = false)
        {
            if (all == true)
            {
                App = null;
            }

            this.ItemType = null;
            this.Page = null;
            this.Board = null;
            this.Process = null;
        }
        public async Task SetApp(IApp? _app)
        {
            if (_app == null)
            {
                App = null;
            }
            else
            {
                App = AllApps.FirstOrDefault(se => se.Name == _app.Name);
            }

            // Clean 
            this.Item = null;
            this.ItemType = null;
            this.Page = null;
            this.Board = null;
            this.Process = null;
            await Task.CompletedTask;
        }
        public async Task SetItemType(IItemType it)
        {
            this.Page = null;
            this.Board = null;
            this.Process = null;

            // ItemType 
            this.ItemType = it;

            await AppByItemType(it);
        }
        public async Task SetPage(IDTO page)
        {
            this.ItemType = null;
            this.Board = null;
            this.Process = null;

            // Page 
            this.Page = page;

            await AppByPage(page);
        }
        public async Task SetProcess(IDTO process)
        {
            this.ItemType = null;
            this.Board = null;
            this.Page = null;

            // Process 
            this.Process = process;

            await AppByProcess(process);
        }
        public async Task SetBoard(IDTO board)
        {
            this.Page = null;
            this.ItemType = null;
            this.Process = null;

            // Board 
            this.Board = board;
            await AppByBoard(board);
        }
        public async Task SetPage(Guid GUID)
        {
            this.Process = null;
            this.ItemType = null;
            this.Board = null;

            this.Page = AllPages.Find(se => se.GUID == GUID);

            await Task.CompletedTask;
        }
        public async Task<IApp?> AppByPage(IDTO? page)
        {
            if (page == null || AllApps == null || !AllApps.Any())
                return null;

            // 1.) App by ItemType 
            foreach (IApp _app in AllApps)
            {
                List<IDTO> _pages = await _app.GetPages();
                foreach (IDTO _page in _pages)
                {
                    if (page.GUID == _page.GUID)
                    {
                        //App = _app;
                        return _app;
                    }
                }
            }

            return null;
        }
        public async Task<IApp?> AppByProcess(IDTO? process)
        {
            if (process == null || AllApps == null || !AllApps.Any())
                return null;

            // 1.) App by ItemType 
            foreach (IApp _app in AllApps)
            {
                List<IDTO> _process = await _app.GetProcesses();
                foreach (IDTO _p in _process)
                {
                    if (process.GUID == _p.GUID)
                    {
                        //App = _app;
                        return _app;
                    }
                }
            }

            return null;
        }
        public async Task<IApp?> AppByBoard(IDTO? board)
        {
            if (board == null || AllApps == null || !AllApps.Any())
                return null;

            // 1.) App by ItemType 
            foreach (IApp _app in AllApps)
            {
                List<IDTO> _boards = await _app.GetBoards();
                foreach (IDTO _board in _boards)
                {
                    if (board.GUID == _board.GUID)
                    {
                        //App = _app;
                        return _app;
                    }
                }
            }

            return null;
        }
        public async Task<IApp?> AppByItemType(IItemType? it)
        {
            if (it == null || AllApps == null || !AllApps.Any())
                return null;

            // 1.) App by ItemType 
            foreach (IApp _app in AllApps)
            {
                List<IItemType> _its = await _app.GetItemTypes(AssociationTyp.Children);

                IItemType _it = _its.Find(se => se.Name == it.Name);
                if (_it != null)
                {
                    if (App == null || App.Name != _app.Name)
                    {
                        //App = _app;
                    }
                    return _app;
                }

            }

            return null;
        }
        public async Task<IApp?> AppByItemType(string it)
        {
            if (it == null || AllApps == null || !AllApps.Any())
                return null;

            // 1.) App by ItemType 
            foreach (IApp _app in AllApps)
            {
                List<IItemType> _its = await _app.GetItemTypes(AssociationTyp.Children);

                IItemType _it = _its.Find(se => se.Name == it);
                if (_it != null)
                {
                    if (App == null || App.Name != _app.Name)
                    {
                        //App = _app;
                    }
                    return _app;
                }

            }

            return null;
        }
        public async Task<IApp?> AppByName(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return null;
            }

            IApp _app = AllApps.Find(se => se.Name == name || se.Title == name);
            return _app;
        }
        // Property Changed 
        private void AppService_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "App")
            {

            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            try
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
            }
            catch (Exception ex)
            {
                Debug.WriteLine("FAIL: Property Changed: " + ex.Message);
            }
        }

        // Dispose
        public void Dispose()
        {
            try
            {
                this.PropertyChanged -= AppService_PropertyChanged;
                GC.Collect();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("FAIL: Property Changed: " + ex.Message);
            }

        }


        // Factory 
        // App 
        public async Task<IApp?> BuildApp(string name)
        {
            string className = $"App_{name}";

            Type? type = Assembly.GetExecutingAssembly()
                                .GetTypes()
                                .FirstOrDefault(t => t.Name == className &&
                                                     typeof(IApp).IsAssignableFrom(t));

            if (type == null)
            {
                IQueryParameter qp = new QueryParameter();
                qp.ItemType = "App";
                qp.MasterGUID = SqlService.MasterGUID;
                IQueryResult result = await SqlService.GetItems(qp);

                IDTO dto = result.Items.FirstOrDefault(se => se.Title == name);
                if (dto != null)
                {
                    IApp template = new App_Template(dto, SqlService);
                    return template;
                }
            }

            if (type == null)
            {
                return null;
            }

            return (IApp)Activator.CreateInstance(type)!;
        }

        // ItemType 
        public async Task<IItemType?> BuildItemType(string name)
        {
            string className = $"ItemType_{name}";

            // Direct 
            Type? type = Assembly.GetExecutingAssembly()
                                .GetTypes()
                                .FirstOrDefault(t => t.Name == className &&
                                                     typeof(IItemType).IsAssignableFrom(t));

            // Template by Database 
            if (type == null)
            {
                IQueryParameter qp = new QueryParameter();
                qp.ItemType = "ItemType";
                qp.MasterGUID = SqlService.MasterGUID;
                IQueryResult result = await SqlService.GetItems(qp);

                IDTO? dto = result.Items.FirstOrDefault(se => se.Title == name);
                if (dto != null)
                {
                    IItemType template = new ItemType_Template(dto, SqlService);
                    return template;
                }
            }

            // Search in Predefined 
            if (type == null)
            {
                foreach (IApp app in AllApps.Where(se => se.Typ == AppTyp.Predefined))
                {
                    List<IItemType> itemTypes = await app.GetItemTypes();
                    IItemType? itemType = itemTypes.Find(se => se.Name == name || se.Title == name);
                    if (itemType != null)
                    {
                        return itemType;
                    }
                }
            }

            // return 
            if (type == null)
            {
                return new ItemType_Pseudo_Fail(name);
            }

            return (IItemType)Activator.CreateInstance(type)!;
        }


        // Fields 
        public IField BuildField(FieldTyp fieldTyp, string column = "", string title = "")
        {
            if (string.IsNullOrEmpty(column))
            {
                column = fieldTyp.ToString();
            }
            if (string.IsNullOrEmpty(title))
            {
                title = fieldTyp.ToString();
            }
            return new Field
            {
                Title = title,
                Typ = fieldTyp,
                Column = column,
                CSS = "col"
            };
        }
        public IField BuildField(string fieldTyp)
        {
            if (Enum.TryParse<FieldTyp>(fieldTyp, out var field))
            {
                return new Field
                {
                    Title = fieldTyp,
                    Typ = field,
                    Column = fieldTyp,
                    CSS = "col"
                };
            }

            return null;
        }




    }
}