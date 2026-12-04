/** @type {import('tailwindcss').Config} */
export default {
  content: [
    "./index.html",
    "./src/**/*.{js,ts,jsx,tsx}",
  ],
  darkMode: 'class',
  theme: {
    extend: {
      colors: {
        lensora: {
          950: '#07080B',
          900: '#0B0D13',
          850: '#10131B',
          800: '#161A24',
          700: '#222736',
          600: '#32394E',
          500: '#4F5975',
          400: '#7E8B9F',
          300: '#ADB8C7',
          200: '#D5DCDE',
          100: '#EAEFF3',
          50: '#F7F9FB',
        },
        gold: {
          400: '#E6CA65',
          500: '#D4AF37',
          600: '#B89223',
          700: '#8C6C12',
        },
      },
      fontFamily: {
        serif: ['"Playfair Display"', 'Georgia', 'serif'],
        sans: ['"Plus Jakarta Sans"', 'system-ui', 'sans-serif'],
        mono: ['"JetBrains Mono"', 'monospace'],
      },
      boxShadow: {
        'glow-gold': '0 0 25px -5px rgba(212, 175, 55, 0.3)',
        'glow-sm': '0 0 15px -3px rgba(212, 175, 55, 0.2)',
        'dark-float': '0 20px 40px -15px rgba(0, 0, 0, 0.7)',
      },
      animation: {
        'pulse-subtle': 'pulse 3s cubic-bezier(0.4, 0, 0.6, 1) infinite',
        'float': 'float 6s ease-in-out infinite',
      },
      keyframes: {
        float: {
          '0%, 100%': { transform: 'translateY(0)' },
          '50%': { transform: 'translateY(-6px)' },
        }
      }
    },
  },
  plugins: [],
}
