package androidx.core.view;

import android.graphics.Point;
import android.graphics.Rect;
import android.os.Build;
import android.util.Log;
import android.view.Display;
import android.view.View;
import android.view.WindowInsets;
import androidx.core.graphics.Insets;
import defpackage.ah2;
import defpackage.gi0;
import java.lang.reflect.Field;
import java.lang.reflect.Method;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collections;
import java.util.List;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class k extends n {
    public static boolean n = false;
    public static Method o;
    public static Class p;
    public static Field q;
    public static Field r;
    public final WindowInsets c;
    public Insets[] d;
    public Insets e;
    public WindowInsetsCompat f;
    public Insets g;
    public int h;
    public DisplayShapeCompat i;
    public int j;
    public int k;
    public Rect[][] l;
    public Rect[][] m;

    public k(WindowInsetsCompat windowInsetsCompat, WindowInsets windowInsets) {
        super(windowInsetsCompat);
        this.e = null;
        this.l = new Rect[10][];
        this.m = new Rect[10][];
        this.c = windowInsets;
    }

    private DisplayShapeCompat G(View view) {
        Display display;
        if (view == null || (display = view.getDisplay()) == null) {
            return null;
        }
        Point point = new Point();
        display.getRealSize(point);
        if (this.a.isRound()) {
            return DisplayShapeCompat.create(point.x, point.y, true, 0, 0, 0, 0);
        }
        RoundedCornerCompat roundedCornerCompatN = ah2.n(display, 0);
        RoundedCornerCompat roundedCornerCompatN2 = ah2.n(display, 1);
        RoundedCornerCompat roundedCornerCompatN3 = ah2.n(display, 2);
        RoundedCornerCompat roundedCornerCompatN4 = ah2.n(display, 3);
        return DisplayShapeCompat.create(point.x, point.y, false, roundedCornerCompatN != null ? roundedCornerCompatN.getRadius() : 0, roundedCornerCompatN2 != null ? roundedCornerCompatN2.getRadius() : 0, roundedCornerCompatN3 != null ? roundedCornerCompatN3.getRadius() : 0, roundedCornerCompatN4 != null ? roundedCornerCompatN4.getRadius() : 0);
    }

    private static List<Rect> H(Rect[][] rectArr, int i) {
        Rect[] rectArr2;
        Rect[] rectArr3 = null;
        for (int i2 = 1; i2 <= 512; i2 <<= 1) {
            if ((i & i2) != 0 && (rectArr2 = rectArr[WindowInsetsCompat.Type.a(i2)]) != null) {
                if (rectArr3 == null) {
                    rectArr3 = rectArr2;
                } else {
                    Rect[] rectArr4 = new Rect[rectArr3.length + rectArr2.length];
                    System.arraycopy(rectArr3, 0, rectArr4, 0, rectArr3.length);
                    System.arraycopy(rectArr2, 0, rectArr4, rectArr3.length, rectArr2.length);
                    rectArr3 = rectArr4;
                }
            }
        }
        return rectArr3 == null ? Collections.EMPTY_LIST : Arrays.asList(rectArr3);
    }

    private Rect[] I(Insets insets) {
        ArrayList arrayList = new ArrayList();
        if (insets.left != 0) {
            arrayList.add(new Rect(0, 0, insets.left, this.j));
        }
        if (insets.top != 0) {
            arrayList.add(new Rect(0, 0, this.k, insets.top));
        }
        if (insets.right != 0) {
            int i = this.k;
            arrayList.add(new Rect(i - insets.right, 0, i, this.j));
        }
        if (insets.bottom != 0) {
            int i2 = this.j;
            arrayList.add(new Rect(0, i2 - insets.bottom, this.k, i2));
        }
        return (Rect[]) arrayList.toArray(new Rect[arrayList.size()]);
    }

    private Insets J(int i, boolean z) {
        Insets insetsMax = Insets.NONE;
        for (int i2 = 1; i2 <= 512; i2 <<= 1) {
            if ((i & i2) != 0) {
                insetsMax = Insets.max(insetsMax, K(i2, z));
            }
        }
        return insetsMax;
    }

    private Insets L() {
        WindowInsetsCompat windowInsetsCompat = this.f;
        return windowInsetsCompat != null ? windowInsetsCompat.getStableInsets() : Insets.NONE;
    }

    private Insets M(View view) {
        if (Build.VERSION.SDK_INT >= 30) {
            gi0.i("getVisibleInsets() should not be called on API >= 30. Use WindowInsets.isVisible() instead.");
            return null;
        }
        if (!n) {
            O();
        }
        Method method = o;
        if (method != null && p != null && q != null) {
            try {
                Object objInvoke = method.invoke(view, null);
                if (objInvoke == null) {
                    Log.w("WindowInsetsCompat", "Failed to get visible insets. getViewRootImpl() returned null from the provided view. This means that the view is either not attached or the method has been overridden", new NullPointerException());
                    return null;
                }
                Rect rect = (Rect) q.get(r.get(objInvoke));
                if (rect != null) {
                    return Insets.of(rect);
                }
                return null;
            } catch (ReflectiveOperationException e) {
                Log.e("WindowInsetsCompat", "Failed to get visible insets. (Reflection error). " + e.getMessage(), e);
            }
        }
        return null;
    }

    private static void O() {
        try {
            o = View.class.getDeclaredMethod("getViewRootImpl", null);
            Class<?> cls = Class.forName("android.view.View$AttachInfo");
            p = cls;
            q = cls.getDeclaredField("mVisibleInsets");
            r = Class.forName("android.view.ViewRootImpl").getDeclaredField("mAttachInfo");
            q.setAccessible(true);
            r.setAccessible(true);
        } catch (ReflectiveOperationException e) {
            Log.e("WindowInsetsCompat", "Failed to get visible insets. (Reflection error). " + e.getMessage(), e);
        }
        n = true;
    }

    public static boolean P(int i, int i2) {
        return (i & 6) == (i2 & 6);
    }

    @Override // androidx.core.view.n
    public void A(Insets insets) {
        this.g = insets;
    }

    @Override // androidx.core.view.n
    public void B(WindowInsetsCompat windowInsetsCompat) {
        this.f = windowInsetsCompat;
    }

    @Override // androidx.core.view.n
    public void D(int i) {
        this.h = i;
    }

    @Override // androidx.core.view.n
    public void E(Rect[][] rectArr) {
        Objects.requireNonNull(rectArr);
        this.l = (Rect[][]) rectArr.clone();
    }

    @Override // androidx.core.view.n
    public void F(Rect[][] rectArr) {
        Objects.requireNonNull(rectArr);
        this.m = (Rect[][]) rectArr.clone();
    }

    public Insets K(int i, boolean z) {
        Insets stableInsets;
        int i2;
        if (i == 1) {
            if (z) {
                return Insets.of(0, Math.max(L().top, q().top), 0, 0);
            }
            return (this.h & 4) != 0 ? Insets.NONE : Insets.of(0, q().top, 0, 0);
        }
        if (i == 2) {
            if (z) {
                Insets insetsL = L();
                Insets insetsO = o();
                return Insets.of(Math.max(insetsL.left, insetsO.left), 0, Math.max(insetsL.right, insetsO.right), Math.max(insetsL.bottom, insetsO.bottom));
            }
            if ((this.h & 2) != 0) {
                return Insets.NONE;
            }
            Insets insetsQ = q();
            WindowInsetsCompat windowInsetsCompat = this.f;
            stableInsets = windowInsetsCompat != null ? windowInsetsCompat.getStableInsets() : null;
            int iMin = insetsQ.bottom;
            if (stableInsets != null) {
                iMin = Math.min(iMin, stableInsets.bottom);
            }
            return Insets.of(insetsQ.left, 0, insetsQ.right, iMin);
        }
        if (i != 8) {
            if (i == 16) {
                return p();
            }
            if (i == 32) {
                return l();
            }
            if (i == 64) {
                return r();
            }
            if (i != 128) {
                return Insets.NONE;
            }
            WindowInsetsCompat windowInsetsCompat2 = this.f;
            DisplayCutoutCompat displayCutout = windowInsetsCompat2 != null ? windowInsetsCompat2.getDisplayCutout() : h();
            return displayCutout != null ? Insets.of(displayCutout.getSafeInsetLeft(), displayCutout.getSafeInsetTop(), displayCutout.getSafeInsetRight(), displayCutout.getSafeInsetBottom()) : Insets.NONE;
        }
        Insets[] insetsArr = this.d;
        stableInsets = insetsArr != null ? insetsArr[WindowInsetsCompat.Type.a(8)] : null;
        if (stableInsets != null) {
            return stableInsets;
        }
        Insets insetsQ2 = q();
        Insets insetsL2 = L();
        int i3 = insetsQ2.bottom;
        if (i3 > insetsL2.bottom) {
            return Insets.of(0, 0, 0, i3);
        }
        Insets insets = this.g;
        return (insets == null || insets.equals(Insets.NONE) || (i2 = this.g.bottom) <= insetsL2.bottom) ? Insets.NONE : Insets.of(0, 0, 0, i2);
    }

    public boolean N(int i) {
        if (i != 1 && i != 2) {
            if (i == 4) {
                return false;
            }
            if (i != 8 && i != 128) {
                return true;
            }
        }
        return !K(i, false).equals(Insets.NONE);
    }

    @Override // androidx.core.view.n
    public void d(View view) {
        this.k = view.getWidth();
        this.j = view.getHeight();
        Insets insetsM = M(view);
        if (insetsM == null) {
            insetsM = Insets.NONE;
        }
        A(insetsM);
    }

    @Override // androidx.core.view.n
    public void e(WindowInsetsCompat windowInsetsCompat) {
        windowInsetsCompat.a.B(this.f);
        Insets insets = this.g;
        n nVar = windowInsetsCompat.a;
        nVar.A(insets);
        nVar.D(this.h);
        nVar.y(this.i);
        nVar.E(this.l);
        nVar.F(this.m);
    }

    @Override // androidx.core.view.n
    public boolean equals(Object obj) {
        if (!super.equals(obj)) {
            return false;
        }
        k kVar = (k) obj;
        return Objects.equals(this.g, kVar.g) && P(this.h, kVar.h);
    }

    @Override // androidx.core.view.n
    public List<Rect> f(int i) {
        return H(this.l, i);
    }

    @Override // androidx.core.view.n
    public List<Rect> g(int i) {
        return H(this.m, i);
    }

    @Override // androidx.core.view.n
    public DisplayShapeCompat i() {
        DisplayShapeCompat displayShapeCompat = this.i;
        return displayShapeCompat != null ? displayShapeCompat : DisplayShapeCompat.b;
    }

    @Override // androidx.core.view.n
    public Insets j(int i) {
        return J(i, false);
    }

    @Override // androidx.core.view.n
    public Insets k(int i) {
        return J(i, true);
    }

    @Override // androidx.core.view.n
    public final Insets q() {
        Insets insets = this.e;
        if (insets != null) {
            return insets;
        }
        WindowInsets windowInsets = this.c;
        Insets insetsOf = Insets.of(windowInsets.getSystemWindowInsetLeft(), windowInsets.getSystemWindowInsetTop(), windowInsets.getSystemWindowInsetRight(), windowInsets.getSystemWindowInsetBottom());
        this.e = insetsOf;
        return insetsOf;
    }

    @Override // androidx.core.view.n
    public void s(View view) {
        this.i = G(view);
    }

    @Override // androidx.core.view.n
    public void t() {
        for (int i = 1; i <= 512; i <<= 1) {
            int iA = WindowInsetsCompat.Type.a(i);
            this.l[iA] = I(j(i));
            if (i != 8) {
                this.m[iA] = I(k(i));
            }
        }
    }

    @Override // androidx.core.view.n
    public WindowInsetsCompat u(int i, int i2, int i3, int i4) {
        WindowInsetsCompat.Builder builder = new WindowInsetsCompat.Builder(WindowInsetsCompat.toWindowInsetsCompat(this.c));
        builder.setSystemWindowInsets(WindowInsetsCompat.a(q(), i, i2, i3, i4));
        builder.setStableInsets(WindowInsetsCompat.a(o(), i, i2, i3, i4));
        return builder.build();
    }

    @Override // androidx.core.view.n
    public boolean w() {
        return this.c.isRound();
    }

    @Override // androidx.core.view.n
    public boolean x(int i) {
        for (int i2 = 1; i2 <= 512; i2 <<= 1) {
            if ((i & i2) != 0 && !N(i2)) {
                return false;
            }
        }
        return true;
    }

    @Override // androidx.core.view.n
    public void y(DisplayShapeCompat displayShapeCompat) {
        this.i = displayShapeCompat;
    }

    @Override // androidx.core.view.n
    public void z(Insets[] insetsArr) {
        this.d = insetsArr;
    }

    public k(WindowInsetsCompat windowInsetsCompat, k kVar) {
        this(windowInsetsCompat, new WindowInsets(kVar.c));
    }
}
