import { Config, AppState } from './state.js';
import { App } from './app.js';
import { UI } from './ui.js';
import { Playback } from './playback.js';
import { Charts } from './charts.js';

window.App = App;
window.UI = UI;
window.Playback = Playback;
window.Charts = Charts;

document.addEventListener('DOMContentLoaded', () => {
    App.init();
});