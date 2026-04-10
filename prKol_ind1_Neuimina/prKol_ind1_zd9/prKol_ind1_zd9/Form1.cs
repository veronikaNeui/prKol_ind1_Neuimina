using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace prKol_ind1_zd9
{
    public partial class Form1 : Form
    {
        private Queue<Student> successfulStudents;
        private Queue<Student> unsuccessfulStudents;
        private List<Student> allStudents;
        public Form1()
        {
            InitializeComponent();
            successfulStudents = new Queue<Student>();
            unsuccessfulStudents = new Queue<Student>();
            allStudents = new List<Student>();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnLoadFile_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                LoadStudentsFromFile(openFileDialog1.FileName);
            }
        }
        private void LoadStudentsFromFile(string fileName)
        {
            try
            {
                allStudents.Clear();
                lstStudents.Items.Clear();
                lblStatus.Text = "Загрузка файла...";

                string[] lines = File.ReadAllLines(fileName);

                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    string[] parts = line.Split('|');

                    if (parts.Length == 7)
                    {
                        Student student = new Student
                        {
                            LastName = parts[0],
                            FirstName = parts[1],
                            Patronymic = parts[2],
                            Group = parts[3],
                            Grade1 = int.Parse(parts[4]),
                            Grade2 = int.Parse(parts[5]),
                            Grade3 = int.Parse(parts[6])
                        };

                        allStudents.Add(student);
                        lstStudents.Items.Add(student.ToString());
                    }
                }

                lblStatus.Text = $"Загружено студентов: {allStudents.Count}";
                btnProcess.Enabled = allStudents.Count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке файла: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Ошибка загрузки";
            }
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            ProcessStudents();
        }
        private void ProcessStudents()
        {
            //Очищаем очереди
            successfulStudents.Clear();
            unsuccessfulStudents.Clear();

            foreach (Student student in allStudents)
            {
                if (student.IsSessionPassed())
                {
                    successfulStudents.Enqueue(student);
                }
                else
                {
                    unsuccessfulStudents.Enqueue(student);
                }
            }

            lstStudents.Items.Clear();

            lstStudents.Items.Add("Успевающие студенты");
            foreach (Student student in successfulStudents)
            {
                lstStudents.Items.Add(student.ToString());
            }

            lstStudents.Items.Add("");
            lstStudents.Items.Add("Неуспевающие студенты");
            foreach (Student student in unsuccessfulStudents)
            {
                lstStudents.Items.Add(student.ToString());
            }

            lblStatus.Text = $"Обработано: успевающих - {successfulStudents.Count}, неуспевающих - {unsuccessfulStudents.Count}";
            btnSaveResult.Enabled = true;
        }

        private void btnSaveResult_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                SaveResultToFile(saveFileDialog1.FileName);
            }
        }
        private void SaveResultToFile(string fileName)
        {
            try
            {
                List<string> lines = new List<string>();

                lines.Add("Успевающие студенты");
                foreach (Student student in successfulStudents)
                {
                    lines.Add(student.ToString());
                }

                lines.Add("");
                lines.Add("Неуспевающие студенты");
                foreach (Student student in unsuccessfulStudents)
                {
                    lines.Add(student.ToString());
                }

                File.WriteAllLines(fileName, lines);
                MessageBox.Show("Результат успешно сохранён!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lblStatus.Text = $"Результат сохранён в файл: {fileName}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
