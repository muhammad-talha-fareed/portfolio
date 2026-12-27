// ======================================
// COUNTERS ON DASHBOARD
// ======================================
document.addEventListener("DOMContentLoaded", function () {
  const counters = document.querySelectorAll(".card h3");
  counters.forEach((counter) => {
    const target = parseInt(counter.textContent.replace(/,/g, ""));
    let count = 0;
    const increment = Math.ceil(target / 200); // speed

    const updateCounter = () => {
      count += increment;
      if (count > target) count = target;
      counter.textContent = count.toLocaleString();
      if (count < target) requestAnimationFrame(updateCounter);
    };

    updateCounter();
  });
});

// ======================================
// SIGN UP BUTTON (ON LOGIN PAGE)
// ======================================
const signupBtn = document.getElementById("signupBtn");
if (signupBtn) {
  signupBtn.addEventListener("click", () => {
    // If previously your signup opened a modal:
    // document.getElementById("signupModal").style.display = "block";

    // Or if it opened a separate signup page:
    window.location.href = "signup.html";
  });
}

// ======================================
// NAVBAR & SIDEBAR ACTIVE LINK HIGHLIGHT
// ======================================
const navLinks = document.querySelectorAll(".nav-link");
navLinks.forEach((link) => {
  if (link.href === window.location.href) {
    link.classList.add("active");
  }
});

// ======================================
// OPTIONAL: ANIMATIONS (AOS)
// ======================================
if (AOS) {
  AOS.init({
    duration: 800,
    once: true,
  });
}

// ======================================
// OTHER BUTTONS (e.g., logout)
// ======================================
const logoutBtn = document.querySelector('a[href="index.html"]');
if (logoutBtn) {
  logoutBtn.addEventListener("click", () => {
    // Optional: clear session/localStorage if needed
    // localStorage.clear();
  });
}
