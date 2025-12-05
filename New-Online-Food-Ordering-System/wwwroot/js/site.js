document.addEventListener("DOMContentLoaded", function () {
    // 1. Navbar 淡入动画
    const navbar = document.querySelector('.navbar');
    if (navbar) {
        setTimeout(() => {
            navbar.classList.add('loaded');
        }, 100);
    }

    // 2. 根据当前 URL 高亮导航栏
    setActiveNavLinks();
});

/**
 * 动画 1: 购物车徽章跳动效果
 */
function updateBadgeUI(count) {
    const cartBadge = document.getElementById('cart-badge');
    if (cartBadge) {
        cartBadge.textContent = count;

        // 重置动画
        cartBadge.classList.remove('updated');

        if (count > 0) {
            // 强制浏览器重绘 (Reflow) 以便重新触发动画
            void cartBadge.offsetWidth;
            cartBadge.classList.add('updated');
        }
    }
}

/**
 * 动画 2: 显示成功提示弹出层
 * 样式已移至 style.css (.auth-overlay, .auth-box 等)
 */
function showAuthSuccess(message = 'Success', redirectUrl = null, delayMs = 1200) {
    // 防止重复创建
    const existing = document.getElementById('auth-success-overlay');
    if (existing) existing.remove();

    // --- 创建 DOM 结构 ---
    const overlay = document.createElement('div');
    overlay.id = 'auth-success-overlay';
    overlay.className = 'auth-overlay'; // 使用 CSS 类

    const box = document.createElement('div');
    box.className = 'auth-box'; // 使用 CSS 类

    const icon = document.createElement('div');
    icon.className = 'auth-icon'; // 使用 CSS 类
    icon.innerHTML = '<i class="fas fa-check-circle"></i>'; // 图标样式也由 CSS 控制

    const msg = document.createElement('div');
    msg.className = 'auth-message'; // 使用 CSS 类
    msg.textContent = message;

    // 组装
    box.appendChild(icon);
    box.appendChild(msg);
    overlay.appendChild(box);
    document.body.appendChild(overlay);

    // --- 定时跳转逻辑 ---
    setTimeout(() => {
        // 移除遮罩
        try { document.body.removeChild(overlay); } catch (e) { }

        // 跳转
        if (redirectUrl) window.location.href = redirectUrl;
    }, delayMs);
}

/**
 * 视觉效果: 自动高亮当前页面的导航链接 (.active)
 */
function setActiveNavLinks() {
    try {
        const links = document.querySelectorAll('.nav-link');
        if (!links.length) return;

        const currentPath = window.location.pathname.toLowerCase();

        links.forEach(a => {
            const href = a.getAttribute('href') || '';
            // 简单的字符串匹配
            if (href !== '/' && href !== '#' && currentPath.includes(href.toLowerCase())) {
                a.classList.add('active');
            } else if ((href === '/' || href === '/Home/Index') && currentPath === '/') {
                // 处理首页
                a.classList.add('active');
            } else {
                a.classList.remove('active');
            }
        });
    } catch (err) { console.error(err); }
}

function logoutUser() {
    // 调用后端的 Logout 接口
    fetch('/Account/Logout', { method: 'POST' })
        .then(res => res.json())
        .then(data => {
            if (data.success) {
                // 刷新页面或跳回首页
                window.location.href = '/';
            }
        });
}