using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MMS;

namespace WindowsFormsApp1
{
    public partial class MMS : Form
    {
        private ImageManager manager = new ImageManager();
        public MMS()
        {
            InitializeComponent();
        }

        private void loadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.png;*.jpg;*.jpeg;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    Bitmap bmp = new Bitmap(ofd.FileName);
                    manager.SetImage(bmp);
                    mainPicture.SizeMode = PictureBoxSizeMode.AutoSize;
                    Panel.AutoSizeMode= AutoSizeMode.GrowAndShrink;
                    Panel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                    mainPicture.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                    mainPicture.SizeMode = PictureBoxSizeMode.Zoom;
                    mainPicture.Image = manager.CurrentImage;
                   
                }
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!manager.HasImage) return;

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "PNG Image|*.png|JPEG Image|*.jpg|Bitmap Image|*.bmp";
                sfd.Title = "Save Image As";
                sfd.DefaultExt = "png";
                sfd.RestoreDirectory = true;

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    // Odredi format prema ekstenziji
                    var ext = System.IO.Path.GetExtension(sfd.FileName).ToLower();
                    System.Drawing.Imaging.ImageFormat format;

                    switch (ext)
                    {
                        case ".jpg":
                        case ".jpeg":
                            format = System.Drawing.Imaging.ImageFormat.Jpeg;
                            break;
                        case ".bmp":
                            format = System.Drawing.Imaging.ImageFormat.Bmp;
                            break;
                        case ".png":
                        default:
                            format = System.Drawing.Imaging.ImageFormat.Png;
                            break;
                    }

                    manager.CurrentImage.Save(sfd.FileName, format);
                    MessageBox.Show("Image saved successfully!", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void pixelateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            manager.ApplyFilter(b => Filters.Pixelate(b, 10));
            mainPicture.Image = manager.CurrentImage;

        }

        private void undoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            manager.Undo();
            mainPicture.Image = manager.CurrentImage;

        }

        private void redoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            manager.Redo();
            mainPicture.Image = manager.CurrentImage;
        }

        private void kuwaharaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            KuwaharaInput dlg = new KuwaharaInput();

            
            if (DialogResult.OK == dlg.ShowDialog())
            {

                manager.ApplyFilter(b => Filters.Kuwahara(b, dlg.KuwaharaWindowSize));
                mainPicture.Image = manager.CurrentImage;
            }
            

        }

        private void sharpenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            manager.ApplyFilter(b => Filters.Sharpen(b));
            mainPicture.Image = manager.CurrentImage;
        }

        private void contrastToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ContrastInput dlg = new ContrastInput();

            dlg.ContrastFactor = 1.5;
            if (DialogResult.OK == dlg.ShowDialog())
            {

                manager.ApplyFilter(b => Filters.Contrast(b, dlg.ContrastFactor));
                mainPicture.Image = manager.CurrentImage;
            }
                
        }

        private void saveToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (!manager.HasImage) return;

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "Custom Image Files .ceka|*.ceka";
                sfd.Title = "Save Image As";
                sfd.DefaultExt = "ceka";
                sfd.RestoreDirectory = true;

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    // Odredi format prema ekstenziji

                    CustomImageFormat.Save(sfd.FileName, manager.CurrentImage);
                    MessageBox.Show("Image saved successfully!", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void loadToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "Ceka Files(custom image format)|*.ceka;";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    Bitmap bmp = CustomImageFormat.Load(ofd.FileName);
                    manager.SetImage(bmp);

                    mainPicture.SizeMode = PictureBoxSizeMode.AutoSize;
                    Panel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                    mainPicture.SizeMode = PictureBoxSizeMode.AutoSize;
                    Panel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                    Panel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                    mainPicture.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                    mainPicture.SizeMode = PictureBoxSizeMode.Zoom;
                    mainPicture.Image = manager.CurrentImage;

                    
                }
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
