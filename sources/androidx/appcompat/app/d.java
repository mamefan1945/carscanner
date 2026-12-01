package androidx.appcompat.app;

import android.content.Context;
import android.graphics.drawable.Drawable;
import defpackage.a32;
import defpackage.of1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class d implements ActionBarDrawerToggle.Delegate {
    public final /* synthetic */ e a;

    public d(e eVar) {
        this.a = eVar;
    }

    @Override // androidx.appcompat.app.ActionBarDrawerToggle.Delegate
    public final Context getActionBarThemedContext() {
        return this.a.q();
    }

    @Override // androidx.appcompat.app.ActionBarDrawerToggle.Delegate
    public final Drawable getThemeUpIndicator() {
        a32 a32VarE = a32.e(this.a.q(), null, new int[]{of1.homeAsUpIndicator});
        Drawable drawableB = a32VarE.b(0);
        a32VarE.g();
        return drawableB;
    }

    @Override // androidx.appcompat.app.ActionBarDrawerToggle.Delegate
    public final boolean isNavigationVisible() {
        e eVar = this.a;
        eVar.u();
        ActionBar actionBar = eVar.o;
        return (actionBar == null || (actionBar.getDisplayOptions() & 4) == 0) ? false : true;
    }

    @Override // androidx.appcompat.app.ActionBarDrawerToggle.Delegate
    public final void setActionBarDescription(int i) {
        e eVar = this.a;
        eVar.u();
        ActionBar actionBar = eVar.o;
        if (actionBar != null) {
            actionBar.setHomeActionContentDescription(i);
        }
    }

    @Override // androidx.appcompat.app.ActionBarDrawerToggle.Delegate
    public final void setActionBarUpIndicator(Drawable drawable, int i) {
        e eVar = this.a;
        eVar.u();
        ActionBar actionBar = eVar.o;
        if (actionBar != null) {
            actionBar.setHomeAsUpIndicator(drawable);
            actionBar.setHomeActionContentDescription(i);
        }
    }
}
