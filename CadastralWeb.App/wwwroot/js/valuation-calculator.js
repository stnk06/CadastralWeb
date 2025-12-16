$(document).ready(function () {
    function calculateValue() {
        if (!$('#autoValuationCheck').is(':checked')) {
            $('#calcValue').text('-');
            return;
        }

        let area = parseFloat($('#areaInput').val()) || 0;
        let wear = parseFloat($('#wearInput').val()) || 0;
        let typeText = $('#typeSelect option:selected').text().toLowerCase();

        let baseRate = 50000;
        let typeCoeff = 1.0; 

        if (typeText.includes("земельный участок")) {
            typeCoeff = 0.1; 
        }
        else if (typeText.includes("торговое") || typeText.includes("нежилое") || typeText.includes("складское")) {
            typeCoeff = 1.5;
        }
        else if (typeText.includes("гараж") || typeText.includes("машино-место")) {
            typeCoeff = 0.6; 
        }
        else if (typeText.includes("незавершенного")) {
            typeCoeff = 0.5; 
        }

        let wearCoeff = 1.0 - (wear / 100);
        if (wearCoeff < 0.1) wearCoeff = 0.1;

        let total = area * baseRate * typeCoeff * wearCoeff;

        $('#calcValue').text(new Intl.NumberFormat('ru-RU', { style: 'currency', currency: 'RUB' }).format(total));
    }

    $('#areaInput, #wearInput, #typeSelect, #autoValuationCheck').on('change input', calculateValue);

    calculateValue();
});