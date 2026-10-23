import { Config, AppState } from './state.js';
import { MathUtils } from './math.js';

export const MetricsEngine = {
    extractPositions: (dataSlice, prefix) => {
        return dataSlice.map(row => {
            const x = parseFloat(row[`${prefix}PosX`]);
            const y = parseFloat(row[`${prefix}PosY`]);
            const z = parseFloat(row[`${prefix}PosZ`]);
            const t = parseFloat(row['Time']);
            return (isNaN(x) || isNaN(y) || isNaN(z)) ? null : { x, y, z, t };
        }).filter(p => p !== null);
    },

    calculateVolume: (positions) => {
        if (positions.length === 0) return { volume: 0, xRange: 0, yRange: 0, zRange: 0 };
        const xV = positions.map(p => p.x);
        const yV = positions.map(p => p.y);
        const zV = positions.map(p => p.z);
        const xRange = Math.max(...xV) - Math.min(...xV);
        const yRange = Math.max(...yV) - Math.min(...yV);
        const zRange = Math.max(...zV) - Math.min(...zV);
        return { volume: xRange * yRange * zRange, xRange, yRange, zRange };
    },

    calculateVelocityData: (positions, times) => {
        let pathDist = 0;
        let velocities = [];
        for (let i = 1; i < positions.length; i++) {
            const d = MathUtils.euclideanDist(positions[i - 1], positions[i]);
            pathDist += d;
            const dt = times[i] - times[i - 1];
            velocities.push(dt > 0 ? d / dt : 0);
        }
        const totalTime = times[times.length - 1] - times[0];
        const avgVelocity = totalTime > 0 ? pathDist / totalTime : 0;
        return { avgVelocity, velocities };
    },

    calculateTortuosity: (positions) => {
        const n = positions.length;
        if (n < 2) return 1.0;

        const win = Config.TORTUOSITY_WINDOW_S;
        const minChord = Config.TORTUOSITY_MIN_CHORD;

        const cumArc = new Array(n).fill(0);
        for (let k = 1; k < n; k++) {
            cumArc[k] = cumArc[k - 1] + MathUtils.euclideanDist(positions[k - 1], positions[k]);
        }

        const ratios = [];
        let j = 0;
        for (let i = 0; i < n; i++) {
            if (j < i) j = i;
            while (j < n && positions[j].t - positions[i].t < win) j++;
            if (j >= n) break;

            const chord = MathUtils.euclideanDist(positions[i], positions[j]);
            if (chord < minChord) continue;

            ratios.push((cumArc[j] - cumArc[i]) / chord);
        }

        if (ratios.length === 0) return 1.0;
        ratios.sort((a, b) => a - b);
        const mid = ratios.length >> 1;
        return ratios.length % 2 ? ratios[mid] : (ratios[mid - 1] + ratios[mid]) / 2;
    },

    calculateVelocityPeaks: (velocities) => {
        let smoothVel = [];
        const neighbor = Config.VELOCITY_SMOOTHING;

        for (let i = 0; i < velocities.length; i++) {
            let sum = 0, count = 0;
            for (let j = Math.max(0, i - neighbor); j <= Math.min(velocities.length - 1, i + neighbor); j++) {
                sum += velocities[j];
                count++;
            }
            smoothVel.push(sum / count);
        }

        let peaks = 0;
        const threshold = Math.max(...smoothVel) * 0.05;
        for (let i = 1; i < smoothVel.length - 1; i++) {
            if (smoothVel[i] > smoothVel[i - 1] && smoothVel[i] > smoothVel[i + 1] && smoothVel[i] > threshold) {
                peaks++;
            }
        }
        return peaks;
    },

    computeAll: (dataSlice, prefix) => {
        const positions = MetricsEngine.extractPositions(dataSlice, prefix);
        const times = dataSlice.map(row => parseFloat(row['Time']));

        if (positions.length < 5) return null;

        const volMetrics = MetricsEngine.calculateVolume(positions);
        const velMetrics = MetricsEngine.calculateVelocityData(positions, times);
        const velPeaks = MetricsEngine.calculateVelocityPeaks(velMetrics.velocities);
        const isHead = prefix === 'Head';
        const tortuosity = isHead ? null : MetricsEngine.calculateTortuosity(positions);

        const headPos = MetricsEngine.extractPositions(dataSlice, 'Head');
        const refHandPos = MetricsEngine.extractPositions(dataSlice, AppState.activeHand);

        const headDist = MathUtils.calculatePathLength(headPos);
        const effectorDist = MathUtils.calculatePathLength(refHandPos);
        const monoHandDist = effectorDist;

        const headZ = headPos.map(p => p.z);
        const handZ = refHandPos.map(p => p.z);
        const headZRange = Math.max(...headZ) - Math.min(...headZ);
        const handZRange = Math.max(...handZ) - Math.min(...handZ);
        const compRatio = handZRange > 0 ? (headZRange / handZRange) * 100 : 0;

        return {
            ...volMetrics,
            avgVelocity: velMetrics.avgVelocity,
            tortuosity,
            velPeaks,
            headDisp: headDist,
            compRatio,
            monoHandDist
        };
    }
};