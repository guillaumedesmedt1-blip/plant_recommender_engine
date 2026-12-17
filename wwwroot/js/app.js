// Retrieve HTML elements
const form = document.getElementById("plant-form");
const results = document.getElementById("results");
const statusText = document.getElementById("status");
const submitButton = form.querySelector("button");


// Convert input values to numbers
function getNumber(id) {
    const value = document.getElementById(id).value;

    return value === "" ? null : Number(value);
}


// Convert input values to nullable booleans
function getBoolean(id) {
    const value = document.getElementById(id).value;

    if (value === "true") {
        return true;
    }

    if (value === "false") {
        return false;
    }

    return null;
}


// Handle form submission
form.addEventListener("submit", async function (event) {

    event.preventDefault();

    // Create user profile
    const profile = {
        availableLux: getNumber("lux"),
        temperature: getNumber("temperature"),
        humidity: getNumber("humidity"),
        preferredWateringDays: getNumber("watering"),
        hasCat: getBoolean("cat"),
        hasDog: getBoolean("dog")
    };

    // Clear previous results
    results.replaceChildren();

    // Display loading message
    statusText.textContent = "Finding your perfect plants...";
    submitButton.disabled = true;

    try {

        // Send POST request to the API
        const response = await fetch(
            "/api/recommendations/personalized?topN=5",
            {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(profile)
            }
        );

        // Handle HTTP errors
        if (!response.ok) {

            if (response.status === 400) {
                throw new Error(
                    "Please provide valid values and at least one preference for light, watering or humidity."
                );
            }

            throw new Error(
                `Request failed: ${response.status}`
            );
        }

        // Convert JSON response to JavaScript objects
        const recommendations = await response.json();

        // Display recommendations
        displayRecommendations(recommendations);

    } catch (error) {

        statusText.textContent = error.message;

    } finally {

        submitButton.disabled = false;
    }
});


// Display plant recommendations
function displayRecommendations(recommendations) {

    results.replaceChildren();

    // Handle empty results
    if (recommendations.length === 0) {

        statusText.textContent =
            "No suitable plants found. Try adjusting your preferences.";

        return;
    }

    statusText.textContent =
        `${recommendations.length} recommendations found.`;

    // Create a card for every recommended plant
recommendations.forEach(recommendation => {

    const plant = recommendation.plant;

    const score = (
        recommendation.matchScore * 100
    ).toFixed(1);

    // Create plant card
    const card = document.createElement("article");
    card.className = "plant-card";

    // Optional plant image
    if (plant.imageUrl && plant.imageUrl.trim() !== "") {
        const image = document.createElement("img");
        image.className = "plant-image";
        image.src = plant.imageUrl;
        image.alt = plant.commonName || plant.scientificName;

        image.addEventListener("error", function () {
            image.remove();
        });

        card.appendChild(image);
    }
    // Common name
    const title = document.createElement("h3");
    title.textContent =
        plant.commonName || plant.scientificName;
    // Scientific name
    const scientificName = document.createElement("p");
    scientificName.className = "scientific-name";
    scientificName.textContent = plant.scientificName;

    // Match score
    const matchScore = document.createElement("p");
    matchScore.className = "match-score";
    matchScore.textContent = `${score}% match`;

    // Match score bar
    const scoreBar = document.createElement("div");
    scoreBar.className = "score-bar";

    const scoreFill = document.createElement("div");
    scoreFill.className = "score-fill";
    scoreFill.style.width = `${score}%`;

    scoreBar.appendChild(scoreFill);

    // Plant characteristics
    const details = document.createElement("div");

    const properties = [
        `Light: ${plant.lightRequirement}`,
        `Light range: ${plant.minLux} - ${plant.maxLux} lux`,
        `Watering: every ${plant.wateringFrequencyDays} days`,
        `Temperature: ${plant.minTemperature} - ${plant.maxTemperature} °C`,
        `Ideal humidity: ${plant.idealHumidity}%`,
        `Toxic to cats: ${formatToxicity(plant.isToxicToCats)}`,
        `Toxic to dogs: ${formatToxicity(plant.isToxicToDogs)}`,
        `Toxicity status: ${plant.toxicityStatus}`,
        `Care confidence: ${plant.careConfidence}`
    ];

    properties.forEach(property => {
        const paragraph = document.createElement("p");
        paragraph.textContent = property;
        details.appendChild(paragraph);
    });

    card.append(
        title,
        scientificName,
        matchScore,
        scoreBar,
        details
    );

    results.appendChild(card);
});
}

// Format toxicity information
function formatToxicity(value) {

    if (value === true) {
        return "Yes";
    }

    if (value === false) {
        return "No, according to dataset";
    }

    return "Unknown";
}