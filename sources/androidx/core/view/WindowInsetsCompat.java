package androidx.core.view;

import android.graphics.Rect;
import android.os.Build;
import android.view.View;
import android.view.WindowInsets;
import androidx.core.graphics.Insets;
import defpackage.b2;
import defpackage.hf2;
import defpackage.jf2;
import defpackage.jj1;
import defpackage.kf2;
import defpackage.lf2;
import defpackage.mf2;
import defpackage.nf2;
import defpackage.of2;
import defpackage.pf2;
import defpackage.qf2;
import defpackage.rf2;
import defpackage.sf2;
import defpackage.tf2;
import java.util.List;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class WindowInsetsCompat {
    public static final WindowInsetsCompat CONSUMED;
    public final n a;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Type {
        private Type() {
        }

        public static int a(int i) {
            if (i == 1) {
                return 0;
            }
            if (i == 2) {
                return 1;
            }
            if (i == 4) {
                return 2;
            }
            if (i == 8) {
                return 3;
            }
            if (i == 16) {
                return 4;
            }
            if (i == 32) {
                return 5;
            }
            if (i == 64) {
                return 6;
            }
            if (i == 128) {
                return 7;
            }
            if (i == 256) {
                return 8;
            }
            if (i == 512) {
                return 9;
            }
            jj1.h(b2.j(i, "type needs to be >= FIRST and <= LAST, type="));
            return 0;
        }

        public static int captionBar() {
            return 4;
        }

        public static int displayCutout() {
            return 128;
        }

        public static int ime() {
            return 8;
        }

        public static int mandatorySystemGestures() {
            return 32;
        }

        public static int navigationBars() {
            return 2;
        }

        public static int statusBars() {
            return 1;
        }

        public static int systemBars() {
            return 519;
        }

        public static int systemGestures() {
            return 16;
        }

        public static int systemOverlays() {
            return 512;
        }

        public static int tappableElement() {
            return 64;
        }
    }

    static {
        int i = Build.VERSION.SDK_INT;
        if (i >= 34) {
            CONSUMED = m.x;
        } else if (i >= 30) {
            CONSUMED = l.w;
        } else {
            CONSUMED = n.b;
        }
    }

    public WindowInsetsCompat(WindowInsetsCompat windowInsetsCompat) {
        if (windowInsetsCompat == null) {
            this.a = new n(this);
            return;
        }
        n nVar = windowInsetsCompat.a;
        int i = Build.VERSION.SDK_INT;
        if (i >= 35 && (nVar instanceof tf2)) {
            this.a = new tf2(this, (tf2) nVar);
        } else if (i >= 34 && (nVar instanceof m)) {
            this.a = new m(this, (m) nVar);
        } else if (i >= 31 && (nVar instanceof sf2)) {
            this.a = new sf2(this, (sf2) nVar);
        } else if (i >= 30 && (nVar instanceof l)) {
            this.a = new l(this, (l) nVar);
        } else if (i >= 29 && (nVar instanceof rf2)) {
            this.a = new rf2(this, (rf2) nVar);
        } else if (i >= 28 && (nVar instanceof qf2)) {
            this.a = new qf2(this, (qf2) nVar);
        } else if (nVar instanceof pf2) {
            this.a = new pf2(this, (pf2) nVar);
        } else if (nVar instanceof k) {
            this.a = new k(this, (k) nVar);
        } else {
            this.a = new n(this);
        }
        nVar.e(this);
    }

    public static Insets a(Insets insets, int i, int i2, int i3, int i4) {
        int iMax = Math.max(0, insets.left - i);
        int iMax2 = Math.max(0, insets.top - i2);
        int iMax3 = Math.max(0, insets.right - i3);
        int iMax4 = Math.max(0, insets.bottom - i4);
        return (iMax == i && iMax2 == i2 && iMax3 == i3 && iMax4 == i4) ? insets : Insets.of(iMax, iMax2, iMax3, iMax4);
    }

    public static WindowInsetsCompat toWindowInsetsCompat(WindowInsets windowInsets, View view) {
        windowInsets.getClass();
        WindowInsetsCompat windowInsetsCompat = new WindowInsetsCompat(windowInsets);
        if (view != null && view.isAttachedToWindow()) {
            WindowInsetsCompat rootWindowInsets = ViewCompat.getRootWindowInsets(view);
            n nVar = windowInsetsCompat.a;
            nVar.B(rootWindowInsets);
            View rootView = view.getRootView();
            nVar.d(rootView);
            nVar.s(rootView);
            nVar.t();
            nVar.D(view.getWindowSystemUiVisibility());
        }
        return windowInsetsCompat;
    }

    @Deprecated
    public WindowInsetsCompat consumeDisplayCutout() {
        return this.a.a();
    }

    @Deprecated
    public WindowInsetsCompat consumeStableInsets() {
        return this.a.b();
    }

    @Deprecated
    public WindowInsetsCompat consumeSystemWindowInsets() {
        return this.a.c();
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (obj instanceof WindowInsetsCompat) {
            return Objects.equals(this.a, ((WindowInsetsCompat) obj).a);
        }
        return false;
    }

    public List<Rect> getBoundingRects(int i) {
        return this.a.f(i);
    }

    public List<Rect> getBoundingRectsIgnoringVisibility(int i) {
        return this.a.g(i);
    }

    public DisplayCutoutCompat getDisplayCutout() {
        return this.a.h();
    }

    public DisplayShapeCompat getDisplayShape() {
        return this.a.i();
    }

    public Insets getInsets(int i) {
        return this.a.j(i);
    }

    public Insets getInsetsIgnoringVisibility(int i) {
        return this.a.k(i);
    }

    @Deprecated
    public Insets getMandatorySystemGestureInsets() {
        return this.a.l();
    }

    public Rect getPrivacyIndicatorBounds() {
        return this.a.m();
    }

    public RoundedCornerCompat getRoundedCorner(int i) {
        return this.a.n(i);
    }

    @Deprecated
    public int getStableInsetBottom() {
        return this.a.o().bottom;
    }

    @Deprecated
    public int getStableInsetLeft() {
        return this.a.o().left;
    }

    @Deprecated
    public int getStableInsetRight() {
        return this.a.o().right;
    }

    @Deprecated
    public int getStableInsetTop() {
        return this.a.o().top;
    }

    @Deprecated
    public Insets getStableInsets() {
        return this.a.o();
    }

    @Deprecated
    public Insets getSystemGestureInsets() {
        return this.a.p();
    }

    @Deprecated
    public int getSystemWindowInsetBottom() {
        return this.a.q().bottom;
    }

    @Deprecated
    public int getSystemWindowInsetLeft() {
        return this.a.q().left;
    }

    @Deprecated
    public int getSystemWindowInsetRight() {
        return this.a.q().right;
    }

    @Deprecated
    public int getSystemWindowInsetTop() {
        return this.a.q().top;
    }

    @Deprecated
    public Insets getSystemWindowInsets() {
        return this.a.q();
    }

    @Deprecated
    public Insets getTappableElementInsets() {
        return this.a.r();
    }

    public boolean hasInsets() {
        Insets insets = getInsets(-1);
        Insets insets2 = Insets.NONE;
        return (insets.equals(insets2) && getInsetsIgnoringVisibility((-1) ^ Type.ime()).equals(insets2) && getDisplayCutout() == null) ? false : true;
    }

    @Deprecated
    public boolean hasStableInsets() {
        return !this.a.o().equals(Insets.NONE);
    }

    @Deprecated
    public boolean hasSystemWindowInsets() {
        return !this.a.q().equals(Insets.NONE);
    }

    public final int hashCode() {
        n nVar = this.a;
        if (nVar == null) {
            return 0;
        }
        return nVar.hashCode();
    }

    public WindowInsetsCompat inset(Insets insets) {
        return inset(insets.left, insets.top, insets.right, insets.bottom);
    }

    public boolean isConsumed() {
        return this.a.v();
    }

    public boolean isRound() {
        return this.a.w();
    }

    public boolean isVisible(int i) {
        return this.a.x(i);
    }

    @Deprecated
    public WindowInsetsCompat replaceSystemWindowInsets(int i, int i2, int i3, int i4) {
        return new Builder(this).setSystemWindowInsets(Insets.of(i, i2, i3, i4)).build();
    }

    public WindowInsets toWindowInsets() {
        n nVar = this.a;
        if (nVar instanceof k) {
            return ((k) nVar).c;
        }
        return null;
    }

    public WindowInsetsCompat inset(int i, int i2, int i3, int i4) {
        return this.a.u(i, i2, i3, i4);
    }

    @Deprecated
    public WindowInsetsCompat replaceSystemWindowInsets(Rect rect) {
        return new Builder(this).setSystemWindowInsets(Insets.of(rect)).build();
    }

    public static WindowInsetsCompat toWindowInsetsCompat(WindowInsets windowInsets) {
        return toWindowInsetsCompat(windowInsets, null);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public final j a;

        public Builder() {
            int i = Build.VERSION.SDK_INT;
            if (i >= 36) {
                this.a = new of2();
                return;
            }
            if (i >= 35) {
                this.a = new nf2();
                return;
            }
            if (i >= 34) {
                this.a = new mf2();
                return;
            }
            if (i >= 31) {
                this.a = new lf2();
                return;
            }
            if (i >= 30) {
                this.a = new kf2();
            } else if (i >= 29) {
                this.a = new jf2();
            } else {
                this.a = new hf2();
            }
        }

        public WindowInsetsCompat build() {
            return this.a.b();
        }

        public Builder setBoundingRects(int i, List<Rect> list) {
            this.a.d(i, list);
            return this;
        }

        public Builder setBoundingRectsIgnoringVisibility(int i, List<Rect> list) {
            this.a.e(i, list);
            return this;
        }

        public Builder setDisplayCutout(DisplayCutoutCompat displayCutoutCompat) {
            this.a.f(displayCutoutCompat);
            return this;
        }

        public Builder setDisplayShape(DisplayShapeCompat displayShapeCompat) {
            this.a.g(displayShapeCompat);
            return this;
        }

        public Builder setInsets(int i, Insets insets) {
            this.a.h(i, insets);
            return this;
        }

        public Builder setInsetsIgnoringVisibility(int i, Insets insets) {
            this.a.i(i, insets);
            return this;
        }

        @Deprecated
        public Builder setMandatorySystemGestureInsets(Insets insets) {
            this.a.j(insets);
            return this;
        }

        public Builder setPrivacyIndicatorBounds(Rect rect) {
            this.a.k(rect);
            return this;
        }

        public Builder setRoundedCorner(int i, RoundedCornerCompat roundedCornerCompat) {
            this.a.l(i, roundedCornerCompat);
            return this;
        }

        @Deprecated
        public Builder setStableInsets(Insets insets) {
            this.a.m(insets);
            return this;
        }

        @Deprecated
        public Builder setSystemGestureInsets(Insets insets) {
            this.a.n(insets);
            return this;
        }

        @Deprecated
        public Builder setSystemWindowInsets(Insets insets) {
            this.a.o(insets);
            return this;
        }

        @Deprecated
        public Builder setTappableElementInsets(Insets insets) {
            this.a.p(insets);
            return this;
        }

        public Builder setVisible(int i, boolean z) {
            this.a.q(i, z);
            return this;
        }

        public Builder(WindowInsetsCompat windowInsetsCompat) {
            int i = Build.VERSION.SDK_INT;
            if (i >= 36) {
                this.a = new of2(windowInsetsCompat);
                return;
            }
            if (i >= 35) {
                this.a = new nf2(windowInsetsCompat);
                return;
            }
            if (i >= 34) {
                this.a = new mf2(windowInsetsCompat);
                return;
            }
            if (i >= 31) {
                this.a = new lf2(windowInsetsCompat);
                return;
            }
            if (i >= 30) {
                this.a = new kf2(windowInsetsCompat);
            } else if (i >= 29) {
                this.a = new jf2(windowInsetsCompat);
            } else {
                this.a = new hf2(windowInsetsCompat);
            }
        }
    }

    private WindowInsetsCompat(WindowInsets windowInsets) {
        int i = Build.VERSION.SDK_INT;
        if (i >= 35) {
            this.a = new tf2(this, windowInsets);
            return;
        }
        if (i >= 34) {
            this.a = new m(this, windowInsets);
            return;
        }
        if (i >= 31) {
            this.a = new sf2(this, windowInsets);
            return;
        }
        if (i >= 30) {
            this.a = new l(this, windowInsets);
            return;
        }
        if (i >= 29) {
            this.a = new rf2(this, windowInsets);
        } else if (i >= 28) {
            this.a = new qf2(this, windowInsets);
        } else {
            this.a = new pf2(this, windowInsets);
        }
    }
}
