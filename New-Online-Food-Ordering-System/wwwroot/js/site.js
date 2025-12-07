/* ==========================================================================
   DiLiCiousNaYaR - Site Logic
   包含了: 页面初始化, 购物车 AJAX, 登录逻辑, Admin 入口, UI 动画
   ========================================================================== */

document.addEventListener("DOMContentLoaded", function () {
    console.log("App Initialized.");

    // 1. UI 初始化
    initNavbarAnimation();
    setActiveNavLinks();

    // 2. 购物车初始化 (同步右上角徽章)
    syncCartCount();

    // 3. 登录模态框逻辑 (绑定普通登录、Google登录)
    bindLoginModalEvents();

    // 4. Admin 快速入口 (页脚小锁)
    bindAdminShortcut();
});

/* =========================================
   1. 购物车逻辑 (Cart Logic)
   ========================================= */

/**
 * 添加商品到购物车 (供 Menu 页面的 Add 按钮调用)
 * HTML: onclick="addToCart({ ... })"
 */
function addToCart(item) {
    fetch('/Cart/AddToCart', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(item)
    })
        .then(res => res.json())
        .then(data => {
            if (data.success) {
                updateBadgeUI(data.totalItems); // 更新徽章
                showAuthSuccess(`Added ${item.name} to cart!`, null, 1500); // 显示成功弹窗
            } else {
                alert("Failed: " + data.message);
            }
        })
        .catch(err => console.error('Error adding to cart:', err));
}

/**
 * 同步购物车数量 (页面加载时调用)
 */
function syncCartCount() {
    fetch('/Cart/GetCartCount')
        .then(res => res.json())
        .then(data => updateBadgeUI(data.count))
        .catch(err => console.error(err));
}

/**
 * 购物车页面：修改数量 (+/-)
 */
function changeQty(id, change) {
    fetch('/Cart/UpdateQuantity', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ id: id, change: change })
    }).then(() => location.reload()); // 改完刷新页面
}

/**
 * 购物车页面：删除商品
 */
function removeItem(id) {
    fetch('/Cart/RemoveItem?id=' + id, { method: 'POST' })
        .then(() => location.reload());
}

/* =========================================
   2. 登录与认证逻辑 (Auth Logic)
   ========================================= */

function bindLoginModalEvents() {
    // A. 绑定右上角图标点击
    const loginIconBtn = document.getElementById('login-icon-btn');
    if (loginIconBtn) {
        loginIconBtn.addEventListener('click', (e) => {
            e.preventDefault();
            // 检查是否已登录 (通过判断是否有 .logged-in 类，或者检查 Cookie)
            // 这里简单处理：如果图标是 User Check，说明登录了，跳去账户页
            if (loginIconBtn.classList.contains('logged-in')) {
                window.location.href = '/Account/Index';
            } else {
                toggleLoginModal(true);
            }
        });
    }

    // B. 绑定关闭按钮
    const closeBtn = document.getElementById('login-modal-close-btn');
    if (closeBtn) {
        closeBtn.addEventListener('click', () => toggleLoginModal(false));
    }

    // C. 点击遮罩层关闭
    const overlay = document.getElementById('login-modal-overlay');
    if (overlay) {
        overlay.addEventListener('click', (e) => {
            if (e.target === overlay) toggleLoginModal(false);
        });
    }

    // D. 绑定登录表单提交 (拦截默认提交，改用 Fetch)
    const loginForm = document.getElementById('login-form');
    if (loginForm) {
        // 防止重复绑定技巧: Clone Node
        const newForm = loginForm.cloneNode(true);
        loginForm.parentNode.replaceChild(newForm, loginForm);

        newForm.addEventListener('submit', (e) => {
            e.preventDefault();
            const email = document.getElementById('email').value;
            const password = document.getElementById('password').value;

            fetch('/Account/Login', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ email, password })
            })
                .then(res => res.json())
                .then(data => {
                    if (data.success) {
                        toggleLoginModal(false);
                        const targetUrl = data.redirectUrl || '/Home/Index';
                        showAuthSuccess('Login successful!', targetUrl);
                    } else {
                        alert("Login Failed: " + data.message);
                    }
                })
                .catch(err => console.error('Login Error:', err));
        });
    }
}

/**
 * 开关登录模态框
 * @param {boolean} show - true 显示, false 隐藏
 */
function toggleLoginModal(show) {
    const overlay = document.getElementById('login-modal-overlay');
    const modal = document.getElementById('login-modal');
    if (overlay && modal) {
        if (show) {
            overlay.classList.add('active');
            modal.style.display = 'flex'; // 强制显示
            setTimeout(() => modal.classList.add('open'), 10);
        } else {
            overlay.classList.remove('active');
            modal.classList.remove('open');
            setTimeout(() => modal.style.display = 'none', 300); // 等动画结束
        }
    }
}

/* =========================================
   3. Admin 快速入口 (Admin Shortcut)
   ========================================= */

function bindAdminShortcut() {
    const adminBtn = document.getElementById('admin-login-trigger');
    if (adminBtn) {
        adminBtn.addEventListener('click', (e) => {
            e.preventDefault();
            console.log("Admin shortcut clicked.");

            // 1. 打开弹窗
            toggleLoginModal(true);

            // 2. 自动填入 admin
            setTimeout(() => {
                const emailInput = document.getElementById('email');
                if (emailInput) {
                    emailInput.value = "admin";
                    emailInput.focus();
                }
            }, 200);
        });
    }
}

/* =========================================
   4. UI 动画与辅助函数 (UI Effects)
   ========================================= */

function initNavbarAnimation() {
    const navbar = document.querySelector('.navbar');
    if (navbar) {
        setTimeout(() => navbar.classList.add('loaded'), 100);
    }
}

function updateBadgeUI(count) {
    const cartBadge = document.getElementById('cart-badge');
    if (cartBadge) {
        cartBadge.textContent = count;
        cartBadge.classList.remove('updated');
        if (count > 0) {
            void cartBadge.offsetWidth; // 强制重绘
            cartBadge.classList.add('updated');
        }
    }
}

function showAuthSuccess(message = 'Success', redirectUrl = null, delayMs = 1200) {
    const existing = document.getElementById('auth-success-overlay');
    if (existing) existing.remove();

    const overlay = document.createElement('div');
    overlay.className = 'auth-overlay';
    overlay.innerHTML = `
        <div class="auth-box">
            <div class="auth-icon"><i class="fas fa-check-circle"></i></div>
            <div class="auth-message">${message}</div>
        </div>
    `;
    document.body.appendChild(overlay);

    setTimeout(() => {
        if (overlay) overlay.remove();
        if (redirectUrl) window.location.href = redirectUrl;
    }, delayMs);
}

function setActiveNavLinks() {
    const links = document.querySelectorAll('.nav-link');
    const currentPath = window.location.pathname.toLowerCase();
    links.forEach(a => {
        const href = (a.getAttribute('href') || '').toLowerCase();
        if (href.length > 1 && currentPath.includes(href)) {
            a.classList.add('active');
        } else if (href === '/' && (currentPath === '/' || currentPath === '/home/index')) {
            a.classList.add('active');
        } else {
            a.classList.remove('active');
        }
    });
}