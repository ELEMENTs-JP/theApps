export function isSpeechSupported() {
    return typeof window !== 'undefined' && 'speechSynthesis' in window;
}

export function startSpeech(text, lang, dotNetRef) {
    if (!isSpeechSupported()) {
        dotNetRef?.invokeMethodAsync('OnSpeechEndedAsync');
        return;
    }

    window.speechSynthesis.cancel();

    const utterance = new SpeechSynthesisUtterance(text);
    utterance.lang = lang || 'de-DE';

    const notifyEnded = () => {
        dotNetRef?.invokeMethodAsync('OnSpeechEndedAsync');
    };

    utterance.onend = notifyEnded;
    utterance.onerror = notifyEnded;

    window.speechSynthesis.speak(utterance);
}

export function pauseSpeech() {
    if (isSpeechSupported() && window.speechSynthesis.speaking && !window.speechSynthesis.paused) {
        window.speechSynthesis.pause();
    }
}

export function resumeSpeech() {
    if (isSpeechSupported() && window.speechSynthesis.paused) {
        window.speechSynthesis.resume();
    }
}

export function stopSpeech() {
    if (isSpeechSupported()) {
        window.speechSynthesis.cancel();
    }
}