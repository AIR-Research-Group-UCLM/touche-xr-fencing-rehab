import { Config, AppState } from './state.js';
import { MetricsEngine } from './metrics.js';
import { UI } from './ui.js';
import { Charts } from './charts.js';
import { Playback } from './playback.js';

export const App = {
    init: () => {
        UI.initDOMEvents();
        window.addEventListener('resize', () => {
            Plotly.Plots.resize('scatterChart');
            Plotly.Plots.resize('position2DChart');
            if (AppState.is3DViewActive) Plotly.Plots.resize('view3DContainer');
        });
    },

    handleFile: (file) => {
        if (!file.name.endsWith('.csv')) { alert('CSV required'); return; }
        AppState.currentMetricsSlide = 0;
        App.parseFileName(file.name);
        AppState.timeChartMode = AppState.gameMode === 'Training' ? 'defense' : 'xyz';
        const reader = new FileReader();
        reader.onload = (e) => {
            App.parseCSV(e.target.result);
            if (!AppState.gameMode && AppState.csvData.length > 0) {
                const first = AppState.csvData[0];
                if (first['TotalParries'] !== undefined || first['DodgeDistance'] !== undefined) {
                    AppState.gameMode = 'Training';
                    AppState.timeChartMode = 'defense';
                }
            }
            const btnXYZ = document.getElementById('btnChartXYZ');
            const btnTraining = document.getElementById('btnChartTraining');
            if (btnXYZ && btnTraining) {
                btnXYZ.classList.toggle('active', AppState.timeChartMode === 'xyz');
                btnTraining.classList.toggle('active', AppState.timeChartMode === 'defense');
            }
            UI.setupSidebar();
            UI.updateFileInfoBadge();
            UI.els.uploadSection.style.display = 'none';
            UI.els.analysisSection.classList.add('active');

            App.initROI();

            UI.els.playbackSlider.max = AppState.csvData.length - 1;
            UI.updatePlaybackSlider(0, AppState.csvData.length - 1);

            setTimeout(() => { App.updateView(); window.dispatchEvent(new Event('resize')); }, 100);
        };
        reader.readAsText(file);
    },

    parseCSV: (text) => {
        const lines = text.trim().split('\n').filter(line => line.trim());
        // Strip a possible UTF-8 BOM so the first header is always 'Time'
        const headers = lines[0].replace(/^\uFEFF/, '').split(',').map(h => h.trim());
        AppState.allFrames = [];
        AppState.times = [];
        AppState.csvData = lines.slice(1).map(line => {
            const values = line.split(',');
            const row = {};
            headers.forEach((header, index) => { row[header] = values[index] ? values[index].trim() : ''; });
            return row;
        });

        // Unity's Time.time counts from application start, not from game start.
        // Normalise so the session starts at t = 0 s.
        const t0 = AppState.csvData.length ? parseFloat(AppState.csvData[0]['Time']) || 0 : 0;
        AppState.csvData.forEach((row, i) => {
            let t = parseFloat(row['Time']);
            if (isNaN(t)) t = i > 0 ? AppState.times[i - 1] + t0 : t0; // keep monotonic on bad rows
            const rel = t - t0;
            AppState.times.push(rel);
            AppState.allFrames.push(rel.toFixed(2));
        });
    },

    initROI: () => {
        AppState.cropStartIndex = 0;
        AppState.cropEndIndex = AppState.csvData.length - 1;

        UI.els.cropStartSlider.max = AppState.csvData.length - 1;
        UI.els.cropEndSlider.max = AppState.csvData.length - 1;
        UI.els.cropStartSlider.value = 0;
        UI.els.cropEndSlider.value = AppState.csvData.length - 1;

        UI.els.cropStartVal.textContent = AppState.allFrames[0];
        UI.els.cropEndVal.textContent = AppState.allFrames[AppState.allFrames.length - 1];
    },

    updateCrop: (type) => {
        let sIdx = parseInt(UI.els.cropStartSlider.value);
        let eIdx = parseInt(UI.els.cropEndSlider.value);

        if (type === 'start') {
            if (sIdx >= eIdx) { sIdx = eIdx - 1; UI.els.cropStartSlider.value = sIdx; }
        } else {
            if (eIdx <= sIdx) { eIdx = sIdx + 1; UI.els.cropEndSlider.value = eIdx; }
        }

        AppState.cropStartIndex = sIdx;
        AppState.cropEndIndex = eIdx;

        UI.els.cropStartVal.textContent = AppState.allFrames[sIdx];
        UI.els.cropEndVal.textContent = AppState.allFrames[eIdx];

        const pbVal = parseInt(UI.els.playbackSlider.value);
        if (pbVal < sIdx) { Playback.manualSeek(sIdx); }
        else if (pbVal > eIdx) { Playback.manualSeek(eIdx); }

        const prefix = App.getPrefix(AppState.currentView);
        const slice = AppState.csvData.slice(AppState.cropStartIndex, AppState.cropEndIndex + 1);
        UI.renderMetrics(MetricsEngine.computeAll(slice, prefix));
        if (AppState.currentPlane !== 'xy') Charts.updatePolar(prefix);
        else Charts.updatePolar(prefix);
    },

    getPrefix: (view) => {
        if (view === 'head') return 'Head';
        return AppState.activeHand;
    },

    parseFileName: (fileName) => {
        // Convention: Kinematics_gameMode_Difficulty_handUsed_timestamp.csv
        const cleanName = fileName.replace(/\.csv$/i, '');
        const parts = cleanName.split('_');

        let gameMode = null;
        let difficulty = null;
        let side = 'right';

        const knownModes = {
            'balloons': 'Balloons',
            'balloon': 'Balloons',
            'ringcatch': 'RingCatch',
            'rings': 'Rings',
            'ring': 'Rings',
            'training': 'Training'
        };

        // If filename follows Kinematics_gameMode_Difficulty_handUsed_...
        if (parts.length >= 4 && parts[0].toLowerCase() === 'kinematics') {
            const rawMode = parts[1].toLowerCase();
            gameMode = knownModes[rawMode] || (parts[1].charAt(0).toUpperCase() + parts[1].slice(1));
            difficulty = parts[2].charAt(0).toUpperCase() + parts[2].slice(1).toLowerCase();
            const rawHand = parts[3].toLowerCase();
            if (rawHand.includes('left')) side = 'left';
            else if (rawHand.includes('right')) side = 'right';
        } else {
            // Fallback keyword search for legacy or flexible file names
            const lower = cleanName.toLowerCase();
            if (lower.includes('ringcatch')) gameMode = 'RingCatch';
            else if (lower.includes('rings') || lower.includes('ring')) gameMode = 'Rings';
            else if (lower.includes('balloon')) gameMode = 'Balloons';
            else if (lower.includes('training')) gameMode = 'Training';

            const handMatch = fileName.match(/(left|right)/i);
            if (handMatch) side = handMatch[1].toLowerCase();
        }

        AppState.fileName = fileName;
        AppState.gameMode = gameMode;
        AppState.difficulty = difficulty;
        AppState.activeHand = side === 'left' ? 'LeftHand' : 'RightHand';
        AppState.handLabel = side === 'left' ? 'left hand' : 'right hand';
    },

    detectHand: (fileName) => {
        App.parseFileName(fileName);
    },

    getTitle: (view) => {
        return view === 'head' ? 'Head' : AppState.handLabel;
    },

    updateView: () => {
        const prefix = App.getPrefix(AppState.currentView);
        UI.updateTitles(App.getTitle(AppState.currentView));
        UI.renderTables(prefix);

        const slice = AppState.csvData.slice(AppState.cropStartIndex, AppState.cropEndIndex + 1);
        UI.renderMetrics(MetricsEngine.computeAll(slice, prefix));

        if (AppState.is3DViewActive) Charts.update3D(prefix);
        else Charts.updateScatter(prefix);

        Charts.update2D(prefix);
        Charts.updatePolar(prefix);
    },

    selectFrame: (index, autoScroll = false) => {
        AppState.selectedFrameIndex = index;
        const prefix = App.getPrefix(AppState.currentView);

        UI.highlightRow(index, autoScroll);
        UI.updatePlaybackSlider(index, AppState.csvData.length - 1);

        const row = AppState.csvData[index];
        if (!row) return;

        const px = parseFloat(row[`${prefix}PosX`]);
        const py = parseFloat(row[`${prefix}PosY`]);
        const pz = parseFloat(row[`${prefix}PosZ`]);
        const frameReal = AppState.allFrames[index];

        if (!AppState.is3DViewActive) {
            let x, y;
            switch (AppState.currentPlane) {
                case 'xy': x = px; y = py; break;
                case 'xz': x = px; y = pz; break;
                case 'yz': x = py; y = pz; break;
            }
            Plotly.restyle('scatterChart', { x: [[x]], y: [[y]] }, [1]);
        } else {
            Plotly.restyle('view3DContainer', { x: [[px]], y: [[py]], z: [[pz]] }, [1]);
        }

        Plotly.relayout('position2DChart', {
            'shapes': [{
                type: 'line', x0: frameReal, x1: frameReal, y0: 0, y1: 1, xref: 'x', yref: 'paper',
                line: { color: 'white', width: 2, dash: 'dot' }
            }]
        });
    }
};