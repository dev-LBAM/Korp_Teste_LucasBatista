/** @type {import('tailwindcss').Config} */
module.exports = {
  content: ["./src/**/*.{html,ts}"],
  theme: {
    extend: {
      colors: {
        primary: "#0078d4",
        accent: "#00a3e0",
        surface: "#f7f7f7",
        text: "#1a1a1a"
      },
      fontFamily: {
        sans: ['"Inter"', 'system-ui', 'sans-serif']
      },
      borderRadius: {
        xl: "1rem",
        '2xl': "1.5rem"
      }
    },
  },
  plugins: [],
}
