package defpackage;

import android.content.Context;
import android.content.res.ColorStateList;
import android.content.res.TypedArray;
import android.graphics.PorterDuff;
import android.graphics.drawable.Drawable;
import android.util.AttributeSet;
import android.view.View;
import androidx.core.view.ViewCompat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class x7 {
    public final View a;
    public y22 d;
    public y22 e;
    public y22 f;
    public int c = -1;
    public final z8 b = z8.a();

    public x7(View view) {
        this.a = view;
    }

    public final void a() {
        View view = this.a;
        Drawable background = view.getBackground();
        if (background != null) {
            if (this.d != null) {
                y22 y22Var = this.f;
                if (y22Var == null) {
                    y22Var = new y22();
                    this.f = y22Var;
                }
                y22Var.mTintList = null;
                y22Var.mHasTintList = false;
                y22Var.mTintMode = null;
                y22Var.mHasTintMode = false;
                ColorStateList backgroundTintList = ViewCompat.getBackgroundTintList(view);
                if (backgroundTintList != null) {
                    y22Var.mHasTintList = true;
                    y22Var.mTintList = backgroundTintList;
                }
                PorterDuff.Mode backgroundTintMode = ViewCompat.getBackgroundTintMode(view);
                if (backgroundTintMode != null) {
                    y22Var.mHasTintMode = true;
                    y22Var.mTintMode = backgroundTintMode;
                }
                if (y22Var.mHasTintList || y22Var.mHasTintMode) {
                    int[] drawableState = view.getDrawableState();
                    PorterDuff.Mode mode = z8.b;
                    hl1.o(background, y22Var, drawableState);
                    return;
                }
            }
            y22 y22Var2 = this.e;
            if (y22Var2 != null) {
                int[] drawableState2 = view.getDrawableState();
                PorterDuff.Mode mode2 = z8.b;
                hl1.o(background, y22Var2, drawableState2);
            } else {
                y22 y22Var3 = this.d;
                if (y22Var3 != null) {
                    int[] drawableState3 = view.getDrawableState();
                    PorterDuff.Mode mode3 = z8.b;
                    hl1.o(background, y22Var3, drawableState3);
                }
            }
        }
    }

    public final ColorStateList b() {
        y22 y22Var = this.e;
        if (y22Var != null) {
            return y22Var.mTintList;
        }
        return null;
    }

    public final PorterDuff.Mode c() {
        y22 y22Var = this.e;
        if (y22Var != null) {
            return y22Var.mTintMode;
        }
        return null;
    }

    public final void d(AttributeSet attributeSet, int i) {
        ColorStateList colorStateListI;
        View view = this.a;
        Context context = view.getContext();
        int[] iArr = ni1.ViewBackgroundHelper;
        a32 a32VarF = a32.f(context, attributeSet, iArr, i);
        TypedArray typedArray = a32VarF.b;
        View view2 = this.a;
        ViewCompat.saveAttributeDataForStyleable(view2, view2.getContext(), iArr, attributeSet, a32VarF.b, i, 0);
        try {
            int i2 = ni1.ViewBackgroundHelper_android_background;
            if (typedArray.hasValue(i2)) {
                this.c = typedArray.getResourceId(i2, -1);
                z8 z8Var = this.b;
                Context context2 = view.getContext();
                int i3 = this.c;
                synchronized (z8Var) {
                    colorStateListI = z8Var.a.i(context2, i3);
                }
                if (colorStateListI != null) {
                    g(colorStateListI);
                }
            }
            int i4 = ni1.ViewBackgroundHelper_backgroundTint;
            if (typedArray.hasValue(i4)) {
                ViewCompat.setBackgroundTintList(view, a32VarF.a(i4));
            }
            int i5 = ni1.ViewBackgroundHelper_backgroundTintMode;
            if (typedArray.hasValue(i5)) {
                ViewCompat.setBackgroundTintMode(view, v00.c(typedArray.getInt(i5, -1), null));
            }
            a32VarF.g();
        } catch (Throwable th) {
            a32VarF.g();
            throw th;
        }
    }

    public final void e() {
        this.c = -1;
        g(null);
        a();
    }

    public final void f(int i) {
        ColorStateList colorStateListI;
        this.c = i;
        z8 z8Var = this.b;
        if (z8Var != null) {
            Context context = this.a.getContext();
            synchronized (z8Var) {
                colorStateListI = z8Var.a.i(context, i);
            }
        } else {
            colorStateListI = null;
        }
        g(colorStateListI);
        a();
    }

    public final void g(ColorStateList colorStateList) {
        if (colorStateList != null) {
            y22 y22Var = this.d;
            if (y22Var == null) {
                y22Var = new y22();
                this.d = y22Var;
            }
            y22Var.mTintList = colorStateList;
            y22Var.mHasTintList = true;
        } else {
            this.d = null;
        }
        a();
    }

    public final void h(ColorStateList colorStateList) {
        y22 y22Var = this.e;
        if (y22Var == null) {
            y22Var = new y22();
            this.e = y22Var;
        }
        y22Var.mTintList = colorStateList;
        y22Var.mHasTintList = true;
        a();
    }

    public final void i(PorterDuff.Mode mode) {
        y22 y22Var = this.e;
        if (y22Var == null) {
            y22Var = new y22();
            this.e = y22Var;
        }
        y22Var.mTintMode = mode;
        y22Var.mHasTintMode = true;
        a();
    }
}
