export const Config = {
    TORTUOSITY_WINDOW_S: 0.5,    // seconds
    TORTUOSITY_MIN_CHORD: 0.02,  // metres moved within the window to count it
    DISPLAY_LIMIT: 1500,
    VELOCITY_SMOOTHING: 2,
    PLAYBACK_RATE: 1, // 1 = real time, 2 = double speed...
    COLORS: {
        X: '#ef4444',
        Y: '#22c55e',
        Z: '#3b82f6',
        TRAJECTORY: 'rgba(37, 99, 235, 0.2)'
    }
};

export const AppState = {
    csvData: [],
    allFrames: [],
    times: [], // seconds relative to the first sample
    currentView: 'head',
    activeHand: 'RightHand',
    handLabel: 'right hand',

    subjectId: null, // e.g. 'S06'
    gameMode: null, // e.g. 'Balloons', 'Rings', 'RingCatch', 'Training'
    difficulty: null,
    fileName: '',
    currentMetricsSlide: 0,
    lastMetrics: null,

    isPlaying: false,
    playRafId: null,
    selectedFrameIndex: null,

    cropStartIndex: 0,
    cropEndIndex: 0,

    currentPlane: 'xy',
    is3DViewActive: false,
    polarChartInstance: null,
    timeChartMode: 'xyz'
};
