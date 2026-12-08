// purrfect-match.js -> calcula la compatibilidad entre adoptante y gato
window.addEventListener('load', function () {
    var $ = function (id) { return document.getElementById(id); };

    $('navToggle').addEventListener('click', function () {
        document.querySelector('.nav-menu').classList.toggle('abierto');
    });

    $('matchForm').addEventListener('submit', function (e) {
        e.preventDefault();
        var gato = $('gatoCandidato').selectedOptions[0];
        var horas = Number($('horasFuera').value);
        if ($('horasFuera').value === '' || horas < 0 || horas > 24) {
            $('estadoMatch').textContent = 'Escribe las horas fuera de casa (0 a 24).';
            return;
        }
        var puntos = 100, avisos = [];
        function restar(n, texto) { puntos -= n; avisos.push(texto); }

        var dif = Math.abs(Number(gato.dataset.energia) - Number($('energiaDeseada').value));
        if (dif) restar(dif * 10, 'Su energía difiere de la que buscas.');
        if (horas > 8 && gato.dataset.soledad !== 'Alta') restar(gato.dataset.soledad === 'Baja' ? 25 : 15, 'Pasaría demasiado tiempo solo.');
        if ($('tipoVivienda').value === 'parcial') restar(10, 'Conviene proteger el patio con malla.');
        if ($('tipoVivienda').value === 'sin_proteccion') restar(25, 'La vivienda necesita mallas de protección.');
        if (!$('expGatos').checked) restar(5, 'Sin experiencia previa con gatos.');
        if ($('hayNinos').checked && gato.dataset.ninos === '0') restar(20, 'No se recomienda con niños.');
        if ($('hayMascotas').checked && gato.dataset.mascotas === '0') restar(20, 'No se recomienda con otras mascotas.');

        puntos = Math.max(0, puntos);
        $('porcentajeMatch').textContent = puntos + '%';
        $('barraMatch').style.width = puntos + '%';
        $('detalleMatch').textContent = avisos.join(' ') || '¡Combinación ideal!';
        try {
            localStorage.setItem('mishi_preferencia_match', JSON.stringify({ gato: gato.value, puntos: puntos }));
            $('estadoMatch').textContent = 'Preferencia guardada en este navegador.';
        } catch (_) {
            $('estadoMatch').textContent = 'Resultado calculado, pero no se pudo guardar.';
        }
    });
});
