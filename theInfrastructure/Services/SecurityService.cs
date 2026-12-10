using Microsoft.AspNetCore.Hosting;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace theInfrastructure
{
    public class SecurityService : ISecurityService, INotifyPropertyChanged, IDisposable
    {
        // Fields 
        readonly IWebHostEnvironment Environment;
        ISqlDatabaseService SqlService;
        public SystemConfiguration Configuration { get; set; } = null;
        public SMTPConfiguration Mail { get; set; } = null;

        public IDTO Principal { get; set; }

        // Properties 
        private IDTO _user = null;
        public IDTO User
        {
            get { return _user; }
            set { _user = value; OnPropertyChanged(); }
        }

        public List<IDTO> AllUser { get; set; } = new();
        

        // CTR 
        public SecurityService()
        {
            Init();

            this.PropertyChanged += AppService_PropertyChanged;
        }
        public SecurityService(IWebHostEnvironment env, ISqlDatabaseService sql)
        {
            Environment = env;
            SqlService = sql;

            Init();

            this.PropertyChanged += AppService_PropertyChanged;
        }

        private async void Init()
        {
            // System Config 
            if (Configuration == null)
            {
                Configuration = SystemConfiguration.Load();
            }

            // MailConfig 
            if (Mail == null)
            {
                Mail = SMTPConfiguration.Load();
            }

            // User 
            IQueryParameter qp = new QueryParameter();
            qp.MasterGUID = SqlService.MasterGUID;
            qp.ItemType = "User";
            IQueryResult result = await SqlService.GetItems(qp);

            AllUser.Clear();
            AllUser = result.Items;
        }
        public async Task SetUser(Guid GUID)
        {
            User = AllUser.FirstOrDefault(se => se.GUID == GUID);
            if (User == null)
                return;

            // Principal 
            IQueryResult result = await SqlService.GetRelatedItems(User, "Principal", AssociationTyp.NULL);
            if (result.Items.Count() == 1)
            {
                // Set Principal 
                Principal = result.Items[0];
            }

            // Permissions 
            await ClearPermission();

            await Task.CompletedTask;
        }
        public async Task RefreshUser()
        {
            Guid userGUID = User.GUID;

            Init();

            await SetUser(userGUID);
        }
        public async Task Logoff()
        {
            try
            {
                Principal = null;
                User = null;
                AllUser = new();
                Permissions = new();
            }
            catch (Exception ex)
            {

            }
        }

        // Permissions 
        public List<IDTO> Permissions { get; set; } = new(); // Berechtigungen des aktuellen Nutzers 
        private bool GeneralPermission { get; set; } = true;  // true == Zugriff erlaubt, false == kein Zugriff 
        public async Task<bool> HasAppPermission(IApp theApp)
        {
            // User // Kein Nutzer angemeldet 
            if (User == null) { return false; }

            if (this.Permissions.Count == 0)
            {
                // Permissions 
                Permissions = await User.GetRelatedItems(SqlService, "Permission", AssociationTyp.Children);
                if (Permissions.Count() == 0)
                {
                    return GeneralPermission;
                }
            }

            // Permission laden (ggf. zu ungenau)
            IDTO? perm = this.Permissions.Where(se => se["Typ"] == "App" && se["App"] == theApp.Name).FirstOrDefault();

            if (perm == null)
                return true;

            string AllowDeny = perm["AllowDeny"];
            if (AllowDeny == "true")
                return true;



            return false;
        }
        public async Task<bool> HasItemTypePermission(IItemType itemType, SecurityFunction seFunc)
        {
            // User // Kein Nutzer angemeldet 
            if (User == null)
            { return false; }

            if (this.Permissions.Count == 0)
            {
                // Permissions 
                Permissions = await User.GetRelatedItems(SqlService, "Permission", AssociationTyp.Children);
                if (Permissions.Count() == 0)
                {
                    return GeneralPermission;
                }
            }

            // Permission laden (ggf. zu ungenau)
            List<IDTO> perms = this.Permissions.Where(se => 
                        se["Typ"] == "ItemType" && 
                        se["ItemType"] == itemType.Name).ToList();

            if (perms.Count() == 0)
                return true;

            foreach (IDTO perm in perms.Where(se => se["Function"].ToSecureString() == seFunc.ToString()))
            {
                string AllowDeny = perm["AllowDeny"];
                if (AllowDeny == "false")
                    return false;
            }

            return true;
        }
        public async Task ClearPermission()
        {
            if (Permissions == null)
            {
                Permissions = new();
            }

            if(Permissions != null)
            {
                if (Permissions.Count() >= 1)
                { 
                    Permissions.Clear();
                }
            }
        }
        // Events 

        private void AppService_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "User")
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
    }
}