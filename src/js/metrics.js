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

    calculateBalloonsMetrics: (dataSlice) => {
        if (!dataSlice || dataSlice.length === 0) return null;

        // Find last valid row with numeric data to prevent issues with trailing empty lines
        let lastValidRow = null;
        for (let i = dataSlice.length - 1; i >= 0; i--) {
            const row = dataSlice[i];
            if (row && (row['TotalGeneratedBalloons'] !== undefined || row['BalloonsHit'] !== undefined)) {
                if (row['TotalGeneratedBalloons'] !== '' || row['BalloonsHit'] !== '') {
                    lastValidRow = row;
                    break;
                }
            }
        }
        if (!lastValidRow) return null;

        const totalBalloons = parseInt(lastValidRow['TotalGeneratedBalloons'], 10) || 0;
        const hits = parseInt(lastValidRow['BalloonsHit'], 10) || 0;
        const misses = parseInt(lastValidRow['BalloonsMissed'], 10) || 0;
        const validBalloons = hits + misses;
        const hitRate = validBalloons > 0 ? (hits / validBalloons) * 100 : 0;

        const reloads = [];
        for (let i = 0; i < dataSlice.length; i++) {
            const val = parseFloat(dataSlice[i]['TimeToReload']);
            if (!isNaN(val) && val > 0) {
                reloads.push(val);
            }
        }

        let avgReload = null;
        let medianReload = null;
        let stdReload = null;

        if (reloads.length > 0) {
            const sum = reloads.reduce((acc, v) => acc + v, 0);
            avgReload = sum / reloads.length;

            const sorted = [...reloads].sort((a, b) => a - b);
            const mid = Math.floor(sorted.length / 2);
            medianReload = (sorted.length % 2 !== 0)
                ? sorted[mid]
                : (sorted[mid - 1] + sorted[mid]) / 2;

            if (reloads.length > 1) {
                const variance = reloads.reduce((acc, v) => acc + Math.pow(v - avgReload, 2), 0) / (reloads.length - 1);
                stdReload = Math.sqrt(variance);
            } else {
                stdReload = 0;
            }
        }

        const objectiveCompleted = dataSlice.some(r => parseInt(r['ObjectiveCompleted'], 10) === 1);

        return {
            balloonsReal: totalBalloons,
            balloonsValid: validBalloons,
            balloonsTotal: totalBalloons,
            balloonsHit: hits,
            balloonsMissed: misses,
            balloonsHitRate: hitRate,
            balloonsAvgReload: avgReload,
            balloonsMedianReload: medianReload,
            balloonsStdReload: stdReload,
            balloonsObjective: objectiveCompleted,
            balloonsReloadCount: reloads.length
        };
    },

    calculateRingsMetrics: (dataSlice) => {
        if (!dataSlice || dataSlice.length === 0) return null;

        let lastValidRow = null;
        for (let i = dataSlice.length - 1; i >= 0; i--) {
            const row = dataSlice[i];
            if (row && (row['TotalGeneratedRings'] !== undefined || row['RingsHit'] !== undefined)) {
                if (row['TotalGeneratedRings'] !== '' || row['RingsHit'] !== '') {
                    lastValidRow = row;
                    break;
                }
            }
        }
        if (!lastValidRow) return null;

        const totalRings = parseInt(lastValidRow['TotalGeneratedRings'], 10) || 0;
        const hits = parseInt(lastValidRow['RingsHit'], 10) || 0;
        const misses = parseInt(lastValidRow['RingsMissed'], 10) || 0;
        const validRings = hits + misses;
        const hitRate = validRings > 0 ? (hits / validRings) * 100 : 0;

        // Filter all RingImpactOffset > 0
        const offsets = [];
        for (let i = 0; i < dataSlice.length; i++) {
            const val = parseFloat(dataSlice[i]['RingImpactOffset']);
            if (!isNaN(val) && val > 0) {
                offsets.push(val);
            }
        }

        let avgOffset = null;
        let medianOffset = null;
        let stdOffset = null;

        if (offsets.length > 0) {
            const sum = offsets.reduce((acc, v) => acc + v, 0);
            avgOffset = sum / offsets.length;

            const sorted = [...offsets].sort((a, b) => a - b);
            const mid = Math.floor(sorted.length / 2);
            medianOffset = (sorted.length % 2 !== 0)
                ? sorted[mid]
                : (sorted[mid - 1] + sorted[mid]) / 2;

            if (offsets.length > 1) {
                const variance = offsets.reduce((acc, v) => acc + Math.pow(v - avgOffset, 2), 0) / (offsets.length - 1);
                stdOffset = Math.sqrt(variance);
            } else {
                stdOffset = 0;
            }
        }

        const objectiveCompleted = dataSlice.some(r => parseInt(r['ObjectiveCompleted'], 10) === 1);

        return {
            ringsReal: totalRings,
            ringsValid: validRings,
            ringsHit: hits,
            ringsMissed: misses,
            ringsHitRate: hitRate,
            ringsAvgOffset: avgOffset,
            ringsMedianOffset: medianOffset,
            ringsStdOffset: stdOffset,
            ringsObjective: objectiveCompleted,
            ringsImpactCount: offsets.length
        };
    },

    calculateRingCatchMetrics: (dataSlice) => {
        if (!dataSlice || dataSlice.length === 0) return null;

        let lastValidRow = null;
        for (let i = dataSlice.length - 1; i >= 0; i--) {
            const row = dataSlice[i];
            if (row && (row['TotalGeneratedRings'] !== undefined || row['RingsHit'] !== undefined)) {
                if (row['TotalGeneratedRings'] !== '' || row['RingsHit'] !== '') {
                    lastValidRow = row;
                    break;
                }
            }
        }
        if (!lastValidRow) return null;

        const totalRings = parseInt(lastValidRow['TotalGeneratedRings'], 10) || 0;
        const hits = parseInt(lastValidRow['RingsHit'], 10) || 0;
        const misses = parseInt(lastValidRow['RingsMissed'], 10) || 0;
        const validRings = hits + misses;
        const hitRate = validRings > 0 ? (hits / validRings) * 100 : 0;

        const distances = [];
        const heights = [];

        for (let i = 0; i < dataSlice.length; i++) {
            const row = dataSlice[i];
            const dVal = parseFloat(row['CatchDistance']);
            if (!isNaN(dVal) && dVal > 0) {
                distances.push(dVal);
            }
            const hVal = parseFloat(row['CatchHeight']);
            if (!isNaN(hVal) && hVal > 0) {
                heights.push(hVal);
            }
        }

        let avgDist = null;
        let medianDist = null;
        let stdDist = null;

        if (distances.length > 0) {
            const sumD = distances.reduce((acc, v) => acc + v, 0);
            avgDist = sumD / distances.length;

            const sortedD = [...distances].sort((a, b) => a - b);
            const midD = Math.floor(sortedD.length / 2);
            medianDist = (sortedD.length % 2 !== 0)
                ? sortedD[midD]
                : (sortedD[midD - 1] + sortedD[midD]) / 2;

            if (distances.length > 1) {
                const varD = distances.reduce((acc, v) => acc + Math.pow(v - avgDist, 2), 0) / (distances.length - 1);
                stdDist = Math.sqrt(varD);
            } else {
                stdDist = 0;
            }
        }

        let avgH = null;
        let medianH = null;

        if (heights.length > 0) {
            const sumH = heights.reduce((acc, v) => acc + v, 0);
            avgH = sumH / heights.length;

            const sortedH = [...heights].sort((a, b) => a - b);
            const midH = Math.floor(sortedH.length / 2);
            medianH = (sortedH.length % 2 !== 0)
                ? sortedH[midH]
                : (sortedH[midH - 1] + sortedH[midH]) / 2;
        }

        const objectiveCompleted = dataSlice.some(r => parseInt(r['ObjectiveCompleted'], 10) === 1);

        return {
            rcReal: totalRings,
            rcValid: validRings,
            rcHit: hits,
            rcMissed: misses,
            rcHitRate: hitRate,
            rcAvgDistance: avgDist,
            rcMedianDistance: medianDist,
            rcStdDistance: stdDist,
            rcAvgHeight: avgH,
            rcMedianHeight: medianH,
            rcObjective: objectiveCompleted,
            rcCatchCount: distances.length
        };
    },

    calculateTrainingMetrics: (dataSlice) => {
        if (!dataSlice || dataSlice.length === 0) return null;

        let lastValidRow = null;
        for (let i = dataSlice.length - 1; i >= 0; i--) {
            const row = dataSlice[i];
            if (row && (row['TotalParries'] !== undefined || row['TotalHitsReceived'] !== undefined || row['DodgeDistance'] !== undefined)) {
                if (row['TotalParries'] !== '' || row['TotalHitsReceived'] !== '' || row['DodgeDistance'] !== '') {
                    lastValidRow = row;
                    break;
                }
            }
        }
        if (!lastValidRow) return null;

        const parries = lastValidRow['TotalParries'] !== undefined && lastValidRow['TotalParries'] !== ''
            ? (parseInt(lastValidRow['TotalParries'], 10) || 0)
            : dataSlice.filter(r => parseInt(r['ParryEvent'], 10) === 1).length;

        const hitsReceived = lastValidRow['TotalHitsReceived'] !== undefined && lastValidRow['TotalHitsReceived'] !== ''
            ? (parseInt(lastValidRow['TotalHitsReceived'], 10) || 0)
            : dataSlice.filter(r => parseInt(r['HitReceivedEvent'], 10) === 1).length;

        const totalInteractions = parries + hitsReceived;

        let defenseRatio = 100.0;
        if (lastValidRow['DefenseRatio'] !== undefined && lastValidRow['DefenseRatio'] !== '') {
            const parsedRatio = parseFloat(lastValidRow['DefenseRatio']);
            defenseRatio = isNaN(parsedRatio) ? 100.0 : parsedRatio;
        } else if (totalInteractions > 0) {
            defenseRatio = (parries / totalInteractions) * 100;
        }

        const dodges = [];
        for (let i = 0; i < dataSlice.length; i++) {
            const val = parseFloat(dataSlice[i]['DodgeDistance']);
            if (!isNaN(val) && val >= 0) {
                dodges.push(val);
            }
        }

        let maxDodge = 0;
        let avgDodge = 0;
        let medianDodge = 0;

        if (dodges.length > 0) {
            maxDodge = Math.max(...dodges);
            const sumD = dodges.reduce((acc, v) => acc + v, 0);
            avgDodge = sumD / dodges.length;

            const sortedD = [...dodges].sort((a, b) => a - b);
            const midD = Math.floor(sortedD.length / 2);
            medianDodge = (sortedD.length % 2 !== 0)
                ? sortedD[midD]
                : (sortedD[midD - 1] + sortedD[midD]) / 2;
        }

        return {
            trainingParries: parries,
            trainingHitsReceived: hitsReceived,
            trainingInteractions: totalInteractions,
            trainingDefenseRatio: defenseRatio,
            trainingMaxDodge: maxDodge,
            trainingAvgDodge: avgDodge,
            trainingMedianDodge: medianDodge
        };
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

        let gameMetrics = {};
        if (AppState.gameMode === 'Balloons' || (dataSlice[0] && dataSlice[0]['TotalGeneratedBalloons'] !== undefined)) {
            const bMetrics = MetricsEngine.calculateBalloonsMetrics(dataSlice);
            if (bMetrics) {
                gameMetrics = { ...gameMetrics, ...bMetrics };
            }
        } else if (AppState.gameMode === 'RingCatch' || (dataSlice[0] && dataSlice[0]['CatchDistance'] !== undefined)) {
            const rcMetrics = MetricsEngine.calculateRingCatchMetrics(dataSlice);
            if (rcMetrics) {
                gameMetrics = { ...gameMetrics, ...rcMetrics };
            }
        } else if (AppState.gameMode === 'Rings' || (dataSlice[0] && dataSlice[0]['TotalGeneratedRings'] !== undefined)) {
            const rMetrics = MetricsEngine.calculateRingsMetrics(dataSlice);
            if (rMetrics) {
                gameMetrics = { ...gameMetrics, ...rMetrics };
            }
        } else if (AppState.gameMode === 'Training' || (dataSlice[0] && (dataSlice[0]['TotalParries'] !== undefined || dataSlice[0]['DodgeDistance'] !== undefined))) {
            const tMetrics = MetricsEngine.calculateTrainingMetrics(dataSlice);
            if (tMetrics) {
                gameMetrics = { ...gameMetrics, ...tMetrics };
            }
        }

        return {
            ...volMetrics,
            avgVelocity: velMetrics.avgVelocity,
            tortuosity,
            velPeaks,
            headDisp: headDist,
            compRatio,
            monoHandDist,
            ...gameMetrics
        };
    }
};