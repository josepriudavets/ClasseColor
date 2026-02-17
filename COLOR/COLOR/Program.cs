using System;

namespace DemoColor
{
    public class Color
    {
        #region atributs

        private const int NOMBRE_CANALS = 4;
        private int[] _colors;
        private bool _transparencia;
        private int _profunditatColor;

        #endregion

        #region propietats

        public bool TeTransparencia
        {
            get { return _transparencia; }
            set
            {
                if (_transparencia && !value)
                {
                    _colors[3] = _profunditatColor - 1;
                }
                _transparencia = value;
            }
        }

        public int ProfunditatDeColor
        {
            get { return _profunditatColor; }
            set
            {
                if (value <= 0) throw new ArgumentException("Profunditat ha de ser positiva.");

                int antiga = _profunditatColor;
                int nova = value;

                for (int i = 0; i < NOMBRE_CANALS; i++)
                {
                    _colors[i] = _colors[i] * nova / antiga;
                }

                _profunditatColor = nova;
            }
        }

        #endregion

        #region metodes auxiliars

        private void ValidarValor(int valor)
        {
            if (valor < 0 || valor >= _profunditatColor)
                throw new ArgumentException($"Valor invalid ({valor}). Maxim permès: {_profunditatColor - 1}");
        }

        private void ValidarIndex(int index)
        {
            if (index < 0 || index >= NOMBRE_CANALS)
                throw new IndexOutOfRangeException("Index fora de rang.");

            if (!_transparencia && index == 3)
                throw new IndexOutOfRangeException("Aquest color no té canal alpha.");
        }

        #endregion

        #region indexador

        public int this[int index]
        {
            get
            {
                ValidarIndex(index);
                return _colors[index];
            }
            private set
            {
                ValidarIndex(index);
                ValidarValor(value);
                _colors[index] = value;
            }
        }

        #endregion

        #region constructors

        public Color(int[] colors, bool transparencia, int profunditatColors)
        {
            _colors = new int[NOMBRE_CANALS];
            _transparencia = transparencia;
            _profunditatColor = profunditatColors;

            int maxVal = _profunditatColor - 1;

            if (colors == null)
            {
                _colors[0] = 0;
                _colors[1] = 0;
                _colors[2] = 0;
                _colors[3] = maxVal;
            }
            else if (colors.Length == 3)
            {
                ValidarValor(colors[0]); _colors[0] = colors[0];
                ValidarValor(colors[1]); _colors[1] = colors[1];
                ValidarValor(colors[2]); _colors[2] = colors[2];
                _colors[3] = maxVal;
            }
            else if (colors.Length == 4)
            {
                ValidarValor(colors[0]); _colors[0] = colors[0];
                ValidarValor(colors[1]); _colors[1] = colors[1];
                ValidarValor(colors[2]); _colors[2] = colors[2];
                ValidarValor(colors[3]); _colors[3] = colors[3];
            }
            else
            {
                throw new ArgumentException("Array ha de tenir 3 o 4 valors.");
            }
        }

        public Color(int[] colors) : this(colors, false, 256) { }

        public Color(bool transparencia) : this(new int[] { 255, 255, 255 }, transparencia, 256) { }

        public Color(int profunditat) : this(new int[] { profunditat - 1, profunditat - 1, profunditat - 1 }, false, profunditat) { }

        public Color() : this(new int[] { 255, 255, 255 }, false, 256) { }

        public Color(int r, int g, int b, int a, bool transparencia, int profunditat)
            : this(new int[] { r, g, b, a }, transparencia, profunditat) { }

        #endregion

        #region colors estatics

        public static Color Vermell
        {
            get { return new Color(new int[] { 255, 0, 0, 255 }, false, 256); }
        }

        public static Color Verd
        {
            get { return new Color(new int[] { 0, 255, 0, 255 }, false, 256); }
        }

        public static Color Blau
        {
            get { return new Color(new int[] { 0, 0, 255, 255 }, false, 256); }
        }

        public static Color Negre
        {
            get { return new Color(new int[] { 0, 0, 0, 255 }, false, 256); }
        }

        public static Color Transparent
        {
            get { return new Color(new int[] { 0, 0, 0, 0 }, true, 256); }
        }

        #endregion

        #region metodes de manipulacio

        public int ObtenCanal(int index)
        {
            ValidarIndex(index);
            return _colors[index];
        }

        public Color Inverteix()
        {
            int[] nousCanals = new int[NOMBRE_CANALS];
            int max = _profunditatColor - 1;

            for (int i = 0; i < 3; i++)
            {
                nousCanals[i] = max - _colors[i];
            }
            nousCanals[3] = _colors[3];

            return new Color(nousCanals, _transparencia, _profunditatColor);
        }

        public Color A_EscalaDeGrisos()
        {
            int mitjana = (_colors[0] + _colors[1] + _colors[2]) / 3;

            int[] nousCanals = new int[NOMBRE_CANALS];
            nousCanals[0] = mitjana;
            nousCanals[1] = mitjana;
            nousCanals[2] = mitjana;
            nousCanals[3] = _colors[3];

            return new Color(nousCanals, _transparencia, _profunditatColor);
        }

        #endregion

        #region sobreescriptura

        public override string ToString()
        {
            if (_transparencia)
            {
                return $"argb({_colors[3]}, {_colors[0]}, {_colors[1]}, {_colors[2]}) / {_profunditatColor}";
            }
            else
            {
                return $"rgb({_colors[0]}, {_colors[1]}, {_colors[2]}) / {_profunditatColor}";
            }
        }

        public override bool Equals(object obj)
        {
            if (obj == null || !(obj is Color))
                return false;

            Color altre = (Color)obj;

            if (altre._profunditatColor != this._profunditatColor) return false;

            for (int i = 0; i < NOMBRE_CANALS; i++)
            {
                if (altre._colors[i] != this._colors[i])
                    return false;
            }

            return true;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(_colors[0], _colors[1], _colors[2], _colors[3]);
        }

        #endregion
    }
}
