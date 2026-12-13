/* Concord Hospitality Academy — site behaviour (mobile nav toggle + footer year) */
(function () {
  "use strict";

  var navrow = document.getElementById("navrow");
  var menuBtn = document.getElementById("menuBtn");
  if (menuBtn && navrow) {
    menuBtn.addEventListener("click", function () {
      var open = navrow.classList.toggle("open");
      menuBtn.setAttribute("aria-expanded", open ? "true" : "false");
    });
  }

  var yr = document.getElementById("yr");
  if (yr) yr.textContent = new Date().getFullYear();
})();
