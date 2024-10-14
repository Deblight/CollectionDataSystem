console.log("Dark mode script loaded");

// Check localStorage and apply dark mode if enabled
if (localStorage.getItem('darkMode') === 'enabled') {
    document.body.classList.add('dark-mode');
}

// Add event listener to the dark mode toggle button
document.addEventListener('DOMContentLoaded', function () {
    console.log("DOM fully loaded and parsed");

    var darkModeToggle = document.getElementById('darkModeToggle');
    if (darkModeToggle) {
        darkModeToggle.addEventListener('click', function () {
            document.body.classList.toggle('dark-mode');
            console.log('Dark mode toggled:', document.body.classList.contains('dark-mode'));

            // Store the user's preference in localStorage
            if (document.body.classList.contains('dark-mode')) {
                localStorage.setItem('darkMode', 'enabled');
            } else {
                localStorage.setItem('darkMode', 'disabled');
            }
        });
    } else {
        console.log("Dark mode toggle button not found");
    }
});
