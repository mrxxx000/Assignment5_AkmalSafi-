using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

#nullable disable

namespace Assignment5
{
    public partial class MainForm : Form
    {
        private ParticipantManager participantManager;

        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtStreet;
        private TextBox txtZip;
        private TextBox txtCity;
        private ComboBox cmbCountry;

        private ListBox lstParticipants;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;

        public MainForm()
        {
            InitializeComponent();
            participantManager = new ParticipantManager();
            cmbCountry.DataSource = Enum.GetValues(typeof(Countries));
            RefreshParticipantList();
        }

        private void InitializeComponent()
        {
            this.txtFirstName = new TextBox();
            this.txtLastName = new TextBox();
            this.txtStreet = new TextBox();
            this.txtZip = new TextBox();
            this.txtCity = new TextBox();
            this.cmbCountry = new ComboBox();
            this.lstParticipants = new ListBox();
            this.btnAdd = new Button();
            this.btnUpdate = new Button();
            this.btnDelete = new Button();
            this.btnClear = new Button();
            var grpParticipants = new GroupBox();
            var lblFirst = new Label();
            var lblLast = new Label();
            var lblStreet = new Label();
            var lblZip = new Label();
            var lblCity = new Label();
            var lblCountry = new Label();
            var lblList = new Label();
            this.SuspendLayout();

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(900, 450);
            this.Text = "Participant Manager";

            grpParticipants.Text = "Participants";
            grpParticipants.Location = new Point(12, 12);
            grpParticipants.Size = new Size(876, 426);

            lblFirst.Text = "First name:";
            lblFirst.Location = new Point(16, 35);
            lblFirst.AutoSize = true;
            txtFirstName.Location = new Point(100, 32);
            txtFirstName.Size = new Size(200, 23);

            lblLast.Text = "Last name:";
            lblLast.Location = new Point(16, 68);
            lblLast.AutoSize = true;
            txtLastName.Location = new Point(100, 65);
            txtLastName.Size = new Size(200, 23);

            lblStreet.Text = "Street:";
            lblStreet.Location = new Point(16, 101);
            lblStreet.AutoSize = true;
            txtStreet.Location = new Point(100, 98);
            txtStreet.Size = new Size(200, 23);

            lblZip.Text = "Zip:";
            lblZip.Location = new Point(16, 134);
            lblZip.AutoSize = true;
            txtZip.Location = new Point(100, 131);
            txtZip.Size = new Size(200, 23);

            lblCity.Text = "City:";
            lblCity.Location = new Point(16, 167);
            lblCity.AutoSize = true;
            txtCity.Location = new Point(100, 164);
            txtCity.Size = new Size(200, 23);

            lblCountry.Text = "Country:";
            lblCountry.Location = new Point(16, 200);
            lblCountry.AutoSize = true;
            cmbCountry.Location = new Point(100, 197);
            cmbCountry.Size = new Size(200, 23);
            cmbCountry.DropDownStyle = ComboBoxStyle.DropDownList;

            btnAdd.Text = "Add";
            btnAdd.Location = new Point(16, 240);
            btnAdd.Size = new Size(80, 27);
            btnAdd.Click += (_, _) => AddParticipant();

            btnUpdate.Text = "Update";
            btnUpdate.Location = new Point(102, 240);
            btnUpdate.Size = new Size(80, 27);
            btnUpdate.Click += (_, _) => UpdateParticipant();

            btnDelete.Text = "Delete";
            btnDelete.Location = new Point(188, 240);
            btnDelete.Size = new Size(80, 27);
            btnDelete.Click += (_, _) => DeleteParticipant();

            btnClear.Text = "Clear";
            btnClear.Location = new Point(274, 240);
            btnClear.Size = new Size(80, 27);
            btnClear.Click += (_, _) => ClearParticipantInputs();

            lblList.Text = "List:";
            lblList.Location = new Point(360, 35);
            lblList.AutoSize = true;

            lstParticipants.Location = new Point(360, 55);
            lstParticipants.Size = new Size(496, 330);
            lstParticipants.SelectedIndexChanged += (_, _) => PopulateSelectedParticipant();

            grpParticipants.Controls.AddRange(new Control[]
            {
                lblFirst, txtFirstName, lblLast, txtLastName, lblStreet, txtStreet,
                lblZip, txtZip, lblCity, txtCity, lblCountry, cmbCountry,
                btnAdd, btnUpdate, btnDelete, btnClear, lblList, lstParticipants
            });

            this.Controls.AddRange(new Control[] { grpParticipants });

            this.ResumeLayout(false);
        }

        private void AddParticipant()
        {
            var participant = BuildParticipantFromInputs();
            if (participant != null && participantManager.AddParticipant(participant))
            {
                RefreshParticipantList();
                ClearParticipantInputs();
            }
            else
            {
                MessageBox.Show("Please fill in first name, last name and city.", "Invalid data",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void UpdateParticipant()
        {
            int index = lstParticipants.SelectedIndex;
            var participant = BuildParticipantFromInputs();
            if (index < 0)
            {
                MessageBox.Show("Select a participant to update.", "No selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (participant != null && participantManager.ChangeParticipant(participant, index))
            {
                RefreshParticipantList();
            }
            else
            {
                MessageBox.Show("Could not update participant.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteParticipant()
        {
            int index = lstParticipants.SelectedIndex;
            if (index >= 0 && participantManager.DeleteParticipant(index))
            {
                RefreshParticipantList();
                ClearParticipantInputs();
            }
        }

        private void PopulateSelectedParticipant()
        {
            int index = lstParticipants.SelectedIndex;
            var participant = participantManager.GetParticipantAt(index);
            if (participant == null) return;

            txtFirstName.Text = participant.FirstName;
            txtLastName.Text = participant.LastName;
            txtStreet.Text = participant.Address.Street;
            txtZip.Text = participant.Address.ZipCode;
            txtCity.Text = participant.Address.City;
            cmbCountry.SelectedItem = participant.Address.Country;
        }

        private Participant BuildParticipantFromInputs()
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtCity.Text))
            {
                return null;
            }

            var address = new Address(
                txtStreet.Text,
                txtCity.Text,
                txtZip.Text,
                (Countries)(cmbCountry.SelectedItem ?? Countries.Sweden));

            return new Participant(txtFirstName.Text.Trim(), txtLastName.Text.Trim(), address);
        }

        private void RefreshParticipantList()
        {
            lstParticipants.Items.Clear();
            lstParticipants.Items.AddRange(participantManager.GetParticipantsInfo());
        }

        private void ClearParticipantInputs()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtStreet.Clear();
            txtZip.Clear();
            txtCity.Clear();
            cmbCountry.SelectedIndex = 0;
            lstParticipants.ClearSelected();
        }
    }
}
