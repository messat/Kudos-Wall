
window.kudosConfettiCelebrate = () => {

    let kudosAudio;
    var count = 200;
    var defaults = {
        origin: { y: 0.7 }
    };

    function fire(particleRatio, opts) {
        confetti({
            ...defaults,
            ...opts,
            particleCount: Math.floor(count * particleRatio)
        });
    }

    fire(0.25, {
        spread: 26,
        startVelocity: 55,
    });
    fire(0.2, {
        spread: 60,
    });
    fire(0.35, {
        spread: 100,
        decay: 0.91,
        scalar: 0.8
    });
    fire(0.1, {
        spread: 120,
        startVelocity: 25,
        decay: 0.92,
        scalar: 1.2
    });
    fire(0.1, {
        spread: 120,
        startVelocity: 45,
    });

    // Audio (create once, reuse)
    if (!kudosAudio) {
        kudosAudio = new Audio("/audio/crowd-cheer-and-applause.mp3");
        kudosAudio.volume = 0.6; // 0.0 to 1.0
    }

    // restart sound if user clicks quickly twice
    kudosAudio.currentTime = 0;

    // play() returns a promise; catch to avoid console warnings
    kudosAudio.play().catch(() => { /* ignored (autoplay policy etc.) */ });
}

