/** @type {import('tailwindcss').Config} */
module.exports = {
  content: ["./src/**/*.{js,ts,jsx,tsx,mdx}"],
  theme: {
    extend: {
      colors: {
        gold: {
          50: '#fff9ea',
          100: '#fff1c9',
          200: '#ffe48f',
          300: '#ffd456',
          400: '#f8be1c',
          500: '#d89b04',
          600: '#b77f00',
          700: '#8f6200',
          800: '#5f4100',
          900: '#3a2700'
        },
        ink: {
          50: '#f7f7f5',
          100: '#eeeeea',
          200: '#d9d6ce',
          300: '#b6b0a1',
          400: '#8f8671',
          500: '#685d49',
          600: '#4d4232',
          700: '#352c21',
          800: '#211a13',
          900: '#120e0a'
        }
      },
      boxShadow: {
        luxe: '0 24px 80px -32px rgba(40, 27, 5, 0.45)'
      },
      backgroundImage: {
        'hero-radial': 'radial-gradient(circle at top, rgba(248,190,28,0.22), transparent 50%), radial-gradient(circle at bottom right, rgba(54,44,15,0.38), transparent 55%)'
      }
    }
  },
  plugins: []
};
