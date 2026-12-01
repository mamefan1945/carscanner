package defpackage;

import android.view.Menu;
import android.view.MenuItem;
import androidx.appcompat.app.AppCompatCallback;
import androidx.appcompat.app.e;
import androidx.appcompat.view.ActionMode;
import androidx.core.view.ViewCompat;
import androidx.core.view.ViewPropertyAnimatorCompat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class m8 implements ActionMode.Callback {
    public final ActionMode.Callback a;
    public final /* synthetic */ e b;

    public m8(e eVar, ActionMode.Callback callback) {
        this.b = eVar;
        this.a = callback;
    }

    @Override // androidx.appcompat.view.ActionMode.Callback
    public final boolean onActionItemClicked(ActionMode actionMode, MenuItem menuItem) {
        return this.a.onActionItemClicked(actionMode, menuItem);
    }

    @Override // androidx.appcompat.view.ActionMode.Callback
    public final boolean onCreateActionMode(ActionMode actionMode, Menu menu) {
        return this.a.onCreateActionMode(actionMode, menu);
    }

    @Override // androidx.appcompat.view.ActionMode.Callback
    public final void onDestroyActionMode(ActionMode actionMode) {
        this.a.onDestroyActionMode(actionMode);
        e eVar = this.b;
        if (eVar.w != null) {
            eVar.l.getDecorView().removeCallbacks(eVar.x);
        }
        if (eVar.v != null) {
            ViewPropertyAnimatorCompat viewPropertyAnimatorCompat = eVar.y;
            if (viewPropertyAnimatorCompat != null) {
                viewPropertyAnimatorCompat.cancel();
            }
            ViewPropertyAnimatorCompat viewPropertyAnimatorCompatAlpha = ViewCompat.animate(eVar.v).alpha(qf.HUE_RED);
            eVar.y = viewPropertyAnimatorCompatAlpha;
            viewPropertyAnimatorCompatAlpha.setListener(new i8(this, (byte) 1));
        }
        AppCompatCallback appCompatCallback = eVar.n;
        if (appCompatCallback != null) {
            appCompatCallback.onSupportActionModeFinished(eVar.u);
        }
        eVar.u = null;
        ViewCompat.requestApplyInsets(eVar.B);
        eVar.B();
    }

    @Override // androidx.appcompat.view.ActionMode.Callback
    public final boolean onPrepareActionMode(ActionMode actionMode, Menu menu) {
        ViewCompat.requestApplyInsets(this.b.B);
        return this.a.onPrepareActionMode(actionMode, menu);
    }
}
