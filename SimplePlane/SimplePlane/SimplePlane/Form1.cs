using System.Media;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace SimplePlane
{
    public partial class Form1 : Form
    {

        SoundPlayer soundLanding;
        SoundPlayer soundTurbulence;
        SoundPlayer soundBelt;
        SoundPlayer soundThanks;
        SoundPlayer soundBeep;
        SoundPlayer soundSwitch;

        public Form1()
        {
            InitializeComponent();

            soundLanding = new SoundPlayer("inishazirliklari.wav");
            soundTurbulence = new SoundPlayer("turbulans.wav");
            soundBelt = new SoundPlayer("kemerler.wav");
            soundThanks = new SoundPlayer("tesekkurler.wav");
            soundBeep = new SoundPlayer("beep.wav");
            soundSwitch = new SoundPlayer("isikacmakapamasesi.wav");

            soundLanding.Load();
            soundTurbulence.Load();
            soundBelt.Load();
            soundThanks.Load();
            soundBeep.Load();
            soundSwitch.Load();
        }

        bool turnOnOff = false;
        bool gas = false;
        bool rear = false;

        private void reset()
        {

            picturePlane.Left = (panel1.ClientSize.Width - picturePlane.Width) / 2;
            pictureLight.Left = (picturePlane.Width - pictureLight.Width) / 2;
            pictureLight.Top = picturePlane.Top - pictureLight.Height;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            reset();
        }

        private void buttonSwitch_Click(object sender, EventArgs e)
        {
            soundSwitch.Play();

            if (!turnOnOff)
            {
                pictureLight.Visible = true;
                turnOnOff = true;
            }
            else
            {
                timerPlane.Stop();
                pictureLight.Visible = false;
                turnOnOff = false;
            }
        }

        private void buttonGas_Click(object sender, EventArgs e)
        {
            gas = true;

            if(rear)
            {
                timerRear.Stop();
            }

            if (turnOnOff)
            {
                timerPlane.Start();
            }
        }

        private void timerPlane_Tick(object sender, EventArgs e)
        {
            if (pictureLight.Top < panel1.Top)
            {
                pictureLight.Top += 3;
                picturePlane.Top += 3;

                timerPlane.Stop();
            }
            pictureLight.Top -= 3;
            picturePlane.Top -= 3;
        }

        private void buttonBrake_Click(object sender, EventArgs e)
        {
            timerPlane.Stop();
            timerRear.Stop();
        }

        private void buttonLanding_Click(object sender, EventArgs e)
        {
            soundLanding.Play();
        }

        private void buttonTurbulence_Click(object sender, EventArgs e)
        {
            soundTurbulence.Play();
        }

        private void buttonBelt_Click(object sender, EventArgs e)
        {
            soundBelt.Play();
        }

        private void buttonThanks_Click(object sender, EventArgs e)
        {
            soundThanks.Play();
        }

        private void buttonBeep_Click(object sender, EventArgs e)
        {
            soundBeep.Play();
        }

        private void buttonRear_Click(object sender, EventArgs e)
        {
            if (gas)
            {
                timerPlane.Stop();
            }

            if (turnOnOff)
            {
                timerRear.Start();
            }
        }

        private void timerRear_Tick(object sender, EventArgs e)
        {
            if (picturePlane.Bottom > panel1.Bottom)
            {
                pictureLight.Top -= 3;
                picturePlane.Top -= 3;

                timerRear.Stop();
            }
            pictureLight.Top += 3;
            picturePlane.Top += 3;

        }
    }
}
