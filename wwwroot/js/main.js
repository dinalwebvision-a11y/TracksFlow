document.addEventListener("DOMContentLoaded", function () {

    // ===== SIDEBAR =====
    const sidebarToggleBtn = document.getElementById("toggleSidebar");
    const closeBtn = document.getElementById("closeSidebar");
    const sidebar = document.querySelector(".sidebar");
    const main = document.querySelector(".main");

    // TOGGLE BUTTON
    if (sidebarToggleBtn && sidebar && main) {
        sidebarToggleBtn.addEventListener("click", function () {
            if (window.innerWidth <= 768) {
                sidebar.classList.toggle("show");
            } else {
                sidebar.classList.toggle("collapsed");
                main.classList.toggle("expanded");
            }
        });
    }

    // CLOSE BUTTON (FIXED ✅)
    if (closeBtn && sidebar) {
        closeBtn.addEventListener("click", function () {
            sidebar.classList.remove("show");
        });
    }

    // AUTO CLOSE ON LINK CLICK (MOBILE)
    document.querySelectorAll(".sidebar .nav-link").forEach(link => {
        link.addEventListener("click", () => {

            if (link.getAttribute("data-bs-toggle") === "collapse") {
                return;
            }

            if (window.innerWidth <= 768 && sidebar) {
                sidebar.classList.remove("show");
            }
        });
    });
    // ===== ONLY ONE DROPDOWN OPEN =====
    document.querySelectorAll('.sidebar [data-bs-toggle="collapse"]').forEach(toggle => {
        toggle.addEventListener("click", function () {
            const targetId = this.getAttribute("href");
            const targetMenu = document.querySelector(targetId);

            const parentUl = this.closest("ul");
            if (!parentUl) return;

            parentUl.querySelectorAll(".collapse.show").forEach(openMenu => {
                if (openMenu !== targetMenu) {
                    openMenu.classList.remove("show");
                }
            });
        });
    });

    // ===== THEME TOGGLE =====
    const themeToggleBtn = document.getElementById("themeToggle");
    const body = document.body;

    if (themeToggleBtn) {

        // Load saved theme
        if (localStorage.getItem("theme") === "light") {
            body.classList.add("light-mode");
            themeToggleBtn.innerHTML = '<i class="bi bi-sun"></i>';
        }

        themeToggleBtn.addEventListener("click", () => {
            body.classList.toggle("light-mode");

            if (body.classList.contains("light-mode")) {
                localStorage.setItem("theme", "light");
                themeToggleBtn.innerHTML = '<i class="bi bi-sun"></i>';
            } else {
                localStorage.setItem("theme", "dark");
                themeToggleBtn.innerHTML = '<i class="bi bi-moon"></i>';
            }
        });
    }

    // ===== CART =====
    let cartData = [
        { name: "Glass Decor Item", price: 1229 },
        { name: "Modern Chair", price: 219 },
        { name: "Headset", price: 39.99 },
        { name: "Sun Glasses", price: 439.8 },
        { name: "Coffee Cup", price: 225.2 }
    ];

    function renderCart() {
        const container = document.getElementById("cart-items");
        const count = document.getElementById("count");

        if (!container || !count) return;

        container.innerHTML = "";
        count.innerText = cartData.length + " Items";

        if (cartData.length === 0) {
            container.innerHTML = `<div class="empty d-flex gap-3 align-items-center">
        <i class="bi bi-cart bg-warning text-black btn"></i> Your cart is empty
      </div>`;
            return;
        }

        cartData.forEach((item, index) => {
            const li = document.createElement("li");
            li.className = "d-flex justify-content-between align-items-center pb-3";

            li.innerHTML = `
        <div>
          <div>${item.name}</div>
          <div class="text-secondary">$${item.price}</div>
        </div>
        <i class="bi bi-trash3 bg-danger bg-opacity-25 text-danger btn"></i>
      `;

            li.querySelector(".bi-trash3").addEventListener("click", (e) => {
                e.stopPropagation();
                cartData.splice(index, 1);
                renderCart();
            });

            container.appendChild(li);
        });
    }

    renderCart();

    // ===== FULLSCREEN =====
    const fullscreenBtn = document.getElementById("fullscreenBtn");

    if (fullscreenBtn) {
        fullscreenBtn.addEventListener("click", () => {
            if (!document.fullscreenElement) {
                document.documentElement.requestFullscreen();
                fullscreenBtn.innerHTML = '<i class="bi bi-fullscreen-exit"></i>';
            } else {
                document.exitFullscreen();
                fullscreenBtn.innerHTML = '<i class="bi bi-arrows-fullscreen"></i>';
            }
        });
    }

});