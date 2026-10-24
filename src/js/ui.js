import { Config, AppState } from './state.js';
import { Playback } from './playback.js';
import { App } from './app.js';

export const METRIC_BLOCKS = [
    {
        id: 'general',
        title: 'General Metrics',
        isAvailable: () => true
    },
    {
        id: 'effector',
        title: () => AppState.currentView === 'head' ? 'Head Metrics' : `${AppState.handLabel.replace(/\b\w/g, c => c.toUpperCase())} Metrics`,
        isAvailable: () => true
    },
    {
        id: 'game',
        title: () => AppState.gameMode ? `Game Metrics: ${AppState.gameMode}` : 'Game Metrics',
        isAvailable: () => Boolean(AppState.gameMode)
    }
];

export const METRIC_DEFINITIONS = [
    // --- 1. GENERAL METRICS ---
    {
        id: 'headDisp',
        block: 'general',
        label: 'Head Disp.',
        value: (m) => `${m.headDisp.toFixed(3)}<span class="metric-unit">m</span>`
    },
    {
        id: 'handDisp',
        block: 'general',
        label: () => `${AppState.handLabel.replace(/\b\w/g, c => c.toUpperCase())} Disp.`,
        value: (m) => `${m.monoHandDist.toFixed(3)}<span class="metric-unit">m</span>`
    },
    {
        id: 'compRatio',
        block: 'general',
        label: 'Compensation',
        value: (m) => `${m.compRatio.toFixed(1)}<span class="metric-unit">%</span>`
    },

    // --- 2. HEAD / HAND SPECIFIC METRICS ---
    {
        id: 'volume',
        block: 'effector',
        label: 'ROM Volume',
        value: (m) => `${m.volume.toFixed(5)}<span class="metric-unit">m³</span>`,
        targets: ['head', 'hand']
    },
    {
        id: 'xRange',
        block: 'effector',
        label: 'Range X',
        value: (m) => `${m.xRange.toFixed(3)}<span class="metric-unit">m</span>`,
        targets: ['head', 'hand']
    },
    {
        id: 'yRange',
        block: 'effector',
        label: 'Range Y',
        value: (m) => `${m.yRange.toFixed(3)}<span class="metric-unit">m</span>`,
        targets: ['head', 'hand']
    },
    {
        id: 'zRange',
        block: 'effector',
        label: 'Range Z',
        value: (m) => `${m.zRange.toFixed(3)}<span class="metric-unit">m</span>`,
        targets: ['head', 'hand']
    },
    {
        id: 'avgVelocity',
        block: 'effector',
        label: 'Avg Velocity',
        value: (m) => `${m.avgVelocity.toFixed(3)}<span class="metric-unit">m/s</span>`,
        targets: ['head', 'hand']
    },
    {
        id: 'tortuosity',
        block: 'effector',
        label: 'Tortuosity',
        value: (m) => m.tortuosity.toFixed(2),
        targets: ['hand'],
        visible: (m) => m.tortuosity !== null && m.tortuosity !== undefined
    },
    {
        id: 'velPeaks',
        block: 'effector',
        label: 'Velocity Peaks',
        value: (m) => `${m.velPeaks}`,
        targets: ['head', 'hand']
    },

    // --- 3. GAME SPECIFIC METRICS ---
    // Balloons
    {
        id: 'balloonsReal',
        block: 'game',
        gameModes: ['Balloons'],
        label: 'Real spawned balloons',
        value: (m) => m.balloonsReal !== undefined ? `${m.balloonsReal}` : (m.balloonsTotal !== undefined ? `${m.balloonsTotal}` : '-')
    },
    {
        id: 'balloonsValid',
        block: 'game',
        gameModes: ['Balloons'],
        label: 'Valid spawned balloons',
        value: (m) => m.balloonsValid !== undefined ? `${m.balloonsValid}` : '-'
    },
    {
        id: 'balloonsHit',
        block: 'game',
        gameModes: ['Balloons'],
        label: 'Hits',
        value: (m) => m.balloonsHit !== undefined ? `${m.balloonsHit}` : '-'
    },
    {
        id: 'balloonsMissed',
        block: 'game',
        gameModes: ['Balloons'],
        label: 'Misses',
        value: (m) => m.balloonsMissed !== undefined ? `${m.balloonsMissed}` : '-'
    },
    {
        id: 'balloonsHitRate',
        block: 'game',
        gameModes: ['Balloons'],
        label: 'Hit rate',
        value: (m) => m.balloonsHitRate !== undefined ? `${m.balloonsHitRate.toFixed(1)}<span class="metric-unit">%</span>` : '-'
    },
    {
        id: 'balloonsAvgReload',
        block: 'game',
        gameModes: ['Balloons'],
        label: 'Average reload time',
        value: (m) => (m.balloonsAvgReload !== null && m.balloonsAvgReload !== undefined)
            ? `${m.balloonsAvgReload.toFixed(3)}<span class="metric-unit">s</span>`
            : '-'
    },
    {
        id: 'balloonsMedianReload',
        block: 'game',
        gameModes: ['Balloons'],
        label: 'Median reload time',
        value: (m) => (m.balloonsMedianReload !== null && m.balloonsMedianReload !== undefined)
            ? `${m.balloonsMedianReload.toFixed(3)}<span class="metric-unit">s</span>`
            : '-'
    },
    {
        id: 'balloonsStdReload',
        block: 'game',
        gameModes: ['Balloons'],
        label: 'Reload standard deviation',
        value: (m) => (m.balloonsStdReload !== null && m.balloonsStdReload !== undefined)
            ? `±${m.balloonsStdReload.toFixed(3)}<span class="metric-unit">s</span>`
            : '-'
    },
    {
        id: 'balloonsObjective',
        block: 'game',
        gameModes: ['Balloons'],
        label: 'Goal',
        value: (m) => m.balloonsObjective
            ? `<span style="color: var(--accent-color);">Reached</span>`
            : `<span style="color: #f87171;">Not reached</span>`
    },

    // Rings
    {
        id: 'ringsReal',
        block: 'game',
        gameModes: ['Rings'],
        label: 'Real spawned rings',
        value: (m) => m.ringsReal !== undefined ? `${m.ringsReal}` : '-'
    },
    {
        id: 'ringsValid',
        block: 'game',
        gameModes: ['Rings'],
        label: 'Valid spawned rings',
        value: (m) => m.ringsValid !== undefined ? `${m.ringsValid}` : '-'
    },
    {
        id: 'ringsHit',
        block: 'game',
        gameModes: ['Rings'],
        label: 'Hits',
        value: (m) => m.ringsHit !== undefined ? `${m.ringsHit}` : '-'
    },
    {
        id: 'ringsMissed',
        block: 'game',
        gameModes: ['Rings'],
        label: 'Misses',
        value: (m) => m.ringsMissed !== undefined ? `${m.ringsMissed}` : '-'
    },
    {
        id: 'ringsHitRate',
        block: 'game',
        gameModes: ['Rings'],
        label: 'Hit rate',
        value: (m) => m.ringsHitRate !== undefined ? `${m.ringsHitRate.toFixed(1)}<span class="metric-unit">%</span>` : '-'
    },
    {
        id: 'ringsAvgOffset',
        block: 'game',
        gameModes: ['Rings'],
        label: 'Average impact offset',
        value: (m) => (m.ringsAvgOffset !== null && m.ringsAvgOffset !== undefined)
            ? `${m.ringsAvgOffset.toFixed(4)}<span class="metric-unit">m</span>`
            : '-'
    },
    {
        id: 'ringsMedianOffset',
        block: 'game',
        gameModes: ['Rings'],
        label: 'Median impact offset',
        value: (m) => (m.ringsMedianOffset !== null && m.ringsMedianOffset !== undefined)
            ? `${m.ringsMedianOffset.toFixed(4)}<span class="metric-unit">m</span>`
            : '-'
    },
    {
        id: 'ringsStdOffset',
        block: 'game',
        gameModes: ['Rings'],
        label: 'Offset standard deviation',
        value: (m) => (m.ringsStdOffset !== null && m.ringsStdOffset !== undefined)
            ? `±${m.ringsStdOffset.toFixed(4)}<span class="metric-unit">m</span>`
            : '-'
    },
    {
        id: 'ringsObjective',
        block: 'game',
        gameModes: ['Rings'],
        label: 'Goal',
        value: (m) => m.ringsObjective
            ? `<span style="color: var(--accent-color);">Reached</span>`
            : `<span style="color: #f87171;">Not reached</span>`
    },

    // RingCatch
    {
        id: 'rcReal',
        block: 'game',
        gameModes: ['RingCatch'],
        label: 'Real spawned rings',
        value: (m) => m.rcReal !== undefined ? `${m.rcReal}` : '-'
    },
    {
        id: 'rcValid',
        block: 'game',
        gameModes: ['RingCatch'],
        label: 'Valid spawned rings',
        value: (m) => m.rcValid !== undefined ? `${m.rcValid}` : '-'
    },
    {
        id: 'rcHit',
        block: 'game',
        gameModes: ['RingCatch'],
        label: 'Hits',
        value: (m) => m.rcHit !== undefined ? `${m.rcHit}` : '-'
    },
    {
        id: 'rcMissed',
        block: 'game',
        gameModes: ['RingCatch'],
        label: 'Misses',
        value: (m) => m.rcMissed !== undefined ? `${m.rcMissed}` : '-'
    },
    {
        id: 'rcHitRate',
        block: 'game',
        gameModes: ['RingCatch'],
        label: 'Hit rate',
        value: (m) => m.rcHitRate !== undefined ? `${m.rcHitRate.toFixed(1)}<span class="metric-unit">%</span>` : '-'
    },
    {
        id: 'rcAvgDistance',
        block: 'game',
        gameModes: ['RingCatch'],
        label: 'Average catch distance',
        value: (m) => (m.rcAvgDistance !== null && m.rcAvgDistance !== undefined)
            ? `${m.rcAvgDistance.toFixed(4)}<span class="metric-unit">m</span>`
            : '-'
    },
    {
        id: 'rcMedianDistance',
        block: 'game',
        gameModes: ['RingCatch'],
        label: 'Median catch distance',
        value: (m) => (m.rcMedianDistance !== null && m.rcMedianDistance !== undefined)
            ? `${m.rcMedianDistance.toFixed(4)}<span class="metric-unit">m</span>`
            : '-'
    },
    {
        id: 'rcStdDistance',
        block: 'game',
        gameModes: ['RingCatch'],
        label: 'Catch distance std dev',
        value: (m) => (m.rcStdDistance !== null && m.rcStdDistance !== undefined)
            ? `±${m.rcStdDistance.toFixed(4)}<span class="metric-unit">m</span>`
            : '-'
    },
    {
        id: 'rcAvgHeight',
        block: 'game',
        gameModes: ['RingCatch'],
        label: 'Average catch height',
        value: (m) => (m.rcAvgHeight !== null && m.rcAvgHeight !== undefined)
            ? `${m.rcAvgHeight.toFixed(4)}<span class="metric-unit">m</span>`
            : '-'
    },
    {
        id: 'rcMedianHeight',
        block: 'game',
        gameModes: ['RingCatch'],
        label: 'Median catch height',
        value: (m) => (m.rcMedianHeight !== null && m.rcMedianHeight !== undefined)
            ? `${m.rcMedianHeight.toFixed(4)}<span class="metric-unit">m</span>`
            : '-'
    },
    {
        id: 'rcObjective',
        block: 'game',
        gameModes: ['RingCatch'],
        label: 'Goal',
        value: (m) => m.rcObjective
            ? `<span style="color: var(--accent-color);">Reached</span>`
            : `<span style="color: #f87171;">Not reached</span>`
    },

    // Training
    {
        id: 'trainingParries',
        block: 'game',
        gameModes: ['Training'],
        label: 'Total Parries',
        value: (m) => m.trainingParries !== undefined ? `${m.trainingParries}` : '-'
    },
    {
        id: 'trainingHitsReceived',
        block: 'game',
        gameModes: ['Training'],
        label: 'Hits Received',
        value: (m) => m.trainingHitsReceived !== undefined ? `${m.trainingHitsReceived}` : '-'
    },
    {
        id: 'trainingDefenseRatio',
        block: 'game',
        gameModes: ['Training'],
        label: 'Defense Ratio',
        value: (m) => m.trainingDefenseRatio !== undefined ? `${m.trainingDefenseRatio.toFixed(1)}<span class="metric-unit">%</span>` : '-'
    },
    {
        id: 'trainingMaxDodge',
        block: 'game',
        gameModes: ['Training'],
        label: 'Peak Trunk Dodge',
        value: (m) => (m.trainingMaxDodge !== null && m.trainingMaxDodge !== undefined)
            ? `${m.trainingMaxDodge.toFixed(4)}<span class="metric-unit">m</span>`
            : '-'
    },
    {
        id: 'trainingAvgDodge',
        block: 'game',
        gameModes: ['Training'],
        label: 'Avg Trunk Dodge',
        value: (m) => (m.trainingAvgDodge !== null && m.trainingAvgDodge !== undefined)
            ? `${m.trainingAvgDodge.toFixed(4)}<span class="metric-unit">m</span>`
            : '-'
    },
    {
        id: 'trainingMedianDodge',
        block: 'game',
        gameModes: ['Training'],
        label: 'Median Trunk Dodge',
        value: (m) => (m.trainingMedianDodge !== null && m.trainingMedianDodge !== undefined)
            ? `${m.trainingMedianDodge.toFixed(4)}<span class="metric-unit">m</span>`
            : '-'
    }
];

export const UI = {
    els: {},

    initDOMEvents: () => {
        UI.els = {
            fileInput: document.getElementById('fileInput'),
            uploadSection: document.getElementById('uploadSection'),
            analysisSection: document.getElementById('analysisSection'),
            sidebar: document.getElementById('sidebarNav'),
            metricsContainer: document.getElementById('metricsContainer'),
            posTableBody: document.getElementById('positionTableBody'),
            rotTableBody: document.getElementById('rotationTableBody'),
            frameCounter: document.getElementById('frameCounter'),
            playbackSlider: document.getElementById('playbackSlider'),
            cropStartSlider: document.getElementById('cropStartSlider'),
            cropEndSlider: document.getElementById('cropEndSlider'),
            cropStartVal: document.getElementById('cropStartVal'),
            cropEndVal: document.getElementById('cropEndVal'),
            metricsModal: document.getElementById('metricsModal'),
            refHandRow: document.getElementById('refHandRow'),
            uploadText: document.getElementById('uploadText')
        };

        const { els } = UI;
        els.uploadSection.addEventListener('click', (e) => {
            if (!['INPUT', 'LABEL', 'SPAN'].includes(e.target.tagName)) els.fileInput.click();
        });
        els.uploadSection.addEventListener('dragover', (e) => { e.preventDefault(); els.uploadSection.classList.add('drag-over'); });
        els.uploadSection.addEventListener('dragleave', () => { els.uploadSection.classList.remove('drag-over'); });
        els.uploadSection.addEventListener('drop', (e) => {
            e.preventDefault();
            els.uploadSection.classList.remove('drag-over');
            if (e.dataTransfer.files.length) App.handleFile(e.dataTransfer.files[0]);
        });
        els.fileInput.addEventListener('change', (e) => {
            if (e.target.files.length) App.handleFile(e.target.files[0]);
        });

        document.addEventListener('keydown', (e) => {
            if (AppState.selectedFrameIndex !== null && !AppState.isPlaying) {
                if (e.key === 'ArrowUp') {
                    e.preventDefault();
                    App.selectFrame(Math.max(0, AppState.selectedFrameIndex - 1), true);
                } else if (e.key === 'ArrowDown') {
                    e.preventDefault();
                    App.selectFrame(Math.min(Config.DISPLAY_LIMIT, AppState.selectedFrameIndex + 1), true);
                }
            }
        });

        window.onclick = (e) => { if (e.target == els.metricsModal) UI.closeModal(); };
    },

    setupSidebar: () => {
        UI.els.sidebar.innerHTML = '';
        UI.createNavBtn('Head', 'head', true);
        const handName = AppState.handLabel.replace(/\b\w/g, c => c.toUpperCase());
        UI.createNavBtn(handName, 'hand', false);
        if (UI.els.refHandRow) UI.els.refHandRow.style.display = 'none';
    },

    createNavBtn: (label, target, isActive) => {
        const btn = document.createElement('button');
        btn.className = `nav-button ${isActive ? 'active' : ''}`;
        btn.textContent = label;
        btn.addEventListener('click', () => {
            document.querySelectorAll('.nav-button').forEach(b => b.classList.remove('active'));
            btn.classList.add('active');
            Playback.stopPlay();
            AppState.currentView = target;
            AppState.selectedFrameIndex = null;
            App.updateView();
        });
        UI.els.sidebar.appendChild(btn);
    },

    getAvailableMetricBlocks: () => {
        return METRIC_BLOCKS.filter(b => b.isAvailable());
    },

    setMetricsSlide: (index) => {
        const available = UI.getAvailableMetricBlocks();
        if (index >= 0 && index < available.length) {
            AppState.currentMetricsSlide = index;
            UI.renderMetrics();
        }
    },

    prevMetricsSlide: () => {
        const available = UI.getAvailableMetricBlocks();
        if (available.length <= 1) return;
        AppState.currentMetricsSlide = (AppState.currentMetricsSlide - 1 + available.length) % available.length;
        UI.renderMetrics();
    },

    nextMetricsSlide: () => {
        const available = UI.getAvailableMetricBlocks();
        if (available.length <= 1) return;
        AppState.currentMetricsSlide = (AppState.currentMetricsSlide + 1) % available.length;
        UI.renderMetrics();
    },

    updateFileInfoBadge: () => {
        const badge = document.getElementById('fileInfoBadge');
        if (!badge) return;
        if (!AppState.gameMode && !AppState.difficulty) {
            badge.style.display = 'none';
            return;
        }
        badge.style.display = 'flex';
        const gEl = document.getElementById('badgeGameMode');
        const dEl = document.getElementById('badgeDifficulty');
        const hEl = document.getElementById('badgeHand');

        if (gEl) {
            gEl.textContent = AppState.gameMode || '';
            gEl.style.display = AppState.gameMode ? 'inline-block' : 'none';
        }
        if (dEl) {
            dEl.textContent = AppState.difficulty || '';
            dEl.style.display = AppState.difficulty ? 'inline-block' : 'none';
        }
        if (hEl) {
            hEl.textContent = AppState.handLabel ? AppState.handLabel.toUpperCase() : '';
            hEl.style.display = AppState.handLabel ? 'inline-block' : 'none';
        }
    },

    renderMetrics: (m) => {
        if (m) AppState.lastMetrics = m;
        const data = m || AppState.lastMetrics;
        if (!data || !UI.els.metricsContainer) return;

        const availableBlocks = UI.getAvailableMetricBlocks();
        if (availableBlocks.length === 0) return;

        if (AppState.currentMetricsSlide >= availableBlocks.length) {
            AppState.currentMetricsSlide = 0;
        }

        const currentBlock = availableBlocks[AppState.currentMetricsSlide];
        const blockTitle = typeof currentBlock.title === 'function' ? currentBlock.title() : currentBlock.title;

        const metricsForBlock = METRIC_DEFINITIONS.filter(def => {
            if (def.block !== currentBlock.id) return false;
            if (def.targets && !def.targets.includes(AppState.currentView)) return false;
            if (def.gameModes && AppState.gameMode && !def.gameModes.includes(AppState.gameMode)) return false;
            if (def.visible && !def.visible(data, AppState)) return false;
            return true;
        });

        let cardsHTML = '';
        if (metricsForBlock.length > 0) {
            cardsHTML = metricsForBlock.map(def => {
                const label = typeof def.label === 'function' ? def.label(AppState) : def.label;
                const val = def.value(data, AppState);
                return `<div class="metric-card"><div class="metric-label">${label}</div><div class="metric-value">${val}</div></div>`;
            }).join('');
        } else if (currentBlock.id === 'game') {
            const modeName = AppState.gameMode || 'Game';
            const diffText = AppState.difficulty ? ` (${AppState.difficulty})` : '';
            cardsHTML = `
                <div class="metric-card" style="grid-column: span 2; text-align: center; padding: 0.8rem 0.4rem;">
                    <div class="metric-label">Detected Mode</div>
                    <div class="metric-value" style="color: var(--accent-color); font-size: 0.95rem;">${modeName}${diffText}</div>
                    <div class="metric-unit" style="margin-top: 4px; color: var(--text-muted); font-size: 0.7rem;">
                        No specific metrics configured yet
                    </div>
                </div>
            `;
        } else {
            cardsHTML = `
                <div class="metric-card" style="grid-column: span 2; text-align: center; padding: 0.8rem 0.4rem;">
                    <div class="metric-label">${blockTitle}</div>
                    <div class="metric-value" style="color: var(--text-muted); font-size: 0.8rem;">No metrics available</div>
                </div>
            `;
        }

        const dotsHTML = availableBlocks.map((b, idx) => {
            const bTitle = typeof b.title === 'function' ? b.title() : b.title;
            return `<span class="metrics-slider-dot ${idx === AppState.currentMetricsSlide ? 'active' : ''}" 
                          onclick="UI.setMetricsSlide(${idx})" 
                          title="${bTitle}"></span>`;
        }).join('');

        UI.els.metricsContainer.innerHTML = `
            <div class="metrics-slider-header">
                <button class="metrics-slider-nav-btn" onclick="UI.prevMetricsSlide()" title="Previous">
                    <i class="fas fa-chevron-left"></i>
                </button>
                <div class="metrics-slider-title-wrapper">
                    <span class="metrics-slider-title">${blockTitle}</span>
                    <span class="metrics-slider-counter">${AppState.currentMetricsSlide + 1}/${availableBlocks.length}</span>
                </div>
                <button class="metrics-slider-nav-btn" onclick="UI.nextMetricsSlide()" title="Next">
                    <i class="fas fa-chevron-right"></i>
                </button>
            </div>
            <div class="metrics-grid">
                ${cardsHTML}
            </div>
            <div class="metrics-slider-dots">
                ${dotsHTML}
            </div>
        `;
    },

    renderTables: (prefix) => {
        UI.els.posTableBody.innerHTML = '';
        UI.els.rotTableBody.innerHTML = '';

        const posFrag = document.createDocumentFragment();
        const rotFrag = document.createDocumentFragment();
        const limit = Math.min(AppState.csvData.length, Config.DISPLAY_LIMIT);

        for (let i = 0; i < limit; i++) {
            const row = AppState.csvData[i];
            const f = AppState.allFrames[i];
            const val = (k) => row[k] ? parseFloat(row[k]).toFixed(3) : '-';

            const trP = document.createElement('tr');
            trP.id = `pos-row-${i}`;
            trP.innerHTML = `<td>${f}</td><td>${val(prefix + 'PosX')}</td><td>${val(prefix + 'PosY')}</td><td>${val(prefix + 'PosZ')}</td>`;
            trP.onclick = () => { Playback.pausePlay(); App.selectFrame(i); };
            posFrag.appendChild(trP);

            const trR = document.createElement('tr');
            trR.id = `rot-row-${i}`;
            trR.innerHTML = `<td>${f}</td><td>${val(prefix + 'RotX')}</td><td>${val(prefix + 'RotY')}</td><td>${val(prefix + 'RotZ')}</td>`;
            trR.onclick = () => { Playback.pausePlay(); App.selectFrame(i); };
            rotFrag.appendChild(trR);
        }
        UI.els.posTableBody.appendChild(posFrag);
        UI.els.rotTableBody.appendChild(rotFrag);
    },

    _highlighted: [],

    highlightRow: (index, autoScroll) => {
        UI._highlighted.forEach(tr => tr.classList.remove('selected-row'));
        UI._highlighted = [];
        const pRow = document.getElementById(`pos-row-${index}`);
        const rRow = document.getElementById(`rot-row-${index}`);

        if (pRow) {
            pRow.classList.add('selected-row');
            UI._highlighted.push(pRow);
            if (autoScroll) pRow.scrollIntoView({ block: 'center', behavior: 'auto' });
        }
        if (rRow) {
            rRow.classList.add('selected-row');
            UI._highlighted.push(rRow);
            if (autoScroll) rRow.scrollIntoView({ block: 'center', behavior: 'auto' });
        }
    },

    updatePlaybackSlider: (val, max) => {
        const slider = UI.els.playbackSlider;
        if (parseInt(slider.value) !== val) slider.value = val;
        const pct = (val / max) * 100;
        slider.style.background = `linear-gradient(to right, var(--accent-color) 0%, var(--accent-color) ${pct}%, rgba(255,255,255,0.15) ${pct}%, rgba(255,255,255,0.15) 100%)`;
        UI.els.frameCounter.textContent = AppState.allFrames[val];
    },

    updateTitles: (viewName) => {
        document.getElementById('positionTitle').textContent = `Position (${viewName})`;
        document.getElementById('rotationTitle').textContent = `Rotation (${viewName})`;
    },

    openModal: () => UI.els.metricsModal.style.display = 'block',
    closeModal: () => UI.els.metricsModal.style.display = 'none'
};