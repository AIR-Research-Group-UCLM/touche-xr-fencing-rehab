import { Config, AppState } from './state.js';
import { MetricsEngine } from './metrics.js';
import { App } from './app.js';

export const Charts = {
    commonLayout: {
        paper_bgcolor: 'rgba(0,0,0,0)', plot_bgcolor: 'rgba(0,0,0,0)',
        margin: { l: 40, r: 20, b: 30, t: 10 },
        font: { color: '#cbd5e1', size: 10 },
        xaxis: { gridcolor: 'rgba(148, 163, 184, 0.1)', color: '#94a3b8' },
        yaxis: { gridcolor: 'rgba(148, 163, 184, 0.1)', color: '#94a3b8' },
        autosize: true
    },

    updateScatter: (prefix) => {
        if (typeof Plotly === 'undefined') return;
        const positions = MetricsEngine.extractPositions(AppState.csvData, prefix);

        let xData, yData, xLabel, yLabel;
        switch (AppState.currentPlane) {
            case 'xy': xData = positions.map(p => p.x); yData = positions.map(p => p.y); xLabel = 'X'; yLabel = 'Y'; break;
            case 'xz': xData = positions.map(p => p.x); yData = positions.map(p => p.z); xLabel = 'X'; yLabel = 'Z'; break;
            case 'yz': xData = positions.map(p => p.y); yData = positions.map(p => p.z); xLabel = 'Y'; yLabel = 'Z'; break;
        }

        const colors = positions.map((_, i) => `rgba(${Math.floor(25 + (i / positions.length) * 230)}, ${Math.floor(102 + (i / positions.length) * 153)}, 230, 0.6)`);

        const traceMain = {
            x: xData, y: yData, mode: 'markers', type: 'scatter',
            marker: { size: 6, color: colors },
            hovertemplate: `(${xLabel}: %{x:.3f}, ${yLabel}: %{y:.3f})<extra></extra>`
        };

        let traceHigh = { x: [], y: [], mode: 'markers', type: 'scatter', marker: { size: 14, color: 'white', symbol: 'cross', line: { color: 'black', width: 2 } }, hoverinfo: 'none' };
        if (AppState.selectedFrameIndex !== null && positions[AppState.selectedFrameIndex]) {
            const p = positions[AppState.selectedFrameIndex];
            if (AppState.currentPlane === 'xy') { traceHigh.x = [p.x]; traceHigh.y = [p.y]; }
            else if (AppState.currentPlane === 'xz') { traceHigh.x = [p.x]; traceHigh.y = [p.z]; }
            else { traceHigh.x = [p.y]; traceHigh.y = [p.z]; }
        }

        const layout = {
            ...Charts.commonLayout,
            xaxis: { ...Charts.commonLayout.xaxis, title: xLabel, autorange: true },
            yaxis: { ...Charts.commonLayout.yaxis, title: yLabel, scaleanchor: 'x', scaleratio: 1, autorange: true },
            hovermode: 'closest', showlegend: false
        };
        Plotly.newPlot('scatterChart', [traceMain, traceHigh], layout, { displayModeBar: true, responsive: true, displaylogo: false, modeBarButtonsToRemove: ['lasso2d', 'select2d'] });
    },

    update3D: (prefix) => {
        const positions = MetricsEngine.extractPositions(AppState.csvData, prefix);
        const colors = positions.map((_, i) => `rgb(${Math.floor(25 + (i / positions.length) * 230)}, ${Math.floor(102 + (i / positions.length) * 153)}, 230)`);

        const trace0 = {
            x: positions.map(p => p.x), y: positions.map(p => p.y), z: positions.map(p => p.z),
            mode: 'markers', type: 'scatter3d',
            marker: { size: 3, color: colors, opacity: 0.8 },
            hovertemplate: 'X: %{x:.3f}<br>Y: %{y:.3f}<br>Z: %{z:.3f}<extra></extra>'
        };

        let traceHigh = { x: [], y: [], z: [], mode: 'markers', type: 'scatter3d', marker: { size: 8, color: 'white', symbol: 'cross' }, hoverinfo: 'none' };
        if (AppState.selectedFrameIndex !== null && positions[AppState.selectedFrameIndex]) {
            const p = positions[AppState.selectedFrameIndex];
            traceHigh.x = [p.x]; traceHigh.y = [p.y]; traceHigh.z = [p.z];
        }

        const layout = {
            ...Charts.commonLayout, margin: { l: 0, r: 0, b: 0, t: 0 },
            scene: {
                camera: { up: { x: 0, y: 1, z: 0 }, eye: { x: 1.5, y: 1.5, z: 1.5 } },
                xaxis: { title: 'X', color: '#cbd5e1' }, yaxis: { title: 'Y (Height)', color: '#cbd5e1' }, zaxis: { title: 'Z', color: '#cbd5e1' },
                bgcolor: 'rgba(0,0,0,0)'
            }, showlegend: false
        };
        Plotly.newPlot('view3DContainer', [trace0, traceHigh], layout, { displayModeBar: true, responsive: true, displaylogo: false });
    },

    setTimeChartMode: (mode) => {
        AppState.timeChartMode = mode;
        const btnXYZ = document.getElementById('btnChartXYZ');
        const btnTraining = document.getElementById('btnChartTraining');
        if (btnXYZ && btnTraining) {
            btnXYZ.classList.toggle('active', mode === 'xyz');
            btnTraining.classList.toggle('active', mode === 'defense');
        }
        Charts.update2D(App.getPrefix(AppState.currentView));
    },

    update2D: (prefix) => {
        const timeControls = document.getElementById('timeChartModeControls');
        const titleEl = document.getElementById('timeEvolutionTitle');
        const isTraining = AppState.gameMode === 'Training' || 
            (AppState.csvData[0] && (AppState.csvData[0]['DodgeDistance'] !== undefined || AppState.csvData[0]['ParryEvent'] !== undefined));

        if (timeControls) {
            timeControls.style.display = isTraining ? 'flex' : 'none';
        }

        const isDefenseMode = isTraining && AppState.timeChartMode === 'defense';

        if (titleEl) {
            titleEl.textContent = isDefenseMode ? 'Core Dodge & Defense Events' : 'Time Evolution';
        }

        let traces = [];
        let yTitle = 'Position (m)';

        if (isDefenseMode) {
            yTitle = 'Dodge Distance (m)';
            const frames = [];
            const dodgeValues = [];
            const parryFrames = [];
            const parryValues = [];
            const hitFrames = [];
            const hitValues = [];

            AppState.csvData.forEach((row, i) => {
                const f = AppState.allFrames[i];
                const d = parseFloat(row['DodgeDistance']);
                const dodge = !isNaN(d) ? d : 0;
                frames.push(f);
                dodgeValues.push(dodge);

                const isParry = parseInt(row['ParryEvent'], 10) === 1 || (row['GameEvent'] && row['GameEvent'].includes('Parry'));
                const isHit = parseInt(row['HitReceivedEvent'], 10) === 1 || (row['GameEvent'] && row['GameEvent'].includes('HitReceived'));

                if (isParry) {
                    parryFrames.push(f);
                    parryValues.push(dodge);
                }
                if (isHit) {
                    hitFrames.push(f);
                    hitValues.push(dodge);
                }
            });

            traces = [
                {
                    x: frames,
                    y: dodgeValues,
                    type: 'scatter',
                    mode: 'lines',
                    name: 'Dodge Distance',
                    line: { color: '#38bdf8', width: 2 },
                    hovertemplate: 'Time: %{x}s<br>Dodge: %{y:.4f}m<extra></extra>'
                },
                {
                    x: parryFrames,
                    y: parryValues,
                    type: 'scatter',
                    mode: 'markers',
                    name: 'Parry (Clash)',
                    marker: { size: 9, color: '#22c55e', symbol: 'circle', line: { color: '#ffffff', width: 1.5 } },
                    hovertemplate: 'PARRY<br>Time: %{x}s<br>Dodge: %{y:.4f}m<extra></extra>'
                },
                {
                    x: hitFrames,
                    y: hitValues,
                    type: 'scatter',
                    mode: 'markers',
                    name: 'Hit Received',
                    marker: { size: 10, color: '#ef4444', symbol: 'x', line: { color: '#ef4444', width: 2.5 } },
                    hovertemplate: 'HIT RECEIVED<br>Time: %{x}s<br>Dodge: %{y:.4f}m<extra></extra>'
                }
            ];
        } else {
            const positions = AppState.csvData.map((row, i) => {
                const f = AppState.allFrames[i];
                const x = parseFloat(row[`${prefix}PosX`]);
                const y = parseFloat(row[`${prefix}PosY`]);
                const z = parseFloat(row[`${prefix}PosZ`]);
                return (isNaN(x) || isNaN(y) || isNaN(z)) ? null : { frame: f, x, y, z };
            }).filter(p => p !== null);

            const frames = positions.map(p => p.frame);
            traces = [
                { x: frames, y: positions.map(p => p.x), type: 'scatter', mode: 'lines', name: 'X', line: { color: Config.COLORS.X, width: 1.5 } },
                { x: frames, y: positions.map(p => p.y), type: 'scatter', mode: 'lines', name: 'Y', line: { color: Config.COLORS.Y, width: 1.5 } },
                { x: frames, y: positions.map(p => p.z), type: 'scatter', mode: 'lines', name: 'Z', line: { color: Config.COLORS.Z, width: 1.5 } }
            ];
        }

        const layout = {
            ...Charts.commonLayout,
            margin: { l: 40, r: 15, b: 25, t: 10 },
            legend: { x: 0, y: 1.05, orientation: 'h', font: { size: 9 }, bgcolor: 'rgba(0,0,0,0.5)' },
            xaxis: { ...Charts.commonLayout.xaxis, title: 'Time (s)' },
            yaxis: { ...Charts.commonLayout.yaxis, title: yTitle, autorange: true },
            shapes: []
        };

        if (AppState.selectedFrameIndex !== null) {
            const fReal = AppState.allFrames[AppState.selectedFrameIndex];
            layout.shapes = [{ type: 'line', x0: fReal, x1: fReal, y0: 0, y1: 1, xref: 'x', yref: 'paper', line: { color: 'white', width: 2, dash: 'dot' } }];
        }
        Plotly.newPlot('position2DChart', traces, layout, { displayModeBar: true, responsive: true, displaylogo: false });
    },

    updatePolar: (prefix) => {
        let axisLabel = '';
        switch (AppState.currentPlane) {
            case 'xy': axisLabel = 'Z (Roll)'; break;
            case 'xz': axisLabel = 'Y (Yaw)'; break;
            case 'yz': axisLabel = 'X (Pitch)'; break;
        }
        document.getElementById('polarTitle').textContent = `Rotational Frequency ${axisLabel}`;
        const slice = AppState.csvData.slice(AppState.cropStartIndex, AppState.cropEndIndex + 1);

        const rotations = slice.map(row => {
            const norm = (val) => {
                let v = parseFloat(val) % 360;
                if (v > 180) v -= 360;
                return v;
            };
            return { x: norm(row[`${prefix}RotX`]), y: norm(row[`${prefix}RotY`]), z: norm(row[`${prefix}RotZ`]) };
        }).filter(r => !isNaN(r.x) && !isNaN(r.y) && !isNaN(r.z));

        const bins = 36;
        const binSize = 360 / bins;
        const histogram = new Array(bins).fill(0);

        rotations.forEach(r => {
            let targetAngle = 0;
            switch (AppState.currentPlane) {
                case 'xy': targetAngle = r.z; break;
                case 'xz': targetAngle = r.y; break;
                case 'yz': targetAngle = r.x; break;
            }
            let angle360 = targetAngle;
            if (angle360 < 0) angle360 += 360;
            const binIdx = Math.floor(angle360 / binSize) % bins;
            histogram[binIdx] += 1;
        });

        if (AppState.polarChartInstance) AppState.polarChartInstance.destroy();
        const ctx = document.getElementById('polarChart').getContext('2d');

        AppState.polarChartInstance = new Chart(ctx, {
            type: 'radar',
            data: {
                labels: Array.from({ length: bins }, (_, i) => {
                    let deg = i * 10;
                    if (deg > 180) deg -= 360;
                    return `${deg}°`;
                }),
                datasets: [{
                    label: 'Frames held', data: histogram, backgroundColor: Config.COLORS.TRAJECTORY, borderColor: 'rgba(6, 182, 212, 1)', borderWidth: 1.5, pointRadius: 0
                }]
            },
            options: {
                responsive: true, maintainAspectRatio: false,
                scales: {
                    r: { ticks: { display: false, backdropColor: 'transparent' }, grid: { color: 'rgba(148, 163, 184, 0.2)' }, pointLabels: { color: '#94a3b8', font: { size: 9 } } }
                },
                plugins: { legend: { display: false } }
            }
        });
    },

    changePlane: (plane) => {
        AppState.currentPlane = plane;
        document.querySelectorAll('.plane-button').forEach(btn => { if (btn.id !== 'view3DBtn') btn.classList.remove('active'); });
        document.querySelector(`[data-plane="${plane}"]`).classList.add('active');

        AppState.is3DViewActive = false;
        document.getElementById('view3DBtn').classList.remove('active');
        document.getElementById('scatterChart').style.display = 'block';
        document.getElementById('view3DContainer').style.display = 'none';

        const prefix = App.getPrefix(AppState.currentView);
        Charts.updateScatter(prefix);
        Charts.updatePolar(prefix);
    },

    toggle3DView: () => {
        AppState.is3DViewActive = !AppState.is3DViewActive;
        const btn = document.getElementById('view3DBtn');
        if (AppState.is3DViewActive) {
            btn.classList.add('active');
            document.getElementById('scatterChart').style.display = 'none';
            document.getElementById('view3DContainer').style.display = 'block';
            document.querySelectorAll('.plane-button').forEach(b => { if (b.id !== 'view3DBtn') b.classList.remove('active'); });
            Charts.update3D(App.getPrefix(AppState.currentView));
        } else {
            Charts.changePlane('xy');
        }
    }
};