export const MathUtils = {
    euclideanDist: (p1, p2) => {
        return Math.sqrt(
            Math.pow(p2.x - p1.x, 2) +
            Math.pow(p2.y - p1.y, 2) +
            Math.pow(p2.z - p1.z, 2)
        );
    },

    calculatePathLength: (positions) => {
        let dist = 0;
        for (let i = 1; i < positions.length; i++) {
            const d = MathUtils.euclideanDist(positions[i - 1], positions[i]);
            dist += d;
        }
        return dist;
    }
};