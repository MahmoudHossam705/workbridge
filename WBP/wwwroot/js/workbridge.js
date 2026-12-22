let calendarWeekOffset = 0;

// ==================== 1. AUTH FUNCTIONS (PASSWORD & ROLE) ====================
function togglePasswordVisibility(inputId, btnEl) {
    const input = document.getElementById(inputId);
    const mascot = document.getElementById('wbMascotSvg');
    const bubble = document.getElementById('wbMascotBubble');
    if (!input) return;

    const isPasswordHidden = input.type === 'password';
    input.type = isPasswordHidden ? 'text' : 'password';

    const icon = btnEl.querySelector('i');
    if (icon) {
        icon.className = isPasswordHidden ? 'bi bi-eye-slash-fill' : 'bi bi-eye-fill';
    }
    btnEl.classList.toggle('is-visible', isPasswordHidden);

    if (mascot) {
        mascot.classList.toggle('is-covering-eyes', isPasswordHidden);
    }

    if (bubble) {
        bubble.classList.toggle('is-hiding', isPasswordHidden);
        bubble.innerHTML = isPasswordHidden
            ? '<i class="bi bi-eye-slash-fill"></i><span>No peeking!</span>'
            : '<i class="bi bi-eye-fill"></i><span>Password hidden</span>';
    }
}

function toggleRoleFields(role) {
    const rateField = document.getElementById('freelancerRateField');
    const companyField = document.getElementById('clientCompanyField');
    const bothNote = document.getElementById('bothRoleNote');

    const showFreelancer = (role === 'Freelancer' || role === 'Both');
    const showClient = (role === 'Client' || role === 'Both');

    if (rateField) rateField.style.display = showFreelancer ? 'block' : 'none';
    if (companyField) companyField.style.display = showClient ? 'block' : 'none';
    if (bothNote) bothNote.style.display = role === 'Both' ? 'flex' : 'none';
}

// ==================== 2. DASHBOARD FUNCTIONS ====================
function switchTab(tabId) {
    document.querySelectorAll('.wb-tab-panel').forEach(p => p.classList.remove('active'));
    document.querySelectorAll('.wb-dash-nav-btn').forEach(b => b.classList.remove('active'));

    const targetPanel = document.getElementById(tabId);
    if (targetPanel) targetPanel.classList.add('active');

    const activeBtn = document.querySelector(`.wb-dash-nav-btn[data-tab="${tabId}"]`);
    if (activeBtn) activeBtn.classList.add('active');
}

function renderCalendar() {
    const strip = document.getElementById('calWeekStrip');
    const titleEl = document.getElementById('calMonthTitle');
    if (!strip || !titleEl) return;

    const today = new Date();
    today.setHours(0, 0, 0, 0);

    const startOfWeek = new Date(today);
    startOfWeek.setDate(today.getDate() - today.getDay() + (calendarWeekOffset * 7));

    const midWeek = new Date(startOfWeek);
    midWeek.setDate(startOfWeek.getDate() + 3);
    titleEl.textContent = midWeek.toLocaleDateString('en-US', { month: 'long', year: 'numeric' });

    const dayNames = ['Su', 'Mo', 'Tu', 'We', 'Th', 'Fr', 'Sa'];
    strip.innerHTML = '';

    for (let i = 0; i < 7; i++) {
        const d = new Date(startOfWeek);
        d.setDate(startOfWeek.getDate() + i);

        const isToday = d.getTime() === today.getTime();
        const isTomorrow = d.getTime() === (today.getTime() + 86400000);

        const cell = document.createElement('div');
        cell.className = `wb-day${isToday ? ' active' : ''}${isTomorrow ? ' has-event' : ''}`;
        if (isTomorrow) cell.title = 'Milestone Due: Dashboard API & Sprint Review';
        cell.innerHTML = `<span>${dayNames[d.getDay()]}</span><b>${d.getDate()}</b>`;
        strip.appendChild(cell);
    }
}

function shiftWeek(delta) {
    calendarWeekOffset += delta;
    renderCalendar();
}

function toggleStatsPeriod(btn, period) {
    btn.parentElement.querySelectorAll('button').forEach(b => b.classList.remove('active'));
    btn.classList.add('active');

    const propEl = document.getElementById('kpiProposalsCount');
    const msEl = document.getElementById('kpiMilestonesCount');
    const statsCard = btn.closest('.wb-stats-card');
    if (!statsCard) return;

    if (period === 'monthly') {
        if (propEl) propEl.textContent = statsCard.dataset.monthlyProposals;
        if (msEl) msEl.textContent = statsCard.dataset.monthlyMilestones;
    } else {
        if (propEl) propEl.textContent = statsCard.dataset.weeklyProposals;
        if (msEl) msEl.textContent = statsCard.dataset.weeklyMilestones;
    }
}

function filterNotifications(btn, type) {
    btn.parentElement.querySelectorAll('button').forEach(b => b.classList.remove('active'));
    btn.classList.add('active');

    document.querySelectorAll('.wb-noti-box').forEach(item => {
        item.style.display = (type === 'all' || item.dataset.type === type) ? 'flex' : 'none';
    });
}

function markNotiRead(el) {
    if (!el.classList.contains('unread')) return;
    el.classList.remove('unread');
    const dot = el.querySelector('.wb-noti-dot');
    if (dot) dot.remove();
}

function openProposalModal(jopId, jobTitle, budget) {
    const modal = document.getElementById('proposalModal');
    if (!modal) return;
    document.getElementById('modalJopId').value = jopId;
    document.getElementById('modalJobTitle').textContent = `Proposal: ${jobTitle}`;
    document.getElementById('modalBidAmount').value = budget;
    modal.classList.add('open');
}

function closeProposalModal() {
    const modal = document.getElementById('proposalModal');
    if (modal) modal.classList.remove('open');
}

function openPostJobModal() {
    const modal = document.getElementById('postJobModal');
    if (modal) modal.classList.add('open');
}

function closePostJobModal() {
    const modal = document.getElementById('postJobModal');
    if (modal) modal.classList.remove('open');
}

// ==================== 3. GLOBAL INIT (THEME INK SPLASH + CURSOR + PARALLAX) ====================
document.addEventListener('DOMContentLoaded', () => {
    const htmlEl = document.documentElement;
    const themeBtn = document.getElementById('wbThemeToggle');
    const themeIcon = document.getElementById('wbThemeIcon');

    function syncThemeIcon(theme) {
        if (!themeIcon) return;
        themeIcon.className = theme === 'dark'
            ? 'bi bi-sun-fill'
            : 'bi bi-moon-stars-fill';
    }
    syncThemeIcon(htmlEl.getAttribute('data-theme') || 'light');

    // Ink Splash Dark / Light Mode Transition
    if (themeBtn) {
        themeBtn.addEventListener('click', (e) => {
            const currentTheme = htmlEl.getAttribute('data-theme') || 'light';
            const nextTheme = currentTheme === 'dark' ? 'light' : 'dark';

            const rect = themeBtn.getBoundingClientRect();
            const x = e.clientX || (rect.left + rect.width / 2);
            const y = e.clientY || (rect.top + rect.height / 2);

            const maxRadius = Math.hypot(
                Math.max(x, window.innerWidth - x),
                Math.max(y, window.innerHeight - y)
            ) * 1.25;

            const applyTheme = () => {
                htmlEl.setAttribute('data-theme', nextTheme);
                localStorage.setItem('wb-theme', nextTheme);
                syncThemeIcon(nextTheme);
            };

            if (document.startViewTransition) {
                const transition = document.startViewTransition(() => applyTheme());
                transition.ready.then(() => {
                    document.documentElement.animate(
                        {
                            clipPath: [
                                `circle(0px at ${x}px ${y}px)`,
                                `circle(${maxRadius}px at ${x}px ${y}px)`
                            ]
                        },
                        {
                            duration: 900,
                            easing: 'cubic-bezier(0.22, 1, 0.36, 1)',
                            pseudoElement: '::view-transition-new(root)'
                        }
                    );
                });
            } else {
                applyTheme();
            }
        });
    }

    // Dashboard Navigation & Modals
    function cycleDemoStatus(btn) {
        const states = [
            { text: 'Pending', cls: 'pending' },
            { text: 'In Progress', cls: 'in-progress' },
            { text: 'Completed', cls: 'completed' }
        ];
        const currentText = btn.querySelector('span').textContent.trim();
        const next = states[(states.findIndex(s => s.text === currentText) + 1) % states.length];
        btn.className = `wb-ms-btn ${next.cls} wb-interactive`;
        btn.querySelector('span').textContent = next.text;
    }

    function acceptProposalDemo(btn, freelancerName) {
        const badge = document.createElement('span');
        badge.className = 'wb-sent-pill';
        badge.innerHTML = `<i class="bi bi-check2-circle"></i> Hired (${freelancerName})`;
        btn.replaceWith(badge);
    }

    function releaseEscrowDemo(btn, amount) {
        const badge = document.createElement('span');
        badge.className = 'wb-sent-pill';
        badge.innerHTML = `<i class="bi bi-shield-fill-check"></i> $${amount.toLocaleString()} Released`;
        btn.replaceWith(badge);
    }

    function filterDualLens(btn, lens) {
        btn.parentElement.querySelectorAll('button').forEach(b => b.classList.remove('active'));
        btn.classList.add('active');

        document.querySelectorAll('.wb-dual-card').forEach(card => {
            card.style.display = (lens === 'all' || card.dataset.lens === lens) ? 'block' : 'none';
        });
    }
    document.querySelectorAll('.wb-dash-nav-btn').forEach(btn => {
        btn.addEventListener('click', () => switchTab(btn.dataset.tab));
    });

    renderCalendar();

    ['proposalModal', 'postJobModal'].forEach(id => {
        const modal = document.getElementById(id);
        if (modal) {
            modal.addEventListener('click', (e) => {
                if (e.target === modal) modal.classList.remove('open');
            });
        }
    });

    // Role auto-selection from URL (?role=Client or ?role=Both)
    const urlParams = new URLSearchParams(window.location.search);
    const roleParam = urlParams.get('role');
    if (roleParam && ['Freelancer', 'Client', 'Both'].includes(roleParam)) {
        const targetRadio = document.querySelector(`input[name="role"][value="${roleParam}"]`);
        if (targetRadio) {
            targetRadio.checked = true;
            toggleRoleFields(roleParam);
        }
    }

    // Custom Design-Tool Cursor + Parallax + Mascot Eye Tracking
    const dot = document.getElementById('wbCursorDot');
    const ring = document.getElementById('wbCursorRing');
    const coords = document.getElementById('wbCursorCoords');

    let mouseX = window.innerWidth / 2;
    let mouseY = window.innerHeight / 2;
    let ringX = mouseX;
    let ringY = mouseY;

    window.addEventListener('mousemove', (e) => {
        mouseX = e.clientX;
        mouseY = e.clientY;

        if (dot) {
            dot.style.left = `${mouseX}px`;
            dot.style.top = `${mouseY}px`;
        }
        if (coords) {
            coords.textContent = `${Math.round(mouseX)}, ${Math.round(mouseY)}`;
        }

        const normX = (mouseX / window.innerWidth) - 0.5;
        const normY = (mouseY / window.innerHeight) - 0.5;

        document.querySelectorAll('.wb-doodle-item, .wb-sticker-top').forEach((item) => {
            const speed = Number(item.dataset.speed || 24);
            const baseRot = Number(item.dataset.rot || 0);
            item.style.translate = `${normX * speed}px ${normY * speed}px`;
            if (item.dataset.rot !== undefined) {
                item.style.transform = `rotate(${baseRot + (normX * 10)}deg)`;
            }
        });

        document.querySelectorAll('.wb-eye-socket').forEach((socket) => {
            const pupil = socket.querySelector('.wb-mascot-pupil');
            if (!pupil) return;

            const rect = socket.getBoundingClientRect();
            const eyeCenterX = rect.left + rect.width / 2;
            const eyeCenterY = rect.top + rect.height / 2;

            const angle = Math.atan2(mouseY - eyeCenterY, mouseX - eyeCenterX);
            const distance = Math.min(5.2, Math.hypot(mouseX - eyeCenterX, mouseY - eyeCenterY) / 35);

            pupil.style.transform = `translate(${Math.cos(angle) * distance}px, ${Math.sin(angle) * distance}px)`;
        });
    });

    function animateCursorRing() {
        ringX += (mouseX - ringX) * 0.18;
        ringY += (mouseY - ringY) * 0.18;
        if (ring) {
            ring.style.left = `${ringX}px`;
            ring.style.top = `${ringY}px`;
        }
        requestAnimationFrame(animateCursorRing);
    }
    animateCursorRing();

    document.querySelectorAll('.wb-interactive, a, button').forEach((el) => {
        el.addEventListener('mouseenter', () => document.body.classList.add('wb-cursor-hover'));
        el.addEventListener('mouseleave', () => document.body.classList.remove('wb-cursor-hover'));
    });
});
