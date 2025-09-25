/** @type {import('tailwindcss').Config} */
export default {
  content: [
    "./src/**/*.{html,ts}",
    "./projects/**/*.{html,ts}"
  ],
  darkMode: ['class', '[data-theme="dark"]'],
  theme: {
    extend: {
      colors: {
        brand: {
          DEFAULT: '#2B4C7E',
          light: '#8FA6D8',
          dark: '#1C305C'
        }
      },
      fontFamily: {
        serif: ['"Cormorant Garamond"', 'serif'],
        sans: ['"Inter"', 'system-ui']
      },
      borderRadius: {
        xl: '0.5rem'
      },
      boxShadow: {
        soft: '0 10px 40px rgba(23, 43, 77, 0.1)'
      }
    }
  },
  plugins: []
};
