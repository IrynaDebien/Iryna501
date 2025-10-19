document.getElementById("loginForm").addEventListener("submit", function (e) {
    e.preventDefault();
    const email = document.getElementById("emailInput").value;
    const password = document.getElementById("passwordInput").value;
    loginViaModal(email, password);
});

async function loginViaModal(email, password) {
    hideLoginError();
    const credentials = btoa(email + ":" + password);
    try {
        const response = await fetch("/api/LoginModal/login", {
            method: "POST",
            headers: {
                "Authorization": "Basic " + credentials
            }
        });

        if (!response.ok) {
            const error = await response.json();
            showLoginError(error.error || "Ошибка авторизации");
            return;
        }

        const data = await response.json();
        hideLoginError();
        closeLoginModal();

        // 👇 Перезагрузка страницы после входа
        setTimeout(() => location.reload(), 300);
    } catch (err) {
        showLoginError("Ошибка соединения с сервером");
    }
}

function showLoginError(message) {
    const errorDiv = document.getElementById("loginError");
    errorDiv.textContent = message;
    errorDiv.classList.remove("d-none");
}

function hideLoginError() {
    const errorDiv = document.getElementById("loginError");
    errorDiv.classList.add("d-none");
}

function updateUserUI(name, role, birthdate) {
    const modalBlock = document.getElementById("modalUserBlock");
    if (modalBlock) {
        modalBlock.innerHTML = `
            <div class="grid131"><h4>${name}</h4></div>
            <div class="grid132">
                <div class="gridUserRow">
                    ${role === "Admin" ? '<span class="roleBadge">[А]</span>' : ''}
                    <form method="post" action="/Account/Logout">
                        <input name="__RequestVerificationToken" type="hidden" value="${getAntiForgeryToken()}" />
                        <button type="submit" class="miniButton1">Выйти</button>
                    </form>
                </div>
            </div>
        `;
        modalBlock.classList.remove("d-none");

        // 👇 Перезагрузка после выхода
        const logoutForm = modalBlock.querySelector("form[action='/Account/Logout']");
        if (logoutForm) {
            logoutForm.addEventListener("submit", () => {
                setTimeout(() => location.reload(), 500);
            });
        }
    }

    closeLoginModal();
}



function getAntiForgeryToken() {
    const tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
    return tokenInput ? tokenInput.value : "";
}

function showLoginModal() {
    console.log("showLoginModal вызвана"); // временный лог
    const modal = document.getElementById("loginModal");
    modal.style.display = "block";
    void modal.offsetWidth;
    modal.classList.add("show");

    if (!document.querySelector(".modal-backdrop")) {
        document.body.insertAdjacentHTML("beforeend", '<div class="modal-backdrop"></div>');
    }

    setTimeout(() => {
        document.getElementById("emailInput")?.focus();
    }, 50);
}


function closeLoginModal() {
    const modal = document.getElementById("loginModal");
    modal.classList.remove("show");

    setTimeout(() => {
        modal.style.display = "none";
    }, 300);

    const backdrop = document.querySelector(".modal-backdrop");
    if (backdrop) backdrop.remove();

    document.activeElement.blur();
}
