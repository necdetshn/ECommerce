document.addEventListener('DOMContentLoaded', function () {
    const sidebarToggle = document.getElementById('sidebarToggle');
    const adminSidebar = document.getElementById('adminSidebar');
    const adminBackdrop = document.getElementById('adminBackdrop');

    if (sidebarToggle && adminSidebar && adminBackdrop) {
        function toggleSidebar() {
            adminSidebar.classList.toggle('is-open');
            adminBackdrop.classList.toggle('is-open');
        }

        sidebarToggle.addEventListener('click', toggleSidebar);
        adminBackdrop.addEventListener('click', toggleSidebar);

        document.addEventListener('keydown', function (e) {
            if (e.key === 'Escape' && adminSidebar.classList.contains('is-open')) {
                toggleSidebar();
            }
        });
    }
});

// Kupon Kuralları Dinamik Yönetimi (Create & Edit)
function addNewRuleRow() {
    const container = document.getElementById("rulesContainer");
    const noRulesAlert = document.getElementById("noRulesAlert");
    const templates = document.getElementById("ruleTemplates");
    if (!container || !templates) return;

    const templateRoot = templates.content ? templates.content : templates;
    const templateSelect = templateRoot.querySelector(".template-target-1");
    if (!templateSelect) return;

    const hasSellerRule = !!templateRoot.querySelector(".template-target-2");
    const sellerOption = hasSellerRule ? '<option value="2">Satıcı</option>' : '';

    const cloneTarget = templateSelect.cloneNode(true);
    cloneTarget.removeAttribute("disabled");
    cloneTarget.setAttribute("name", "targetIds");
    cloneTarget.setAttribute("required", "required");
    cloneTarget.style.height = "38px";
    cloneTarget.style.fontSize = "0.85rem";

    const row = document.createElement("div");
    row.className = "rule-row";
    row.style = "display: flex; align-items: flex-end; gap: 0.75rem; background: #ffffff; border: 1px solid #e2e8f0; border-radius: 8px; padding: 0.75rem;";
    row.innerHTML = `
        <div style="flex: 1;">
            <label class="form-label" style="font-size: 0.78rem; font-weight: 600; color: #475569; margin-bottom: 0.35rem;">Kural Tipi</label>
            <select name="ruleTypeIds" class="form-control rule-type-select" style="height: 38px; font-size: 0.85rem;" onchange="onRuleTypeChanged(this)">
                <option value="1">Kategori</option>
                ${sellerOption}           
                <option value="3">Kullanıcı</option>
                <option value="4">Ürün</option>
            </select>
        </div>
        <div style="flex: 2;" class="rule-target-container">
            <label class="form-label" style="font-size: 0.78rem; font-weight: 600; color: #475569; margin-bottom: 0.35rem;">Geçerli Olacağı Hedef</label>
        </div>
        <div style="flex-shrink: 0;">
            <button type="button" class="btn-admin btn-admin-danger" style="width: 38px; height: 38px; padding: 0; border-radius: 8px; display: inline-flex; align-items: center; justify-content: center;" title="Kuralı Kaldır" onclick="removeRuleRow(this)">
                <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round">
                    <line x1="18" y1="6" x2="6" y2="18"></line>
                    <line x1="6" y1="6" x2="18" y2="18"></line>
                </svg>
            </button>
        </div>
    `;

    row.querySelector(".rule-target-container").appendChild(cloneTarget);
    container.appendChild(row);

    if (noRulesAlert) {
        noRulesAlert.style.display = "none";
    }
}

function onRuleTypeChanged(selectElement) {
    const typeId = selectElement.value;
    const row = selectElement.closest(".rule-row");
    if (!row) return;

    const targetContainer = row.querySelector(".rule-target-container");
    const templates = document.getElementById("ruleTemplates");
    if (!targetContainer || !templates) return;

    const templateRoot = templates.content ? templates.content : templates;
    const templateSelect = templateRoot.querySelector(`.template-target-${typeId}`);
    if (!templateSelect) return;

    const existingSelect = targetContainer.querySelector("select");
    if (existingSelect) {
        existingSelect.remove();
    }

    const cloneTarget = templateSelect.cloneNode(true);
    cloneTarget.removeAttribute("disabled");
    cloneTarget.setAttribute("name", "targetIds");
    cloneTarget.setAttribute("required", "required");
    cloneTarget.style.height = "38px";
    cloneTarget.style.fontSize = "0.85rem";

    targetContainer.appendChild(cloneTarget);
}

function removeRuleRow(buttonElement) {
    const row = buttonElement.closest(".rule-row");
    if (row) {
        row.remove();
    }
    const container = document.getElementById("rulesContainer");
    const noRulesAlert = document.getElementById("noRulesAlert");
    if (container && noRulesAlert) {
        if (container.querySelectorAll(".rule-row").length === 0) {
            noRulesAlert.style.display = "block";
        }
    }
}
