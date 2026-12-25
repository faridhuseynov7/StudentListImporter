using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace StudentListImporter
{
    public partial class Form1 : Form
    {
        private readonly List<string> _emails = new List<string>();
        private string _selectedFilePath = "students.json";

        public Form1()
        {
            InitializeComponent();
        }

        private Student Validate(StudentDto dto, int elementIndex)
        {
            if (dto == null)
                throw new ArgumentException("Element boşdur (null)");

            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new ArgumentException("Ad boşdur");

            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new ArgumentException("E-poçt boşdur");

            int age;
            if (!int.TryParse(dto.Age, out age))
                throw new InvalidAgeException(elementIndex, "Yaş ədəd deyil: " + dto.Age);

            if (age < 16 || age > 60)
                throw new InvalidAgeException(elementIndex, "Yaş 16–60 aralığında olmalıdır: " + age);

            string email = dto.Email.Trim();
            if (_emails.Contains(email))
                throw new DuplicateEmailException(elementIndex, email);

            _emails.Add(email);

            return new Student
            {
                Name = dto.Name.Trim(),
                Age = age,
                Email = email
            };
        }

        private void LogErrorToFile(string errorText)
        {
            using (StreamWriter writer = new StreamWriter("errors.log", true))
            {
                writer.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {errorText}");
            }
        }

        private void LoadStudentsFromFile(string filePath)
        {
            lblStatus.Text = "Yüklənir...";
            lstErrors.Items.Clear();
            _emails.Clear();
            dgvStudents.DataSource = null;

            var students = new List<Student>();

            try
            {
                string json = File.ReadAllText(filePath);
                List<StudentDto> items = JsonConvert.DeserializeObject<List<StudentDto>>(json);

                if (items == null)
                {
                    lblStatus.Text = "Hazırdır: Fayl boşdur (0 element)";
                    return;
                }

                for (int i = 0; i < items.Count; i++)
                {
                    int elementNumber = i + 1;
                    try
                    {
                        students.Add(Validate(items[i], elementNumber));
                    }
                    catch (InvalidAgeException ex)
                    {
                        string msg = "Element " + ex.ElementIndex + ": " + ex.Message;
                        lstErrors.Items.Add(msg);
                        LogErrorToFile(msg);
                    }
                    catch (DuplicateEmailException ex)
                    {
                        string msg = "Element " + ex.ElementIndex + ": " + ex.Message;
                        lstErrors.Items.Add(msg);
                        LogErrorToFile(msg);
                    }
                    catch (ArgumentException ex)
                    {
                        string msg = "Element " + elementNumber + ": " + ex.Message;
                        lstErrors.Items.Add(msg);
                        LogErrorToFile(msg);
                    }
                }

                dgvStudents.DataSource = students;

                if (dgvStudents.Columns["Name"] != null) dgvStudents.Columns["Name"].HeaderText = "Ad Soyad";
                if (dgvStudents.Columns["Age"] != null) dgvStudents.Columns["Age"].HeaderText = "Yaş";
                if (dgvStudents.Columns["Email"] != null) dgvStudents.Columns["Email"].HeaderText = "E-poçt";

                lblStatus.Text = "Hazırdır: " + students.Count + " düzgün, " + lstErrors.Items.Count + " xətalı element";
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show("students.json faylı tapılmadı.", "Xəta",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Xəta";
            }
            catch (JsonException ex)
            {
                MessageBox.Show("JSON faylı düzgün deyil: " + ex.Message, "Xəta",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Xəta";
            }
            finally
            {
                lblStatus.Text += " (əməliyyat bitdi)";
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            _selectedFilePath = "students.json";
            LoadStudentsFromFile(_selectedFilePath);
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                _selectedFilePath = openFileDialog1.FileName;
                LoadStudentsFromFile(_selectedFilePath);
            }
        }
    }
}
