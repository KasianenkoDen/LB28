using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

public class MainForm : Form
{
    private ComboBox cmbDrives;
    private Button btnUp;
    private TextBox txtDirFilter;
    private TextBox txtFileFilter;
    private ListBox lstDirs;
    private ListBox lstFiles;
    private TextBox txtProperties;
    private PictureBox picPreview;
    private RichTextBox rtbTextPreview;
    private Button btnApplyFilter;

    private Label lblDrives;
    private Label lblDirFilter;
    private Label lblFileFilter;
    private Label lblDirs;
    private Label lblFiles;

    private string currentPath = "";

    public MainForm()
    {
        this.Text = "Файловий менеджер";
        this.Size = new Size(950, 650);

        lblDrives = new Label();
        lblDrives.Text = "Виберіть диск:";
        lblDrives.Location = new Point(10, 10);
        lblDrives.AutoSize = true;

        cmbDrives = new ComboBox();
        cmbDrives.Location = new Point(10, 30);
        cmbDrives.Width = 200;
        cmbDrives.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDrives.SelectedIndexChanged += CmbDrives_SelectedIndexChanged;

        btnUp = new Button();
        btnUp.Text = "Вгору (Назад)";
        btnUp.Location = new Point(220, 28);
        btnUp.Width = 100;
        btnUp.Click += BtnUp_Click;

        lblDirFilter = new Label();
        lblDirFilter.Text = "Фільтр папок:";
        lblDirFilter.Location = new Point(10, 60);
        lblDirFilter.AutoSize = true;

        txtDirFilter = new TextBox();
        txtDirFilter.Location = new Point(10, 80);
        txtDirFilter.Width = 200;
        txtDirFilter.Text = "*";

        lblFileFilter = new Label();
        lblFileFilter.Text = "Фільтр файлів:";
        lblFileFilter.Location = new Point(220, 60);
        lblFileFilter.AutoSize = true;

        txtFileFilter = new TextBox();
        txtFileFilter.Location = new Point(220, 80);
        txtFileFilter.Width = 200;
        txtFileFilter.Text = "*.*";

        btnApplyFilter = new Button();
        btnApplyFilter.Text = "Застосувати фільтри";
        btnApplyFilter.Location = new Point(430, 78);
        btnApplyFilter.Width = 150;
        btnApplyFilter.Click += BtnApplyFilter_Click;

        lblDirs = new Label();
        lblDirs.Text = "Каталоги (подвійний клік для переходу):";
        lblDirs.Location = new Point(10, 110);
        lblDirs.AutoSize = true;

        lstDirs = new ListBox();
        lstDirs.Location = new Point(10, 130);
        lstDirs.Size = new Size(200, 450);
        lstDirs.SelectedIndexChanged += LstDirs_SelectedIndexChanged;
        lstDirs.DoubleClick += LstDirs_DoubleClick;

        lblFiles = new Label();
        lblFiles.Text = "Файли:";
        lblFiles.Location = new Point(220, 110);
        lblFiles.AutoSize = true;

        lstFiles = new ListBox();
        lstFiles.Location = new Point(220, 130);
        lstFiles.Size = new Size(200, 450);
        lstFiles.SelectedIndexChanged += LstFiles_SelectedIndexChanged;

        txtProperties = new TextBox();
        txtProperties.Location = new Point(430, 130);
        txtProperties.Size = new Size(480, 150);
        txtProperties.Multiline = true;
        txtProperties.ReadOnly = true;
        txtProperties.ScrollBars = ScrollBars.Vertical;

        picPreview = new PictureBox();
        picPreview.Location = new Point(430, 290);
        picPreview.Size = new Size(230, 290);
        picPreview.SizeMode = PictureBoxSizeMode.Zoom;
        picPreview.BorderStyle = BorderStyle.FixedSingle;

        rtbTextPreview = new RichTextBox();
        rtbTextPreview.Location = new Point(670, 290);
        rtbTextPreview.Size = new Size(240, 290);
        rtbTextPreview.ReadOnly = true;

        this.Controls.Add(lblDrives);
        this.Controls.Add(cmbDrives);
        this.Controls.Add(btnUp);
        this.Controls.Add(lblDirFilter);
        this.Controls.Add(txtDirFilter);
        this.Controls.Add(lblFileFilter);
        this.Controls.Add(txtFileFilter);
        this.Controls.Add(btnApplyFilter);
        this.Controls.Add(lblDirs);
        this.Controls.Add(lstDirs);
        this.Controls.Add(lblFiles);
        this.Controls.Add(lstFiles);
        this.Controls.Add(txtProperties);
        this.Controls.Add(picPreview);
        this.Controls.Add(rtbTextPreview);

        LoadDrives();
    }

    private void LoadDrives()
    {
        DriveInfo[] drives = DriveInfo.GetDrives();

        if (drives != null)
        {
            foreach (DriveInfo d in drives)
            {
                if (d.IsReady)
                {
                    cmbDrives.Items.Add(d.Name);
                }
                else
                {

                }
            }
        }
        else
        {

        }
    }

    private void CmbDrives_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cmbDrives.SelectedItem != null)
        {
            currentPath = cmbDrives.SelectedItem.ToString();
            DriveInfo di = new DriveInfo(currentPath);

            if (di.IsReady)
            {
                txtProperties.Text = "Властивості диску:\r\n";
                txtProperties.Text += "Назва: " + di.Name + "\r\n";
                txtProperties.Text += "Мітка тому: " + di.VolumeLabel + "\r\n";
                txtProperties.Text += "Файлова система: " + di.DriveFormat + "\r\n";
                txtProperties.Text += "Тип диску: " + di.DriveType.ToString() + "\r\n";
                txtProperties.Text += "Загальний об'єм: " + (di.TotalSize / 1048576).ToString() + " MB\r\n";
                txtProperties.Text += "Вільний простір: " + (di.AvailableFreeSpace / 1048576).ToString() + " MB\r\n";

                LoadDirectoryContent();
            }
            else
            {
                MessageBox.Show("Диск не готовий.");
            }
        }
        else
        {

        }
    }

    private void LoadDirectoryContent()
    {
        if (currentPath.Length > 0)
        {
            if (Directory.Exists(currentPath))
            {
                lstDirs.Items.Clear();
                lstFiles.Items.Clear();

                string dFilter = txtDirFilter.Text;
                if (dFilter == "")
                {
                    dFilter = "*";
                }
                else
                {

                }

                string fFilter = txtFileFilter.Text;
                if (fFilter == "")
                {
                    fFilter = "*.*";
                }
                else
                {

                }

                try
                {
                    string[] dirs = Directory.GetDirectories(currentPath, dFilter);
                    if (dirs != null)
                    {
                        foreach (string d in dirs)
                        {
                            DirectoryInfo di = new DirectoryInfo(d);
                            lstDirs.Items.Add(di.Name);
                        }
                    }
                    else
                    {

                    }

                    string[] files = Directory.GetFiles(currentPath, fFilter);
                    if (files != null)
                    {
                        foreach (string f in files)
                        {
                            FileInfo fi = new FileInfo(f);
                            lstFiles.Items.Add(fi.Name);
                        }
                    }
                    else
                    {

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка доступу: " + ex.Message);
                }
            }
            else
            {

            }
        }
        else
        {

        }
    }

    private void LstDirs_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (lstDirs.SelectedItem != null)
        {
            string fullPath = Path.Combine(currentPath, lstDirs.SelectedItem.ToString());

            if (Directory.Exists(fullPath))
            {
                try
                {
                    DirectoryInfo di = new DirectoryInfo(fullPath);
                    txtProperties.Text = "Властивості каталогу:\r\n";
                    txtProperties.Text += "Назва: " + di.Name + "\r\n";
                    txtProperties.Text += "Повний шлях: " + di.FullName + "\r\n";
                    txtProperties.Text += "Створено: " + di.CreationTime.ToString() + "\r\n";
                    txtProperties.Text += "Остання зміна: " + di.LastWriteTime.ToString() + "\r\n";
                    txtProperties.Text += "Атрибути: " + di.Attributes.ToString() + "\r\n";
                }
                catch
                {
                    txtProperties.Text = "Немає доступу до властивостей.";
                }
            }
            else
            {

            }
        }
        else
        {

        }
    }

    private void LstDirs_DoubleClick(object sender, EventArgs e)
    {
        if (lstDirs.SelectedItem != null)
        {
            string newPath = Path.Combine(currentPath, lstDirs.SelectedItem.ToString());

            if (Directory.Exists(newPath))
            {
                currentPath = newPath;
                LoadDirectoryContent();
            }
            else
            {

            }
        }
        else
        {

        }
    }

    private void LstFiles_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (lstFiles.SelectedItem != null)
        {
            string fullPath = Path.Combine(currentPath, lstFiles.SelectedItem.ToString());

            if (File.Exists(fullPath))
            {
                try
                {
                    FileInfo fi = new FileInfo(fullPath);
                    txtProperties.Text = "Властивості файлу:\r\n";
                    txtProperties.Text += "Назва: " + fi.Name + "\r\n";
                    txtProperties.Text += "Розширення: " + fi.Extension + "\r\n";
                    txtProperties.Text += "Розмір: " + fi.Length.ToString() + " байт\r\n";
                    txtProperties.Text += "Створено: " + fi.CreationTime.ToString() + "\r\n";
                    txtProperties.Text += "Остання зміна: " + fi.LastWriteTime.ToString() + "\r\n";
                    txtProperties.Text += "Атрибути безпеки (загальні): " + fi.Attributes.ToString() + "\r\n";

                    ShowPreview(fullPath, fi.Extension.ToLower());
                }
                catch
                {
                    txtProperties.Text = "Немає доступу до файлу.";
                }
            }
            else
            {

            }
        }
        else
        {

        }
    }

    private void ShowPreview(string path, string ext)
    {
        if (ext == ".png" || ext == ".jpg" || ext == ".jpeg" || ext == ".bmp" || ext == ".gif")
        {
            try
            {
                if (picPreview.Image != null)
                {
                    picPreview.Image.Dispose();
                }
                else
                {

                }

                picPreview.Image = Image.FromFile(path);
                rtbTextPreview.Text = "Це графічний файл. Перегляд у вікні поруч.";
            }
            catch
            {
                picPreview.Image = null;
                rtbTextPreview.Text = "Помилка завантаження зображення.";
            }
        }
        else if (ext == ".txt" || ext == ".ini" || ext == ".log" || ext == ".cs" || ext == ".xml")
        {
            try
            {
                if (picPreview.Image != null)
                {
                    picPreview.Image.Dispose();
                    picPreview.Image = null;
                }
                else
                {

                }

                rtbTextPreview.Text = File.ReadAllText(path);
            }
            catch
            {
                rtbTextPreview.Text = "Помилка читання текстового файлу.";
            }
        }
        else
        {
            if (picPreview.Image != null)
            {
                picPreview.Image.Dispose();
                picPreview.Image = null;
            }
            else
            {

            }
            rtbTextPreview.Text = "Немає попереднього перегляду для файлу з розширенням " + ext;
        }
    }

    private void BtnUp_Click(object sender, EventArgs e)
    {
        if (currentPath.Length > 0)
        {
            try
            {
                DirectoryInfo parent = Directory.GetParent(currentPath);

                if (parent != null)
                {
                    currentPath = parent.FullName;
                    LoadDirectoryContent();
                }
                else
                {
                    MessageBox.Show("Ви вже в кореневому каталозі.");
                }
            }
            catch
            {

            }
        }
        else
        {

        }
    }

    private void BtnApplyFilter_Click(object sender, EventArgs e)
    {
        if (currentPath.Length > 0)
        {
            LoadDirectoryContent();
        }
        else
        {
            MessageBox.Show("Спочатку виберіть диск.");
        }
    }
}