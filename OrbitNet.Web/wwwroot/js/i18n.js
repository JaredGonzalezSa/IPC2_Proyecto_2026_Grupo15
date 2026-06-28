const translations = {
    es: {},
    en: {}
};

function cambiarIdioma(lang) {
    localStorage.setItem('orbitnet_lang', lang);

    const elementos = document.querySelectorAll('[data-i18n]');

    elementos.forEach(el => {
        const clave = el.getAttribute('data-i18n');

        if (translations[lang] && translations[lang][clave]) {
            el.innerHTML = translations[lang][clave];
        }
    });
}

document.addEventListener('DOMContentLoaded', () => {
    const idiomaGuardado = localStorage.getItem('orbitnet_lang') || 'es';
    cambiarIdioma(idiomaGuardado);
});