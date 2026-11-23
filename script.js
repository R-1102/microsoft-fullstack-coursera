// 1. Show or hide the mobile menu when the button is clicked.
const menuButton = document.getElementById("menu-button");
const navMenu = document.getElementById("nav-menu");

menuButton.addEventListener("click", function () {
  navMenu.classList.toggle("show");
  const isOpen = navMenu.classList.contains("show");
  menuButton.setAttribute("aria-expanded", String(isOpen));
});

// 2. Filter projects when a filter button is clicked.
const filterButtons = document.querySelectorAll(".filter-btn");
const projects = document.querySelectorAll(".project");

filterButtons.forEach(function (button) {
  button.addEventListener("click", function () {
    const category = button.getAttribute("data-filter");

    projects.forEach(function (project) {
      const projectCategory = project.getAttribute("data-category");
      project.hidden = category !== "all" && projectCategory !== category;
    });

    filterButtons.forEach(function (item) {
      item.setAttribute("aria-pressed", String(item === button));
    });
  });
});

// 3. Open a larger image when a project image is clicked.
const imageDialog = document.getElementById("image-dialog");
const previewImage = document.getElementById("preview-image");
const previewButtons = document.querySelectorAll(".preview-btn");

previewButtons.forEach(function (button) {
  button.addEventListener("click", function () {
    const image = button.querySelector("img");
    previewImage.src = image.src;
    previewImage.alt = image.alt;
    imageDialog.showModal();
  });
});

document.getElementById("close-dialog").addEventListener("click", function () {
  imageDialog.close();
});

// 4. Check the contact form. This example does not send an email.
const contactForm = document.getElementById("contact-form");
const formMessage = document.getElementById("form-message");
const fields = contactForm.querySelectorAll("input, textarea");

fields.forEach(function (field) {
  field.addEventListener("input", function () {
    if (contactForm.checkValidity()) {
      formMessage.textContent = "All fields look good!";
    } else {
      formMessage.textContent = "Please complete all fields with a valid email.";
    }
  });
});

contactForm.addEventListener("submit", function (event) {
  event.preventDefault();
  if (contactForm.checkValidity()) {
    formMessage.textContent = "Form is valid! This demo does not send messages.";
  }
});