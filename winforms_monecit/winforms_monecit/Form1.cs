using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace winforms_monecit
{
    public partial class Form1 : Form
    {
        List<string> _student = new List<string>()
        {
            "Mark",
            "Jhon",
            "Janine",
            "Bob",
            "Charlie",
            "Anne",
            "Alice"
        };

        public Form1()
        {
            InitializeComponent();
        }
        void ReaddingItems(List<string> list)
        {
            lstboxName.Items.Clear();
            lstboxName.Items.AddRange(list.ToArray());
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchName = txtboxSearch.Text;
            if (_student.Contains(searchName.ToLower(), StringComparer.OrdinalIgnoreCase))
            {
                lblResult.Text = "Student found: " + searchName;
            }
            else
            {
                lblResult.Text = "Student not found: " + searchName;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lstboxName.Items.AddRange(_student.ToArray());
        }

        private void btnSortAZ_Click(object sender, EventArgs e)
        {
            _student.Sort();
            lstboxName.Items.Clear();
            lstboxName.Items.AddRange(_student.ToArray());
        }

        private void btnSearchZA_Click(object sender, EventArgs e)
        {
            _student.Sort();
            _student.Reverse();
            ReaddingItems(_student);
        }

        private void cmboxFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            List<string> filteredName = new List<string>();
            string selected = cmboxFilter.SelectedItem.ToString();

            for (int i = 0; i < _student.Count; i++)
            {
                if (selected == "Starts with A")
                {
                    if (_student[i].StartsWith("A"))
                    {
                        filteredName.Add(_student[i]);
                    }
                }
                else if (selected == "More than 4 letters")
                {
                    if (_student[i].Length > 4)
                    {
                        filteredName.Add(_student[i]);
                    }
                }
                else if (selected == "Contains letter e")
                {
                    if (_student[i].ToLower().Contains("e"))
                    {
                        filteredName.Add(_student[i]);
                    }
                }
            }

            ReaddingItems(filteredName);
        }
    }
}
