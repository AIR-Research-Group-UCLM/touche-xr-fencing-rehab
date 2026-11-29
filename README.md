# Fencing Rehab. Upper Limb Rehabilitation Dashboard

Web-based kinematic analysis dashboard for visualizing and evaluating VR fencing upper-limb rehabilitation sessions.

## Prerequisites

- [Node.js](https://nodejs.org/) >=V18 and `npm`
- Internet connection (required to load external frontend libraries via CDN)

## Dependencies

### Local Development / Build (`package.json`)

- **Vite** (`^8.3.4`) — Development server and production bundler

### External Libraries (loaded via CDN in `index.html`)

- **Plotly.js** — 2D orthogonal projections (XY, XZ, YZ), interactive 3D trajectory view, and time-series charts
- **Chart.js** (`4.4.0`) — Polar/radar chart for rotational frequency distribution (Roll, Yaw, Pitch)
- **Font Awesome** (`6.4.0`) — UI icons
- **Google Fonts (`Inter`)** — Typography

## Getting Started

1. **Install dependencies:**

   ```bash
   npm install
   ```
2. **Start the development server:**

   ```bash
   npm run dev
   ```

   Open the local URL displayed in the terminal (by default `http://localhost:5173`).

## Usage

1. Launch the dashboard in your browser.
2. Drag and drop a session `.csv` file onto the upload area (or click to browse).
3. Required filename for automatic metadata detection:
   ```text
   Kinematics_{SubjectID}_{GameMode}_{Difficulty}_{Hand}_{Timestamp}.csv
   ```
   Supported game modes: `Balloons`, `Rings`, `RingCatch`, and `Training`.
