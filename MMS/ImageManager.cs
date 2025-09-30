using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MMS
{
    public class ImageManager
    {
        #region Attributes 
        private Stack<Bitmap> _undoStack=new Stack<Bitmap>(); 
        private Stack<Bitmap> _redoStack=new Stack<Bitmap>();
        #endregion

        public Bitmap CurrentImage { get; private set; }

        public bool HasImage => CurrentImage != null;

        public void SetImage(Bitmap bmp)
        {
            CurrentImage = (Bitmap)bmp.Clone();
            _undoStack.Clear();
            _redoStack.Clear();
        }

        public void ApplyFilter(Action<Bitmap> filter)
        {
            if (CurrentImage == null) return;
            _undoStack.Push((Bitmap)CurrentImage.Clone());
             filter(CurrentImage);
            _redoStack.Clear();
        }

        public void Undo()
        {
            if (_undoStack.Count > 0)
            {
                _redoStack.Push((Bitmap)CurrentImage.Clone());
                CurrentImage = _undoStack.Pop();
            }
        }

        public void Redo()
        {
            if (_redoStack.Count > 0)
            {
                _undoStack.Push((Bitmap)CurrentImage.Clone());
                CurrentImage = _redoStack.Pop();
            }
        }
    }
}
