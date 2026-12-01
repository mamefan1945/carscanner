package defpackage;

import android.content.Context;
import android.content.res.ColorStateList;
import android.content.res.TypedArray;
import android.graphics.Canvas;
import android.graphics.PorterDuff;
import android.graphics.drawable.Drawable;
import android.util.AttributeSet;
import android.widget.AbsSeekBar;
import androidx.core.graphics.drawable.DrawableCompat;
import androidx.core.view.ViewCompat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class k9 extends g9 {
    public final j9 f;
    public Drawable g;
    public ColorStateList h;
    public PorterDuff.Mode i;
    public boolean j;
    public boolean k;

    public k9(j9 j9Var) {
        super((AbsSeekBar) j9Var);
        this.h = null;
        this.i = null;
        this.j = false;
        this.k = false;
        this.f = j9Var;
    }

    public final void B() {
        Drawable drawable = this.g;
        if (drawable != null) {
            if (this.j || this.k) {
                Drawable drawableWrap = DrawableCompat.wrap(drawable.mutate());
                this.g = drawableWrap;
                if (this.j) {
                    DrawableCompat.setTintList(drawableWrap, this.h);
                }
                if (this.k) {
                    DrawableCompat.setTintMode(this.g, this.i);
                }
                if (this.g.isStateful()) {
                    this.g.setState(this.f.getDrawableState());
                }
            }
        }
    }

    public final void C(Canvas canvas) {
        if (this.g != null) {
            j9 j9Var = this.f;
            int max = j9Var.getMax();
            if (max > 1) {
                int intrinsicWidth = this.g.getIntrinsicWidth();
                int intrinsicHeight = this.g.getIntrinsicHeight();
                int i = intrinsicWidth >= 0 ? intrinsicWidth / 2 : 1;
                int i2 = intrinsicHeight >= 0 ? intrinsicHeight / 2 : 1;
                this.g.setBounds(-i, -i2, i, i2);
                float width = ((j9Var.getWidth() - j9Var.getPaddingLeft()) - j9Var.getPaddingRight()) / max;
                int iSave = canvas.save();
                canvas.translate(j9Var.getPaddingLeft(), j9Var.getHeight() / 2);
                for (int i3 = 0; i3 <= max; i3++) {
                    this.g.draw(canvas);
                    canvas.translate(width, qf.HUE_RED);
                }
                canvas.restoreToCount(iSave);
            }
        }
    }

    @Override // defpackage.g9
    public final void u(AttributeSet attributeSet, int i) {
        super.u(attributeSet, i);
        j9 j9Var = this.f;
        Context context = j9Var.getContext();
        int[] iArr = ni1.AppCompatSeekBar;
        a32 a32VarF = a32.f(context, attributeSet, iArr, i);
        TypedArray typedArray = a32VarF.b;
        ViewCompat.saveAttributeDataForStyleable(j9Var, j9Var.getContext(), iArr, attributeSet, a32VarF.b, i, 0);
        Drawable drawableC = a32VarF.c(ni1.AppCompatSeekBar_android_thumb);
        if (drawableC != null) {
            j9Var.setThumb(drawableC);
        }
        Drawable drawableB = a32VarF.b(ni1.AppCompatSeekBar_tickMark);
        Drawable drawable = this.g;
        if (drawable != null) {
            drawable.setCallback(null);
        }
        this.g = drawableB;
        if (drawableB != null) {
            drawableB.setCallback(j9Var);
            DrawableCompat.setLayoutDirection(drawableB, j9Var.getLayoutDirection());
            if (drawableB.isStateful()) {
                drawableB.setState(j9Var.getDrawableState());
            }
            B();
        }
        j9Var.invalidate();
        int i2 = ni1.AppCompatSeekBar_tickMarkTintMode;
        if (typedArray.hasValue(i2)) {
            this.i = v00.c(typedArray.getInt(i2, -1), this.i);
            this.k = true;
        }
        int i3 = ni1.AppCompatSeekBar_tickMarkTint;
        if (typedArray.hasValue(i3)) {
            this.h = a32VarF.a(i3);
            this.j = true;
        }
        a32VarF.g();
        B();
    }
}
