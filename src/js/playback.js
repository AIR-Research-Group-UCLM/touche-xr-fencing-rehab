import { Config, AppState } from './state.js';
import { App } from './app.js';

export const Playback = {
    // Wall-clock reference used to map real elapsed time to session time
    _wallStart: 0,
    _sessionStart: 0,
    _lastIdx: -1,

    togglePlay: () => {
        if (AppState.isPlaying) {
            Playback.pausePlay();
            return;
        }

        const playBtn = document.getElementById('playBtn');
        const stopBtn = document.getElementById('stopBtn');
        playBtn.innerHTML = '<i class="fas fa-pause"></i>';
        playBtn.style.background = '#eab308';
        stopBtn.style.display = 'flex';
        AppState.isPlaying = true;

        let startIdx = AppState.selectedFrameIndex !== null ? AppState.selectedFrameIndex : AppState.cropStartIndex;
        if (startIdx < AppState.cropStartIndex || startIdx >= AppState.cropEndIndex) startIdx = AppState.cropStartIndex;

        Playback._restartFrom(startIdx);
        App.selectFrame(startIdx, true);
        Playback._lastIdx = startIdx;
        AppState.playRafId = requestAnimationFrame(Playback._tick);
    },

    _restartFrom: (idx) => {
        Playback._wallStart = performance.now();
        Playback._sessionStart = AppState.times[idx];
    },

    _tick: (now) => {
        if (!AppState.isPlaying) return;

        const times = AppState.times;
        const startIdx = AppState.cropStartIndex;
        const endIdx = AppState.cropEndIndex;

        const target = Playback._sessionStart + ((now - Playback._wallStart) / 1000) * Config.PLAYBACK_RATE;

        if (target > times[endIdx]) {
            Playback._restartFrom(startIdx);
            Playback._lastIdx = startIdx;
            App.selectFrame(startIdx, true);
            AppState.playRafId = requestAnimationFrame(Playback._tick);
            return;
        }

        const idx = Playback._findIndex(target, startIdx, endIdx);
        if (idx !== Playback._lastIdx) {
            Playback._lastIdx = idx;
            App.selectFrame(idx, true);
        }

        AppState.playRafId = requestAnimationFrame(Playback._tick);
    },

    _findIndex: (t, lo, hi) => {
        const times = AppState.times;
        while (lo < hi) {
            const mid = (lo + hi + 1) >> 1;
            if (times[mid] <= t) lo = mid;
            else hi = mid - 1;
        }
        return lo;
    },

    pausePlay: () => {
        if (AppState.playRafId !== null) cancelAnimationFrame(AppState.playRafId);
        AppState.playRafId = null;
        AppState.isPlaying = false;
        const playBtn = document.getElementById('playBtn');
        playBtn.innerHTML = '<i class="fas fa-play"></i>';
        playBtn.style.background = 'var(--primary-color)';
    },

    stopPlay: () => {
        Playback.pausePlay();
        const stopBtn = document.getElementById('stopBtn');
        stopBtn.style.display = 'none';
    },

    manualSeek: (val) => {
        Playback.pausePlay();
        App.selectFrame(parseInt(val), true);
    }
};