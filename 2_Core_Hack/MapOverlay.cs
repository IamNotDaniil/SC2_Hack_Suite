using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing;
using SharpDX;
using SharpDX.Direct3D11;
using SharpDX.DXGI;
using Device = SharpDX.Direct3D11.Device;

namespace SC2Core
{
    public class MapOverlay : IDisposable
    {
        private Form _form;
        private Graphics _graphics;
        private List<PointF> _enemyPositions;
        
        public MapOverlay()
        {
            _enemyPositions = new List<PointF>();
            _form = new Form()
            {
                TopMost = true,
                FormBorderStyle = FormBorderStyle.None,
                ShowInTaskbar = false,
                BackColor = Color.Black,
                TransparencyKey = Color.Black,
                Opacity = 0.5,
                Width = Screen.PrimaryScreen.Bounds.Width,
                Height = Screen.PrimaryScreen.Bounds.Height,
                Location = new Point(0, 0)
            };
            _form.Show();
            _graphics = _form.CreateGraphics();
        }
        
        public void UpdateEnemyPositions(List<PointF> positions)
        {
            _enemyPositions = positions;
            Render();
        }
        
        private void Render()
        {
            _graphics.Clear(Color.Black);
            foreach(var pos in _enemyPositions)
            {
                using(Brush brush = new SolidBrush(Color.Red))
                {
                    _graphics.FillEllipse(brush, pos.X - 5, pos.Y - 5, 10, 10);
                }
            }
        }
        
        public void Dispose()
        {
            _graphics?.Dispose();
            _form?.Dispose();
        }
    }
}
