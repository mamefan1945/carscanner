package defpackage;

import android.view.ActionMode;
import android.view.KeyEvent;
import android.view.Menu;
import android.view.View;
import android.view.Window;
import androidx.appcompat.app.ActionBar;
import androidx.appcompat.app.e;
import androidx.appcompat.app.g;
import androidx.appcompat.view.b;
import androidx.appcompat.view.menu.MenuBuilder;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class r8 extends af2 {
    public k11 b;
    public boolean c;
    public boolean d;
    public boolean e;
    public final /* synthetic */ e f;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public r8(e eVar, Window.Callback callback) {
        super(callback);
        this.f = eVar;
    }

    public final void a(Window.Callback callback) {
        try {
            this.c = true;
            callback.onContentChanged();
        } finally {
            this.c = false;
        }
    }

    @Override // android.view.Window.Callback
    public final boolean dispatchKeyEvent(KeyEvent keyEvent) {
        boolean z = this.d;
        Window.Callback callback = this.a;
        if (z) {
            return callback.dispatchKeyEvent(keyEvent);
        }
        return this.f.m(keyEvent) || callback.dispatchKeyEvent(keyEvent);
    }

    @Override // android.view.Window.Callback
    public final boolean dispatchKeyShortcutEvent(KeyEvent keyEvent) {
        if (!this.a.dispatchKeyShortcutEvent(keyEvent)) {
            int keyCode = keyEvent.getKeyCode();
            e eVar = this.f;
            eVar.u();
            ActionBar actionBar = eVar.o;
            if (actionBar == null || !actionBar.onKeyShortcut(keyCode, keyEvent)) {
                w8 w8Var = eVar.N;
                if (w8Var == null || !eVar.y(w8Var, keyEvent.getKeyCode(), keyEvent)) {
                    if (eVar.N == null) {
                        w8 w8VarT = eVar.t(0);
                        eVar.z(w8VarT, keyEvent);
                        boolean zY = eVar.y(w8VarT, keyEvent.getKeyCode(), keyEvent);
                        w8VarT.k = false;
                        if (zY) {
                        }
                    }
                    return false;
                }
                w8 w8Var2 = eVar.N;
                if (w8Var2 != null) {
                    w8Var2.l = true;
                    return true;
                }
            }
        }
        return true;
    }

    @Override // android.view.Window.Callback
    public final void onContentChanged() {
        if (this.c) {
            this.a.onContentChanged();
        }
    }

    @Override // android.view.Window.Callback
    public final boolean onCreatePanelMenu(int i, Menu menu) {
        if (i != 0 || (menu instanceof MenuBuilder)) {
            return this.a.onCreatePanelMenu(i, menu);
        }
        return false;
    }

    @Override // android.view.Window.Callback
    public final View onCreatePanelView(int i) {
        k11 k11Var = this.b;
        if (k11Var != null) {
            View view = i == 0 ? new View(((g) k11Var.b).a.a.getContext()) : null;
            if (view != null) {
                return view;
            }
        }
        return this.a.onCreatePanelView(i);
    }

    @Override // defpackage.af2, android.view.Window.Callback
    public final boolean onMenuOpened(int i, Menu menu) {
        super.onMenuOpened(i, menu);
        if (i == 108) {
            e eVar = this.f;
            eVar.u();
            ActionBar actionBar = eVar.o;
            if (actionBar != null) {
                actionBar.dispatchMenuVisibilityChanged(true);
            }
        }
        return true;
    }

    @Override // defpackage.af2, android.view.Window.Callback
    public final void onPanelClosed(int i, Menu menu) {
        if (this.e) {
            this.a.onPanelClosed(i, menu);
            return;
        }
        super.onPanelClosed(i, menu);
        e eVar = this.f;
        if (i == 108) {
            eVar.u();
            ActionBar actionBar = eVar.o;
            if (actionBar != null) {
                actionBar.dispatchMenuVisibilityChanged(false);
                return;
            }
            return;
        }
        if (i == 0) {
            w8 w8VarT = eVar.t(i);
            if (w8VarT.m) {
                eVar.k(w8VarT, false);
            }
        }
    }

    @Override // android.view.Window.Callback
    public final boolean onPreparePanel(int i, View view, Menu menu) {
        MenuBuilder menuBuilder = menu instanceof MenuBuilder ? (MenuBuilder) menu : null;
        if (i == 0 && menuBuilder == null) {
            return false;
        }
        if (menuBuilder != null) {
            menuBuilder.setOverrideVisibleItems(true);
        }
        k11 k11Var = this.b;
        if (k11Var != null && i == 0) {
            g gVar = (g) k11Var.b;
            if (!gVar.d) {
                gVar.a.n = true;
                gVar.d = true;
            }
        }
        boolean zOnPreparePanel = this.a.onPreparePanel(i, view, menu);
        if (menuBuilder != null) {
            menuBuilder.setOverrideVisibleItems(false);
        }
        return zOnPreparePanel;
    }

    @Override // defpackage.af2, android.view.Window.Callback
    public final void onProvideKeyboardShortcuts(List list, Menu menu, int i) {
        MenuBuilder menuBuilder = this.f.t(0).h;
        if (menuBuilder != null) {
            super.onProvideKeyboardShortcuts(list, menuBuilder, i);
        } else {
            super.onProvideKeyboardShortcuts(list, menu, i);
        }
    }

    @Override // android.view.Window.Callback
    public final ActionMode onWindowStartingActionMode(ActionMode.Callback callback, int i) {
        e eVar = this.f;
        if (!eVar.z || i != 0) {
            return xe2.b(this.a, callback, i);
        }
        b bVar = new b(eVar.k, callback);
        androidx.appcompat.view.ActionMode actionModeStartSupportActionMode = eVar.startSupportActionMode(bVar);
        if (actionModeStartSupportActionMode != null) {
            return bVar.a(actionModeStartSupportActionMode);
        }
        return null;
    }

    @Override // android.view.Window.Callback
    public final ActionMode onWindowStartingActionMode(ActionMode.Callback callback) {
        return null;
    }
}
