$(document).ready(function () {
    var mapElement = document.getElementById('map');
    if (!mapElement) return;

    var defaultLat = 53.243562;
    var defaultLng = 34.363407;

    function parseCoord(val) {
        if (!val) return NaN;
        return parseFloat(val.replace(',', '.'));
    }

    var initLat = parseCoord($('#latInput').val());
    var initLng = parseCoord($('#lngInput').val());

    var centerLat = !isNaN(initLat) ? initLat : defaultLat;
    var centerLng = !isNaN(initLng) ? initLng : defaultLng;
    var zoom = !isNaN(initLat) ? 16 : 12;

    var map = L.map('map', {
        attributionControl: false 
    }).setView([centerLat, centerLng], zoom);

    L.control.attribution({
        prefix: false
    }).addTo(map);

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
        attribution: '&copy; OpenStreetMap contributors' 
    }).addTo(map);

    var marker;

    if (!isNaN(initLat) && !isNaN(initLng)) {
        addOrUpdateMarker(initLat, initLng);
    }

    function addOrUpdateMarker(lat, lng) {
        if (marker) {
            marker.setLatLng([lat, lng]);
        } else {
            marker = L.marker([lat, lng], { draggable: true }).addTo(map);

            marker.on('dragend', function (e) {
                var position = marker.getLatLng();
                updateInputs(position.lat, position.lng);
            });
        }
    }

    function updateInputs(lat, lng) {
        $('#latInput').val(lat.toFixed(6).replace('.', ','));
        $('#lngInput').val(lng.toFixed(6).replace('.', ','));
    }

    map.on('click', function (e) {
        addOrUpdateMarker(e.latlng.lat, e.latlng.lng);
        updateInputs(e.latlng.lat, e.latlng.lng);
    });

    $('.geo-input').on('change keyup', function () {
        if ($(this).is(":focus")) {
            var lat = parseCoord($('#latInput').val());
            var lng = parseCoord($('#lngInput').val());

            if (!isNaN(lat) && !isNaN(lng)) {
                addOrUpdateMarker(lat, lng);
                map.panTo([lat, lng]);
            }
        }
    });
});