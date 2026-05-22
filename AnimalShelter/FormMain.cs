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
using Newtonsoft.Json;

namespace AnimalShelter
{
    public partial class FormMain : Form
    {
        List<Animal> animals = new List<Animal>();
        List<AnimalType> animalTypes = new List<AnimalType>();
        public FormMain()
        {
            InitializeComponent();
        }

        void FillTable(List<Animal> animals)
        {
            dataGridViewAnimals.Rows.Clear();
            foreach (Animal animal in animals)
            {
                dataGridViewAnimals.Rows.Add(animal.ID,animal.Name,animal.Health);
            }
        }
        private void загрузитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            animals.Clear();
            animalTypes.Clear();
            string typeJson = File.ReadAllText("files/typeAnimals.json", Encoding.GetEncoding(1251));

            animalTypes = JsonConvert.DeserializeObject<List<AnimalType>>(typeJson)?? new List<AnimalType>();

            comboBoxType.Items.Clear();
            foreach (AnimalType type in animalTypes)
            {
                comboBoxType.Items.Add(type.Name);
            }

            string animalJson = File.ReadAllText("files/animal.json", Encoding.GetEncoding(1251));
            animals = JsonConvert.DeserializeObject<List<Animal>>(animalJson) ?? new List<Animal>();
            foreach(Animal animal in animals)
            {
                AnimalType animalType = animalTypes.FirstOrDefault(t => t.ID == animal.TypeID);
                animal.Type = animalType != null ? animalType.Name : "Неизвестный тип";
            }

            FillTable(animals);
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AboutProgram aboutProgram = new AboutProgram();
            aboutProgram.ShowDialog();
        }

        private void dataGridViewAnimals_SelectionChanged(object sender, EventArgs e)
        {
            if(dataGridViewAnimals.SelectedRows.Count==0) return;
            int selectedId = Convert.ToInt32(dataGridViewAnimals.SelectedRows[0].Cells[0].Value);
            Animal selected = animals.FirstOrDefault(a => a.ID == selectedId);
            comboBoxType.Text = selected.Type;
            textBoxName.Text = selected.Name;
            progressBarHealth.Value = selected.Health;
        }
    }
}
