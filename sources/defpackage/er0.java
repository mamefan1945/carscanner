package defpackage;

import android.view.View;
import android.view.ViewGroup;
import androidx.coordinatorlayout.widget.CoordinatorLayout;
import com.google.android.material.sidesheet.SideSheetBehavior;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class er0 extends pl0 {
    public final /* synthetic */ byte g;
    public final SideSheetBehavior h;

    public /* synthetic */ er0(SideSheetBehavior sideSheetBehavior, byte b) {
        this.g = b;
        this.h = sideSheetBehavior;
    }

    @Override // defpackage.pl0
    public final boolean G(View view, float f) {
        byte b = this.g;
        SideSheetBehavior sideSheetBehavior = this.h;
        switch (b) {
            case 0:
                return Math.abs((f * sideSheetBehavior.k) + ((float) view.getLeft())) > 0.5f;
            default:
                return Math.abs((f * sideSheetBehavior.k) + ((float) view.getRight())) > 0.5f;
        }
    }

    @Override // defpackage.pl0
    public final void J(ViewGroup.MarginLayoutParams marginLayoutParams, int i) {
        switch (this.g) {
            case 0:
                marginLayoutParams.leftMargin = i;
                break;
            default:
                marginLayoutParams.rightMargin = i;
                break;
        }
    }

    @Override // defpackage.pl0
    public final void K(ViewGroup.MarginLayoutParams marginLayoutParams, int i, int i2) {
        byte b = this.g;
        SideSheetBehavior sideSheetBehavior = this.h;
        switch (b) {
            case 0:
                if (i <= sideSheetBehavior.m) {
                    marginLayoutParams.leftMargin = i2;
                }
                break;
            default:
                int i3 = sideSheetBehavior.m;
                if (i <= i3) {
                    marginLayoutParams.rightMargin = i3 - i;
                }
                break;
        }
    }

    @Override // defpackage.pl0
    public final int a(ViewGroup.MarginLayoutParams marginLayoutParams) {
        switch (this.g) {
            case 0:
                return marginLayoutParams.leftMargin;
            default:
                return marginLayoutParams.rightMargin;
        }
    }

    @Override // defpackage.pl0
    public final float b(int i) {
        switch (this.g) {
            case 0:
                float fO = o();
                return (i - fO) / (n() - fO);
            default:
                float f = this.h.m;
                return (f - i) / (f - n());
        }
    }

    @Override // defpackage.pl0
    public final int m(ViewGroup.MarginLayoutParams marginLayoutParams) {
        switch (this.g) {
            case 0:
                return marginLayoutParams.leftMargin;
            default:
                return marginLayoutParams.rightMargin;
        }
    }

    @Override // defpackage.pl0
    public final int n() {
        byte b = this.g;
        SideSheetBehavior sideSheetBehavior = this.h;
        switch (b) {
            case 0:
                return Math.max(0, sideSheetBehavior.n + sideSheetBehavior.o);
            default:
                return Math.max(0, (sideSheetBehavior.m - sideSheetBehavior.l) - sideSheetBehavior.o);
        }
    }

    @Override // defpackage.pl0
    public final int o() {
        byte b = this.g;
        SideSheetBehavior sideSheetBehavior = this.h;
        switch (b) {
            case 0:
                return (-sideSheetBehavior.l) - sideSheetBehavior.o;
            default:
                return sideSheetBehavior.m;
        }
    }

    @Override // defpackage.pl0
    public final int p() {
        byte b = this.g;
        SideSheetBehavior sideSheetBehavior = this.h;
        switch (b) {
            case 0:
                return sideSheetBehavior.o;
            default:
                return sideSheetBehavior.m;
        }
    }

    @Override // defpackage.pl0
    public final int q() {
        switch (this.g) {
            case 0:
                return -this.h.l;
            default:
                return n();
        }
    }

    @Override // defpackage.pl0
    public final int r(View view) {
        byte b = this.g;
        SideSheetBehavior sideSheetBehavior = this.h;
        switch (b) {
            case 0:
                return view.getRight() + sideSheetBehavior.o;
            default:
                return view.getLeft() - sideSheetBehavior.o;
        }
    }

    @Override // defpackage.pl0
    public final int s(CoordinatorLayout coordinatorLayout) {
        switch (this.g) {
            case 0:
                return coordinatorLayout.getLeft();
            default:
                return coordinatorLayout.getRight();
        }
    }

    @Override // defpackage.pl0
    public final int t() {
        switch (this.g) {
            case 0:
                return 1;
            default:
                return 0;
        }
    }

    @Override // defpackage.pl0
    public final boolean w(float f) {
        switch (this.g) {
            case 0:
                return f > qf.HUE_RED;
            default:
                return f < qf.HUE_RED;
        }
    }

    @Override // defpackage.pl0
    public final boolean y(View view) {
        switch (this.g) {
            case 0:
                return view.getRight() < (n() - o()) / 2;
            default:
                return view.getLeft() > (n() + this.h.m) / 2;
        }
    }

    @Override // defpackage.pl0
    public final boolean z(float f, float f2) {
        switch (this.g) {
            case 0:
                return Math.abs(f) > Math.abs(f2) && Math.abs(f) > 500.0f;
            default:
                return Math.abs(f) > Math.abs(f2) && Math.abs(f) > 500.0f;
        }
    }
}
