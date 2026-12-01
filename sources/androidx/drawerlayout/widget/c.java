package androidx.drawerlayout.widget;

import android.view.View;
import defpackage.d72;
import defpackage.k2;
import defpackage.qf;
import defpackage.ub2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c extends d72 {
    public final byte h;
    public ub2 i;
    public final k2 j = new k2(this, 13);
    public final /* synthetic */ DrawerLayout k;

    /* JADX WARN: Multi-variable type inference failed */
    public c(DrawerLayout drawerLayout, int i) {
        this.k = drawerLayout;
        this.h = i;
    }

    @Override // defpackage.d72
    public final boolean A(int i, View view) {
        DrawerLayout drawerLayout = this.k;
        return drawerLayout.isDrawerView(view) && drawerLayout.checkDrawerViewAbsoluteGravity(view, this.h) && drawerLayout.getDrawerLockMode(view) == 0;
    }

    @Override // defpackage.d72
    public final int f(int i, View view) {
        DrawerLayout drawerLayout = this.k;
        if (drawerLayout.checkDrawerViewAbsoluteGravity(view, 3)) {
            return Math.max(-view.getWidth(), Math.min(i, 0));
        }
        int width = drawerLayout.getWidth();
        return Math.max(width - view.getWidth(), Math.min(i, width));
    }

    @Override // defpackage.d72
    public final int g(int i, View view) {
        return view.getTop();
    }

    @Override // defpackage.d72
    public final int n(View view) {
        if (this.k.isDrawerView(view)) {
            return view.getWidth();
        }
        return 0;
    }

    @Override // defpackage.d72
    public final void r(int i, int i2) {
        int i3 = i & 1;
        DrawerLayout drawerLayout = this.k;
        View viewFindDrawerWithGravity = i3 == 1 ? drawerLayout.findDrawerWithGravity(3) : drawerLayout.findDrawerWithGravity(5);
        if (viewFindDrawerWithGravity == null || drawerLayout.getDrawerLockMode(viewFindDrawerWithGravity) != 0) {
            return;
        }
        this.i.c(i2, viewFindDrawerWithGravity);
    }

    @Override // defpackage.d72
    public final void s(int i) {
        this.k.postDelayed(this.j, 160L);
    }

    @Override // defpackage.d72
    public final void t(int i, View view) {
        ((DrawerLayout.LayoutParams) view.getLayoutParams()).b = false;
        int i2 = this.h == 3 ? 5 : 3;
        DrawerLayout drawerLayout = this.k;
        View viewFindDrawerWithGravity = drawerLayout.findDrawerWithGravity(i2);
        if (viewFindDrawerWithGravity != null) {
            drawerLayout.closeDrawer(viewFindDrawerWithGravity);
        }
    }

    @Override // defpackage.d72
    public final void u(int i) {
        this.k.updateDrawerState(i, this.i.t);
    }

    @Override // defpackage.d72
    public final void v(View view, int i, int i2) {
        int width = view.getWidth();
        DrawerLayout drawerLayout = this.k;
        float width2 = (drawerLayout.checkDrawerViewAbsoluteGravity(view, 3) ? i + width : drawerLayout.getWidth() - i) / width;
        drawerLayout.setDrawerViewOffset(view, width2);
        view.setVisibility(width2 == qf.HUE_RED ? 4 : 0);
        drawerLayout.invalidate();
    }

    @Override // defpackage.d72
    public final void w(View view, float f, float f2) {
        int i;
        DrawerLayout drawerLayout = this.k;
        float drawerViewOffset = drawerLayout.getDrawerViewOffset(view);
        int width = view.getWidth();
        if (drawerLayout.checkDrawerViewAbsoluteGravity(view, 3)) {
            i = (f > qf.HUE_RED || (f == qf.HUE_RED && drawerViewOffset > 0.5f)) ? 0 : -width;
        } else {
            int width2 = drawerLayout.getWidth();
            if (f < qf.HUE_RED || (f == qf.HUE_RED && drawerViewOffset > 0.5f)) {
                width2 -= width;
            }
            i = width2;
        }
        this.i.r(i, view.getTop());
        drawerLayout.invalidate();
    }
}
