package defpackage;

import android.content.Context;
import android.view.Menu;
import android.view.MenuInflater;
import android.view.MenuItem;
import android.view.View;
import androidx.appcompat.app.i;
import androidx.appcompat.view.ActionMode;
import androidx.appcompat.view.menu.MenuBuilder;
import androidx.appcompat.widget.ActionBarContextView;
import java.lang.ref.WeakReference;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class cf2 extends ActionMode implements MenuBuilder.Callback {
    public final Context c;
    public final MenuBuilder d;
    public ActionMode.Callback e;
    public WeakReference f;
    public final /* synthetic */ i g;

    public cf2(i iVar, Context context, ActionMode.Callback callback) {
        this.g = iVar;
        this.c = context;
        this.e = callback;
        MenuBuilder defaultShowAsAction = new MenuBuilder(context).setDefaultShowAsAction(1);
        this.d = defaultShowAsAction;
        defaultShowAsAction.setCallback(this);
    }

    @Override // androidx.appcompat.view.ActionMode
    public final void finish() {
        i iVar = this.g;
        if (iVar.n != this) {
            return;
        }
        boolean z = iVar.v;
        boolean z2 = iVar.w;
        if (z || z2) {
            iVar.o = this;
            iVar.p = this.e;
        } else {
            this.e.onDestroyActionMode(this);
        }
        this.e = null;
        iVar.b(false);
        ActionBarContextView actionBarContextView = iVar.g;
        if (actionBarContextView.e == null) {
            actionBarContextView.g();
        }
        iVar.d.setHideOnContentScrollEnabled(iVar.B);
        iVar.n = null;
    }

    @Override // androidx.appcompat.view.ActionMode
    public final View getCustomView() {
        WeakReference weakReference = this.f;
        if (weakReference != null) {
            return (View) weakReference.get();
        }
        return null;
    }

    @Override // androidx.appcompat.view.ActionMode
    public final Menu getMenu() {
        return this.d;
    }

    @Override // androidx.appcompat.view.ActionMode
    public final MenuInflater getMenuInflater() {
        return new rz1(this.c);
    }

    @Override // androidx.appcompat.view.ActionMode
    public final CharSequence getSubtitle() {
        return this.g.g.getSubtitle();
    }

    @Override // androidx.appcompat.view.ActionMode
    public final CharSequence getTitle() {
        return this.g.g.getTitle();
    }

    @Override // androidx.appcompat.view.ActionMode
    public final void invalidate() {
        if (this.g.n != this) {
            return;
        }
        MenuBuilder menuBuilder = this.d;
        menuBuilder.stopDispatchingItemsChanged();
        try {
            this.e.onPrepareActionMode(this, menuBuilder);
        } finally {
            menuBuilder.startDispatchingItemsChanged();
        }
    }

    @Override // androidx.appcompat.view.ActionMode
    public final boolean isTitleOptional() {
        return this.g.g.m;
    }

    @Override // androidx.appcompat.view.menu.MenuBuilder.Callback
    public final boolean onMenuItemSelected(MenuBuilder menuBuilder, MenuItem menuItem) {
        ActionMode.Callback callback = this.e;
        if (callback != null) {
            return callback.onActionItemClicked(this, menuItem);
        }
        return false;
    }

    @Override // androidx.appcompat.view.menu.MenuBuilder.Callback
    public final void onMenuModeChange(MenuBuilder menuBuilder) {
        if (this.e == null) {
            return;
        }
        invalidate();
        this.g.g.h();
    }

    @Override // androidx.appcompat.view.ActionMode
    public final void setCustomView(View view) {
        this.g.g.setCustomView(view);
        this.f = new WeakReference(view);
    }

    @Override // androidx.appcompat.view.ActionMode
    public final void setSubtitle(int i) {
        setSubtitle(this.g.a.getResources().getString(i));
    }

    @Override // androidx.appcompat.view.ActionMode
    public final void setTitle(int i) {
        setTitle(this.g.a.getResources().getString(i));
    }

    @Override // androidx.appcompat.view.ActionMode
    public final void setTitleOptionalHint(boolean z) {
        super.setTitleOptionalHint(z);
        this.g.g.setTitleOptional(z);
    }

    @Override // androidx.appcompat.view.ActionMode
    public final void setSubtitle(CharSequence charSequence) {
        this.g.g.setSubtitle(charSequence);
    }

    @Override // androidx.appcompat.view.ActionMode
    public final void setTitle(CharSequence charSequence) {
        this.g.g.setTitle(charSequence);
    }
}
