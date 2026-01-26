// Fullscreen API helper functions for Eric's World calendar

/**
 * Enters fullscreen mode for the specified element
 * @param {string} elementId - ID of the element to make fullscreen
 */
window.enterFullscreen = function(elementId) {
    const element = document.getElementById(elementId);

    if (!element) {
        console.error('Element not found:', elementId);
        return;
    }

    // Use the appropriate fullscreen API based on browser
    if (element.requestFullscreen) {
        element.requestFullscreen();
    } else if (element.webkitRequestFullscreen) { // Safari
        element.webkitRequestFullscreen();
    } else if (element.msRequestFullscreen) { // IE11
        element.msRequestFullscreen();
    } else if (element.mozRequestFullScreen) { // Firefox
        element.mozRequestFullScreen();
    } else {
        console.error('Fullscreen API not supported');
    }
};

/**
 * Exits fullscreen mode
 */
window.exitFullscreen = function() {
    if (document.exitFullscreen) {
        document.exitFullscreen();
    } else if (document.webkitExitFullscreen) { // Safari
        document.webkitExitFullscreen();
    } else if (document.msExitFullscreen) { // IE11
        document.msExitFullscreen();
    } else if (document.mozCancelFullScreen) { // Firefox
        document.mozCancelFullScreen();
    }
};

/**
 * Check if currently in fullscreen mode
 * @returns {boolean} True if in fullscreen
 */
window.isFullscreen = function() {
    return !!(
        document.fullscreenElement ||
        document.webkitFullscreenElement ||
        document.msFullscreenElement ||
        document.mozFullScreenElement
    );
};

// Listen for fullscreen changes (user pressing ESC key)
document.addEventListener('fullscreenchange', handleFullscreenChange);
document.addEventListener('webkitfullscreenchange', handleFullscreenChange);
document.addEventListener('mozfullscreenchange', handleFullscreenChange);
document.addEventListener('MSFullscreenChange', handleFullscreenChange);

function handleFullscreenChange() {
    const isNowFullscreen = window.isFullscreen();
    console.log('Fullscreen state changed:', isNowFullscreen);

    // Notify Blazor component if needed
    // This allows the component to update its state when user exits fullscreen with ESC
    if (!isNowFullscreen) {
        // Component will handle state update
    }
}
