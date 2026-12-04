(function () {
  function qs(sel, root) { return (root || document).querySelector(sel); }
  function qsa(sel, root) { return Array.prototype.slice.call((root || document).querySelectorAll(sel)); }

  var COLORS = {
    primary: "#DE1A1A",
    success: "#16a34a",
    danger: "#DE1A1A",
    warning: "#d97706",
    muted: "#64748b"
  };

  function hasSwal() { return typeof window.Swal !== "undefined"; }

  function toast(message, type) {
    type = type || "info";
    var text = (message || "").toString().trim();
    if (!text) return;

    if (hasSwal()) {
      var icon = type === "error" ? "error"
        : type === "success" ? "success"
        : type === "warning" ? "warning"
        : "info";
      Swal.fire({
        toast: true,
        position: "top-end",
        icon: icon,
        title: text,
        showConfirmButton: false,
        timer: type === "error" ? 5200 : 3400,
        timerProgressBar: true,
        customClass: { popup: "bh-toast" }
      });
      return;
    }

    var host = qs("[data-toast-host]");
    if (!host) return;
    var el = document.createElement("div");
    el.className = "toast " + type;
    el.textContent = text;
    host.appendChild(el);
    setTimeout(function () { el.remove(); }, 4200);
  }

  function alertDialog(options) {
    options = options || {};
    var title = options.title || "Notice";
    var text = options.text || "";
    var icon = options.icon || "info";
    var confirmText = options.confirmText || "OK";

    if (hasSwal()) {
      return Swal.fire({
        title: title,
        text: text,
        icon: icon,
        confirmButtonText: confirmText,
        confirmButtonColor: icon === "error" ? COLORS.danger
          : icon === "warning" ? COLORS.warning
          : icon === "success" ? COLORS.success
          : COLORS.primary,
        customClass: { popup: "bh-dialog" }
      });
    }

    window.alert((title ? title + "\n" : "") + text);
    return Promise.resolve({ isConfirmed: true });
  }

  function confirmDialog(options) {
    options = options || {};
    var title = options.title || "Please confirm";
    var text = options.text || "Are you sure you want to continue?";
    var icon = options.icon || "question";
    var confirmText = options.confirmText || "Yes, continue";
    var cancelText = options.cancelText || "Cancel";
    var confirmColor = options.confirmColor || COLORS.primary;

    if (hasSwal()) {
      return Swal.fire({
        title: title,
        text: text,
        icon: icon,
        showCancelButton: true,
        focusCancel: !!options.focusCancel,
        confirmButtonText: confirmText,
        cancelButtonText: cancelText,
        confirmButtonColor: confirmColor,
        cancelButtonColor: COLORS.muted,
        reverseButtons: true,
        customClass: { popup: "bh-dialog" }
      });
    }

    var ok = window.confirm(title + "\n\n" + text);
    return Promise.resolve({ isConfirmed: ok });
  }

  function loadingDialog(title, text) {
    if (!hasSwal()) return;
    Swal.fire({
      title: title || "Please wait",
      text: text || "Updating…",
      allowOutsideClick: false,
      allowEscapeKey: false,
      showConfirmButton: false,
      didOpen: function () { Swal.showLoading(); },
      customClass: { popup: "bh-dialog" }
    });
  }

  function closeLoading() {
    if (hasSwal()) Swal.close();
  }

  function actionMeta(actionOf) {
    var key = (actionOf || "").toUpperCase();
    var map = {
      CA: {
        icon: "info",
        confirmColor: COLORS.primary,
        confirmText: "Yes, confirm",
        title: "Confirm account?",
        text: "This will mark the selected user account as confirmed."
      },
      AA: {
        icon: "success",
        confirmColor: COLORS.success,
        confirmText: "Yes, activate",
        title: "Activate account?",
        text: "The user will be able to sign in once activated."
      },
      DA: {
        icon: "warning",
        confirmColor: COLORS.warning,
        confirmText: "Yes, de-activate",
        title: "De-activate account?",
        text: "The user will lose access until activated again.",
        focusCancel: true
      },
      RP: {
        icon: "warning",
        confirmColor: COLORS.warning,
        confirmText: "Yes, reset password",
        title: "Reset password?",
        text: "The account password will be reset to the default password.",
        focusCancel: true
      },
      RU: {
        icon: "error",
        confirmColor: COLORS.danger,
        confirmText: "Yes, remove",
        title: "Remove account?",
        text: "This is permanent and cannot be undone. Proceed only if you are sure.",
        focusCancel: true
      }
    };
    return map[key] || {
      icon: "question",
      confirmColor: COLORS.primary,
      confirmText: "Yes, continue",
      title: "Please confirm",
      text: "Do you want to continue with this action?"
    };
  }

  function initSidebar() {
    var shell = qs("[data-app-shell]");
    var sidebar = qs("[data-sidebar]");
    var overlay = qs("[data-overlay]");
    if (!shell || !sidebar) return;

    qsa("[data-sidebar-toggle]").forEach(function (btn) {
      btn.addEventListener("click", function () {
        if (window.matchMedia("(max-width: 1100px)").matches) {
          sidebar.classList.toggle("is-open");
          if (overlay) overlay.classList.toggle("is-open", sidebar.classList.contains("is-open"));
          document.body.style.overflow = sidebar.classList.contains("is-open") ? "hidden" : "";
        } else {
          shell.classList.toggle("is-collapsed");
        }
      });
    });

    if (overlay) {
      overlay.addEventListener("click", function () {
        sidebar.classList.remove("is-open");
        overlay.classList.remove("is-open");
        document.body.style.overflow = "";
      });
    }
  }

  function initDropdowns() {
    qsa("[data-dropdown]").forEach(function (wrap) {
      var trigger = qs("[data-dropdown-trigger]", wrap);
      if (!trigger) return;
      trigger.addEventListener("click", function (e) {
        e.stopPropagation();
        var open = wrap.classList.contains("open");
        qsa("[data-dropdown].open").forEach(function (el) { el.classList.remove("open"); });
        if (!open) wrap.classList.add("open");
      });
    });
    document.addEventListener("click", function () {
      qsa("[data-dropdown].open").forEach(function (el) { el.classList.remove("open"); });
    });
  }

  function initUserFilter() {
    var picker = qs("[data-user-picker]");
    if (!picker) return;

    var form = picker.tagName === "FORM" ? picker : qs("form", picker) || picker.closest("form");
    var codeInput = qs("[data-user-code-input]", picker);
    var nameFilter = qs("[data-user-filter-name]", picker);
    var codeFilter = qs("[data-user-filter-code]", picker);
    var topSearch = qs("[data-user-filter]");
    var results = qs("[data-user-results]", picker);
    var emptyEl = qs("[data-user-empty]", picker);
    var countEl = qs("[data-user-filter-count]", picker);
    var items = qsa(".user-suggest-item", results);
    var activeIndex = -1;

    function normalize(value) {
      return (value || "").toLowerCase().trim().replace(/\s+/g, " ");
    }

    function visibleItems() {
      return items.filter(function (item) {
        return !item.classList.contains("is-filtered-out");
      });
    }

    function setExpanded(open) {
      if (!results) return;
      results.classList.toggle("is-closed", !open);
      results.classList.toggle("is-open", open);
    }

    function clearActive() {
      items.forEach(function (item) { item.classList.remove("is-active"); });
      activeIndex = -1;
    }

    function setActive(index) {
      clearActive();
      var visible = visibleItems();
      if (!visible.length) return;
      if (index < 0) index = visible.length - 1;
      if (index >= visible.length) index = 0;
      activeIndex = index;
      visible[index].classList.add("is-active");
      visible[index].scrollIntoView({ block: "nearest" });
    }

    function selectUser(item) {
      if (!item || !codeInput || !form) return;
      codeInput.value = item.getAttribute("data-code") || "";
      form.submit();
    }

    function applyFilter() {
      var nameTerm = normalize(nameFilter && nameFilter.value);
      var codeTerm = normalize(codeFilter && codeFilter.value);
      var topTerm = normalize(topSearch && topSearch.value);
      var hasQuery = !!(nameTerm || codeTerm || topTerm);
      var visibleCount = 0;

      items.forEach(function (item) {
        var name = normalize(item.getAttribute("data-name"));
        var code = normalize(item.getAttribute("data-code"));
        var email = normalize(item.getAttribute("data-email"));
        var dept = normalize(item.getAttribute("data-dept"));

        var matchName = !nameTerm || name.indexOf(nameTerm) >= 0 || dept.indexOf(nameTerm) >= 0;
        var matchCode = !codeTerm || code.indexOf(codeTerm) >= 0;
        var matchTop = !topTerm
          || name.indexOf(topTerm) >= 0
          || code.indexOf(topTerm) >= 0
          || email.indexOf(topTerm) >= 0
          || dept.indexOf(topTerm) >= 0;

        var show = matchName && matchCode && matchTop;
        item.classList.toggle("is-filtered-out", !show);
        if (show) visibleCount += 1;
      });

      clearActive();

      if (!hasQuery) {
        setExpanded(false);
        if (emptyEl) emptyEl.classList.add("u-hidden");
        if (countEl) countEl.textContent = "Type a name or employee code to search.";
        return;
      }

      setExpanded(visibleCount > 0);
      if (emptyEl) emptyEl.classList.toggle("u-hidden", visibleCount > 0);
      if (countEl) {
        countEl.textContent = visibleCount > 0
          ? (visibleCount + " user" + (visibleCount === 1 ? "" : "s") + " found — select one.")
          : "No users match your search.";
      }

      if (visibleCount > 0) setActive(0);
    }

    function onKeyNav(e) {
      var visible = visibleItems();
      if (e.key === "ArrowDown") {
        e.preventDefault();
        if (visible.length) setActive(activeIndex + 1);
      } else if (e.key === "ArrowUp") {
        e.preventDefault();
        if (visible.length) setActive(activeIndex - 1);
      } else if (e.key === "Enter") {
        e.preventDefault();
        var chosen = visible[activeIndex] || (visible.length === 1 ? visible[0] : null);
        if (chosen) selectUser(chosen);
      } else if (e.key === "Escape") {
        if (nameFilter) nameFilter.value = "";
        if (codeFilter) codeFilter.value = "";
        if (topSearch) topSearch.value = "";
        applyFilter();
      }
    }

    [nameFilter, codeFilter, topSearch].forEach(function (el) {
      if (!el) return;
      el.addEventListener("input", applyFilter);
      el.addEventListener("keydown", onKeyNav);
    });

    if (topSearch) topSearch.placeholder = "Search name or code...";

    items.forEach(function (item) {
      item.addEventListener("click", function () { selectUser(item); });
      item.addEventListener("mouseenter", function () {
        var visible = visibleItems();
        setActive(visible.indexOf(item));
      });
    });

    applyFilter();
  }

  function initFlashFeedback() {
    var nodes = qsa("[data-flash-toast]");
    if (!nodes.length) return;

    nodes.forEach(function (node) {
      var type = (node.getAttribute("data-type") || "info").toLowerCase();
      var mode = (node.getAttribute("data-mode") || "").toLowerCase();
      var title = node.getAttribute("data-title") || "";
      var text = (node.textContent || "").trim();
      if (!text) return;

      // Hide inline duplicate alert if we show a dialog/toast
      var inlineAlert = node.previousElementSibling;
      if (inlineAlert && inlineAlert.classList && inlineAlert.classList.contains("alert")) {
        inlineAlert.classList.add("u-hidden");
      }

      if (type === "error" || mode === "dialog") {
        alertDialog({
          title: title || (type === "error" ? "Something went wrong" : "Notice"),
          text: text,
          icon: type === "error" ? "error" : type === "warning" ? "warning" : type === "success" ? "success" : "info"
        });
      } else if (type === "warning") {
        toast(text, "warning");
      } else {
        toast(text, type === "success" ? "success" : "info");
      }
    });
  }

  function initMenuToggles(root) {
    var scope = root || document;
    var form = qs("[data-menu-access-form]", scope);
    if (!form || form.getAttribute("data-menu-bound") === "1") return;
    form.setAttribute("data-menu-bound", "1");

    // Modern UX: stay on screen — AJAX save, toast feedback, no full-page reload.
    // Enable = instant save. Disable = confirm first (destructive).
    // Saves queue serially so rapid toggles don't overwrite each other.
    var statusEl = qs("[data-menu-save-status]", scope) || qs("[data-menu-save-status]", form);
    var saveQueue = Promise.resolve();
    var pendingSaves = 0;

    function setStatus(text, kind) {
      if (!statusEl) return;
      statusEl.textContent = text || "";
      statusEl.classList.remove("is-saving", "is-ok", "is-err");
      if (kind) statusEl.classList.add(kind);
    }

    function applyRowState(row, toggle, hidden, visibleHidden, on) {
      if (hidden) hidden.value = on ? "1" : "0";
      if (visibleHidden) visibleHidden.value = on ? "1" : "0";
      if (toggle) toggle.checked = on;
    }

    function saveMenuAccess(row, toggle, hidden, visibleHidden, on, previous, menuName) {
      applyRowState(row, toggle, hidden, visibleHidden, on);
      if (row) row.classList.add("is-saving");
      toggle.disabled = true;
      pendingSaves += 1;
      setStatus("Saving…", "is-saving");

      saveQueue = saveQueue.then(function () {
        var action = form.getAttribute("action") || "/Admin/SaveMenus";
        var body = new FormData(form);

        return fetch(action, {
          method: "POST",
          body: body,
          credentials: "same-origin",
          headers: {
            "Accept": "application/json",
            "X-Requested-With": "XMLHttpRequest"
          }
        })
          .then(function (res) {
            return res.json().then(function (data) {
              return { ok: res.ok, data: data || {} };
            }).catch(function () {
              return { ok: false, data: { success: false, message: "Unexpected server response." } };
            });
          })
          .then(function (result) {
            var success = !!(result.data && result.data.success);
            var message = (result.data && result.data.message) || (success ? "Saved." : "Save failed.");

            if (!result.ok || !success) {
              applyRowState(row, toggle, hidden, visibleHidden, previous);
              setStatus("Failed", "is-err");
              toast(message, "error");
              return;
            }

            setStatus("Saved", "is-ok");
            toast(
              on ? ("Enabled \"" + menuName + "\"") : ("Disabled \"" + menuName + "\""),
              "success"
            );
          })
          .catch(function () {
            applyRowState(row, toggle, hidden, visibleHidden, previous);
            setStatus("Failed", "is-err");
            toast("Network error — changes were not saved.", "error");
          })
          .finally(function () {
            pendingSaves = Math.max(0, pendingSaves - 1);
            if (row) row.classList.remove("is-saving");
            toggle.disabled = false;
            if (pendingSaves === 0) {
              window.setTimeout(function () {
                if (pendingSaves === 0) setStatus("", null);
              }, 1600);
            }
          });
      });
    }

    qsa("[data-menu-toggle]", form).forEach(function (toggle) {
      toggle.addEventListener("change", function () {
        if (toggle.disabled) {
          toggle.checked = !toggle.checked;
          return;
        }

        var row = toggle.closest("li");
        var hidden = row ? qs("[data-isenable-value]", row) : null;
        var visibleHidden = row ? qs('input[name$=".IsVisible"]', row) : null;
        var menuName = (
          toggle.getAttribute("data-menu-name")
          || ((qs(".menu-access-name", row) || {}).textContent)
          || "this menu"
        ).trim().replace(/"/g, "'");
        var on = !!toggle.checked;
        var previous = !on;

        function go() {
          saveMenuAccess(row, toggle, hidden, visibleHidden, on, previous, menuName);
        }

        // Destructive action only: confirm before disabling.
        if (!on) {
          confirmDialog({
            title: "Disable menu access?",
            text: "\"" + menuName + "\" will be turned off for this employee.",
            icon: "warning",
            confirmText: "Disable",
            confirmColor: COLORS.warning,
            focusCancel: true,
            cancelText: "Keep enabled"
          }).then(function (result) {
            if (!result.isConfirmed) {
              toggle.checked = previous;
              return;
            }
            go();
          });
          return;
        }

        go();
      });
    });
  }

  function initMenuExpand() {
    var panel = qs("[data-menu-expand]");
    var body = qs("[data-menu-expand-body]");
    var openBtn = qs("[data-open-menu-access]");
    if (!panel || !body || !openBtn) return;

    var labelEl = qs("[data-menu-access-label]", openBtn);
    var loaded = false;
    var closeTimer = null;

    var loadingHtml =
      '<div class="menu-expand-loading">' +
      '<div class="spinner" aria-hidden="true"></div>' +
      "<p>Loading…</p></div>";

    function userParams() {
      return {
        employeeId: openBtn.getAttribute("data-employee-id") || "",
        username: openBtn.getAttribute("data-username") || "",
        code: openBtn.getAttribute("data-code") || "",
        title: openBtn.getAttribute("data-title") || ""
      };
    }

    function setOpen(open) {
      if (closeTimer) {
        window.clearTimeout(closeTimer);
        closeTimer = null;
      }

      openBtn.classList.toggle("is-open", open);
      openBtn.setAttribute("aria-expanded", open ? "true" : "false");
      if (labelEl) labelEl.textContent = open ? "Hide Menu Access" : "Manage Menu Access";

      if (open) {
        panel.hidden = false;
        window.requestAnimationFrame(function () {
          panel.classList.add("is-open");
          panel.setAttribute("aria-hidden", "false");
          panel.scrollIntoView({ behavior: "smooth", block: "nearest" });
        });
        return;
      }

      panel.classList.remove("is-open");
      panel.setAttribute("aria-hidden", "true");
      closeTimer = window.setTimeout(function () {
        if (!panel.classList.contains("is-open")) panel.hidden = true;
      }, 420);
    }

    function closePanel() {
      setOpen(false);
    }

    function bindCloseButtons(root) {
      qsa("[data-menu-expand-close]", root || panel).forEach(function (el) {
        el.addEventListener("click", closePanel);
      });
    }

    function fetchHtml(url) {
      return fetch(url, {
        method: "GET",
        headers: {
          "X-Requested-With": "XMLHttpRequest",
          Accept: "text/html"
        },
        credentials: "same-origin"
      }).then(function (res) {
        if (!res.ok) throw new Error("Request failed (" + res.status + ").");
        return res.text();
      });
    }

    function showError(title, err) {
      loaded = false;
      body.innerHTML =
        '<div class="empty-state">' +
        '<div class="empty-icon"><i class="fa-solid fa-triangle-exclamation" aria-hidden="true"></i></div>' +
        "<h3>" + title + "</h3>" +
        "<p>" + (err && err.message ? err.message : "Please try again.") + "</p>" +
        '<button type="button" class="btn btn-secondary" data-menu-expand-close>Close</button>' +
        "</div>";
      bindCloseButtons(body);
      alertDialog({
        title: title,
        text: (err && err.message) || title,
        icon: "error"
      });
    }

    function wireStep(root) {
      bindCloseButtons(root);
      initMenuToggles(root);

      qsa("[data-select-app]", root).forEach(function (el) {
        function go() {
          loadModules(el.getAttribute("data-app-id") || "", el.getAttribute("data-app-name") || "");
        }
        el.addEventListener("click", go);
        el.addEventListener("keydown", function (e) {
          if (e.key === "Enter" || e.key === " ") {
            e.preventDefault();
            go();
          }
        });
      });

      qsa("[data-select-module]", root).forEach(function (btn) {
        btn.addEventListener("click", function () {
          loadMenus(
            btn.getAttribute("data-app-id") || "",
            btn.getAttribute("data-app-name") || "",
            btn.getAttribute("data-module-id") || "",
            btn.getAttribute("data-module-name") || ""
          );
        });
      });

      qsa("[data-back-apps]", root).forEach(function (btn) {
        btn.addEventListener("click", function () { loadApps(true); });
      });

      qsa("[data-back-modules]", root).forEach(function (btn) {
        btn.addEventListener("click", function () {
          loadModules(btn.getAttribute("data-app-id") || "", btn.getAttribute("data-app-name") || "");
        });
      });
    }

    function loadApps(forceReload) {
      setOpen(true);
      if (loaded && !forceReload) return;

      body.innerHTML = loadingHtml.replace("Loading…", "Loading apps…");
      var p = userParams();
      var url = "/Admin/MenusPanel?" + new URLSearchParams(p).toString();

      fetchHtml(url)
        .then(function (html) {
          body.innerHTML = html;
          loaded = true;
          wireStep(body);
        })
        .catch(function (err) {
          showError("Unable to load apps", err);
        });
    }

    function loadModules(appId, appName) {
      setOpen(true);
      body.innerHTML = loadingHtml.replace("Loading…", "Loading modules…");
      var p = userParams();
      p.appId = appId || "";
      p.appName = appName || "";
      var url = "/Admin/MenuModulesPanel?" + new URLSearchParams(p).toString();

      fetchHtml(url)
        .then(function (html) {
          body.innerHTML = html;
          loaded = true;
          wireStep(body);
        })
        .catch(function (err) {
          showError("Unable to load modules", err);
        });
    }

    function loadMenus(appId, appName, moduleId, moduleName) {
      setOpen(true);
      body.innerHTML = loadingHtml.replace("Loading…", "Loading menus…");
      var p = userParams();
      p.appId = appId || "";
      p.appName = appName || "";
      p.moduleId = moduleId || "";
      p.moduleName = moduleName || "";
      var url = "/Admin/MenuListPanel?" + new URLSearchParams(p).toString();

      fetchHtml(url)
        .then(function (html) {
          body.innerHTML = html;
          loaded = true;
          wireStep(body);
        })
        .catch(function (err) {
          showError("Unable to load menus", err);
        });
    }

    openBtn.addEventListener("click", function () {
      if (panel.classList.contains("is-open")) {
        closePanel();
        return;
      }
      loadApps(false);
    });

    bindCloseButtons(panel);

    document.addEventListener("keydown", function (e) {
      if (e.key === "Escape" && panel.classList.contains("is-open")) {
        closePanel();
      }
    });

    // After save redirect (?menus=1), restore to menus step when app/module ids exist.
    if (openBtn.getAttribute("data-auto-open") === "true") {
      var appId = openBtn.getAttribute("data-restore-app-id") || "";
      var moduleId = openBtn.getAttribute("data-restore-module-id") || "";
      if (appId && moduleId) {
        loadMenus(
          appId,
          openBtn.getAttribute("data-restore-app-name") || "",
          moduleId,
          openBtn.getAttribute("data-restore-module-name") || ""
        );
      } else if (appId) {
        loadModules(appId, openBtn.getAttribute("data-restore-app-name") || "");
      } else {
        loadApps(true);
      }
    }
  }

  function initLogoutConfirm() {
    qsa("[data-logout-form]").forEach(function (form) {
      form.addEventListener("submit", function (e) {
        e.preventDefault();
        confirmDialog({
          title: "Sign out?",
          text: "You will need to sign in again to continue using the admin panel.",
          icon: "warning",
          confirmText: "Sign out",
          confirmColor: COLORS.danger,
          focusCancel: true,
          cancelText: "Stay signed in"
        }).then(function (result) {
          if (result.isConfirmed) form.submit();
        });
      });
    });
  }

  function initAuthFormHints() {
    var loginForm = qs("[data-login-form]");
    if (loginForm) {
      loginForm.addEventListener("submit", function (e) {
        var email = qs("[name='Email']", loginForm);
        var password = qs("[name='Password']", loginForm);
        if (email && !(email.value || "").trim()) {
          e.preventDefault();
          alertDialog({ title: "Email required", text: "Please enter your administrator email to sign in.", icon: "warning" });
          email.focus();
          return;
        }
        if (password && !(password.value || "").trim()) {
          e.preventDefault();
          alertDialog({ title: "Password required", text: "Please enter your password to continue.", icon: "warning" });
          password.focus();
        }
      });
    }

    var summary = qs(".validation-summary-errors");
    if (summary) {
      var msg = (summary.textContent || "").replace(/\s+/g, " ").trim();
      if (msg && msg.toLowerCase() !== "error") {
        alertDialog({ title: "Please check your details", text: msg, icon: "error" });
      }
    }
  }

  document.addEventListener("DOMContentLoaded", function () {
    initSidebar();
    initDropdowns();
    initUserFilter();
    initMenuToggles();
    initMenuExpand();
    initLogoutConfirm();
    initAuthFormHints();
    initFlashFeedback();
  });

  window.BhNotify = {
    toast: toast,
    alert: alertDialog,
    confirm: confirmDialog,
    loading: loadingDialog,
    closeLoading: closeLoading
  };

  window.confirmAdminAction = function (form, title, message, actionOf) {
    if (window.event) window.event.preventDefault();
    var meta = actionMeta(actionOf);
    confirmDialog({
      title: title || meta.title,
      text: message || meta.text,
      icon: meta.icon,
      confirmText: meta.confirmText,
      confirmColor: meta.confirmColor,
      focusCancel: !!meta.focusCancel,
      cancelText: "Cancel"
    }).then(function (result) {
      if (!result.isConfirmed) return;
      loadingDialog("Working", "Applying admin action…");
      form.submit();
    });
    return false;
  };
})();
